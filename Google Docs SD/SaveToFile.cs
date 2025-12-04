using System;
using System.IO;

namespace Google_Docs_SD
{
    class SaveToFile : Persistance
    {
        public void Save(string data)
        {
            // Start from the running assembly location and walk up until we find a .csproj
            string start = AppContext.BaseDirectory;
            string projectDir = FindProjectDirectory(start) ?? start;

            string path = Path.Combine(projectDir, "document.txt");
            File.AppendAllText(path, data);
            Console.WriteLine($"Successfully appended the text to: {path}");
        }

        private static string? FindProjectDirectory(string start)
        {
            string dir = Path.GetFullPath(start);
            while (!string.IsNullOrEmpty(dir))
            {
                if (Directory.GetFiles(dir, "*.csproj").Length > 0)
                    return dir;

                string parent = Path.GetDirectoryName(dir) ?? "";
                if (string.IsNullOrEmpty(parent) || parent == dir)
                    break;
                dir = parent;
            }

            return null;
        }
    }
}
