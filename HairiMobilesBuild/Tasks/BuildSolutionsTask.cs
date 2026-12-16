
using System;
using System.Diagnostics;
using System.IO;

namespace HairiMobilesBuild.Tasks
{
    internal class BuildSolutionsTask
    {
        public void BuildAndroidApplication()
        {
            Console.WriteLine("Starting Android application build...");
            Console.WriteLine();

            string? appProjectPath = FindAppProject();

            if (appProjectPath == null)
            {
                ShowError("HairiMobilesApp.csproj was not found.");
                return;
            }

            string? appProjectDirectory =
                Path.GetDirectoryName(appProjectPath);

            Console.WriteLine($"Project       : {appProjectPath}");
            Console.WriteLine("Configuration : Debug");
            Console.WriteLine("Platform      : Android");
            Console.WriteLine("Package       : APK");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Publishing Android application...");
            Console.WriteLine("Please wait while APK is generated and signed.");
            Console.ResetColor();

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments =
                    $"publish \"{appProjectPath}\" " +
                    "-f net10.0-android " +
                    "-c Debug " +
                    "-p:RuntimeIdentifier=android-arm64 " +
                    "-p:AndroidPackageFormat=apk " +
                    "-p:AndroidKeyStore=false " +
                    "-p:AndroidEnableFastDeployment=false " +
                    "-p:EmbedAssembliesIntoApk=true",

                WorkingDirectory = appProjectDirectory!,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            try
            {
                using Process process = new Process
                {
                    StartInfo = startInfo
                };

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                        Console.WriteLine(e.Data);
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(e.Data);
                        Console.ResetColor();
                    }
                };

                process.Start();

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit();
                process.WaitForExit();

                Console.WriteLine();

                if (process.ExitCode == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Android application published successfully!");
                    Console.ResetColor();

                    ShowGeneratedApks(appProjectDirectory!);
                }
                else
                {
                    ShowError(
                        $"Android publishing failed. Exit Code: {process.ExitCode}");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Build error: {ex.Message}");
            }
        }

        private void ShowGeneratedApks(string appProjectDirectory)
        {
            string outputDirectory = Path.Combine(
                appProjectDirectory,
                "bin",
                "Debug",
                "net10.0-android");

            if (!Directory.Exists(outputDirectory))
            {
                Console.WriteLine("APK output directory was not found.");
                return;
            }

            string[] apkFiles = Directory.GetFiles(
                outputDirectory,
                "*.apk",
                SearchOption.AllDirectories);

            Console.WriteLine();

            if (apkFiles.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Publishing completed, but no APK file was detected.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Generated APK files:");
            Console.ResetColor();

            foreach (string apk in apkFiles)
            {
                FileInfo fileInfo = new FileInfo(apk);

                Console.WriteLine($"File : {fileInfo.Name}");
                Console.WriteLine($"Path : {fileInfo.FullName}");
                Console.WriteLine(
                    $"Size : {fileInfo.Length / (1024.0 * 1024.0):F2} MB");
                Console.WriteLine();
            }
        }

        private string? FindAppProject()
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
                    return projectPath;

                directory = directory.Parent;
            }

            return null;
        }

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}

