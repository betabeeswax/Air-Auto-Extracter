using SharpCompress.Readers;

namespace AirAE;

internal static class ArchiveExtractor
{
    public static void Extract(string archivePath, string destination, bool separateFolder)
    {
        using var reader = ReaderFactory.OpenReader(archivePath);
        string root = Path.GetFullPath(destination).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var createdFiles = new List<string>();

        try
        {
            while (reader.MoveToNextEntry())
            {
                var entry = reader.Entry;
                if (string.IsNullOrWhiteSpace(entry.Key)) continue;

                string relative = entry.Key.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                if (Path.IsPathRooted(relative) || relative.Split(Path.DirectorySeparatorChar).Any(p => p == ".."))
                    throw new InvalidDataException("The archive contains an unsafe file path.");

                string outputPath = Path.GetFullPath(Path.Combine(destination, relative));
                if (!outputPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("The archive contains a file path outside its destination.");

                if (entry.IsDirectory)
                {
                    Directory.CreateDirectory(outputPath);
                    continue;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
                if (!separateFolder) outputPath = MakeUniqueFilePath(outputPath);
                using var output = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                reader.WriteEntryTo(output);
                createdFiles.Add(outputPath);
            }
        }
        catch
        {
            if (!separateFolder)
                foreach (string created in createdFiles)
                    try { File.Delete(created); } catch { }
            throw;
        }
    }

    private static string MakeUniqueFilePath(string requested)
    {
        if (!File.Exists(requested) && !Directory.Exists(requested)) return requested;
        string folder = Path.GetDirectoryName(requested)!;
        string name = Path.GetFileNameWithoutExtension(requested);
        string extension = Path.GetExtension(requested);
        for (int i = 2; i < 10000; i++)
        {
            string candidate = Path.Combine(folder, $"{name} ({i}){extension}");
            if (!File.Exists(candidate) && !Directory.Exists(candidate)) return candidate;
        }
        throw new IOException("Could not find a safe filename for an extracted file.");
    }
}