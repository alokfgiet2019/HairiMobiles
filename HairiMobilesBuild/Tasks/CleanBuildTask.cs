
using System;
using System.IO;
using System.Threading;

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
                ShowError("HairiMobilesApp project was not found.");
                throw new DirectoryNotFoundException(
                    "HairiMobilesApp project was not found.");
            }

            string[] foldersToClean =
            {
                Path.Combine(appProjectDirectory, "bin"),
                Path.Combine(appProjectDirectory, "obj")
            };

            bool allCleaned = true;

            foreach (string folder in foldersToClean)
            {
                if (!CleanFolderWithRetry(folder))
                {
                    allCleaned = false;
                }
            }

            Console.WriteLine();

            if (allCleaned)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Build cleanup completed successfully.");
                Console.ResetColor();
            }
            else
            {
                ShowError("Build cleanup failed. Some files are still locked.");

                throw new IOException(
                    "Application bin/obj folders were not cleaned.");
            }
        }

        private bool CleanFolderWithRetry(string folder)
        {
            if (!Directory.Exists(folder))
            {
                Console.WriteLine($"Not found: {folder}");
                return true;
            }

            const int maxAttempts = 3;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    Console.WriteLine(
                        $"Cleaning: {folder} (Attempt {attempt}/{maxAttempts})");

                    Directory.Delete(folder, true);

                    if (!Directory.Exists(folder))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Deleted: {folder}");
                        Console.ResetColor();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Could not clean: {folder}");
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }

                if (attempt < maxAttempts)
                {
                    Console.WriteLine(
                        "Waiting 2 seconds before retry...");

                    Thread.Sleep(2000);
                }
            }

            return !Directory.Exists(folder);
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

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }
    }
}
