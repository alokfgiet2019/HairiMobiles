
using System;
using System.IO;

namespace HairiMobilesBuild.Tasks
{
    internal class CleanBuildTask
    {
        public void CleanBuild()
        {
            Console.WriteLine("Starting build cleanup...");
            Console.WriteLine();

            string? appProjectDirectory = FindAppProjectDirectory();

            if (appProjectDirectory == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: HairiMobilesApp project was not found.");
                Console.ResetColor();
                return;
            }

            string[] foldersToClean =
            {
                Path.Combine(appProjectDirectory, "bin"),
                Path.Combine(appProjectDirectory, "obj")
            };

            foreach (string folder in foldersToClean)
            {
                try
                {
                    if (Directory.Exists(folder))
                    {
                        Directory.Delete(folder, true);
                        Console.WriteLine($"Deleted: {folder}");
                    }
                    else
                    {
                        Console.WriteLine($"Not found: {folder}");
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Could not clean: {folder}");
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("Build cleanup process completed.");
            Console.ResetColor();
        }

        private string? FindAppProjectDirectory()
        {
            DirectoryInfo? directory =
                new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null)
            {
                string projectPath = Path.Combine(
                    directory.FullName,
                    "HairiMobilesApp",
                    "HairiMobilesApp.csproj");

                if (File.Exists(projectPath))
                {
                    return Path.GetDirectoryName(projectPath);
                }

                directory = directory.Parent;
            }

            return null;
        }
    }
}
