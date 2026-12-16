using System.IO.Compression;

namespace HairiMobilesBuild.Tasks
{
    internal class CreateReleaseTask
    {
        public void CreateReleaseZip()
        {
            Console.WriteLine("Starting release ZIP creation...");
            Console.WriteLine();

            string buildProjectDirectory;

            try
            {
                buildProjectDirectory = FindBuildProjectDirectory();
            }
            catch (DirectoryNotFoundException ex)
            {
                ShowError(ex.Message);
                return;
            }

            // Get staged APK from HairiMobilesBuild/BuildOutput/APK.
            string apkPath = Path.Combine(buildProjectDirectory, "BuildOutput", "APK", "HairiMobilesApp.apk");

            if (!File.Exists(apkPath))
            {
                ShowError("Staged APK was not found. Run Stage APK first.");
                return;
            }

            // Release output directory.
            string releaseDirectory = Path.Combine(buildProjectDirectory, "BuildOutput", "Release");

            try
            {
                Directory.CreateDirectory(releaseDirectory);

                // Generate unique date and time filename.
                string timestamp = DateTime.Now.ToString("dd-MM-yyyy_HH_mm_ss");

                string zipFileName = $"HairiMobilesApp-{timestamp}.zip";

                string zipPath = Path.Combine(releaseDirectory, zipFileName);

                // Create release ZIP.
                using (ZipArchive archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                {
                    archive.CreateEntryFromFile(apkPath, "HairiMobilesApp.apk");
                }

                FileInfo zipInfo = new FileInfo(zipPath);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Release ZIP created successfully!");
                Console.ResetColor();

                Console.WriteLine();
                Console.WriteLine($"File Name : {zipInfo.Name}");
                Console.WriteLine($"File Size : {zipInfo.Length / (1024.0 * 1024.0):F2} MB");
                Console.WriteLine($"Location  : {zipInfo.FullName}");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private string FindBuildProjectDirectory()
        {
            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null)
            {
                string projectPath = Path.Combine(directory.FullName, "HairiMobilesBuild.csproj");

                if (File.Exists(projectPath))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("HairiMobilesBuild project was not found.");
        }

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Release creation failed: {message}");
            Console.ResetColor();
        }
    }
}
