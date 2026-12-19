
using HairiMobilesBuild.Tasks;
using HairiMobilesBuild.Core;
using HairiMobilesBuild.Configuration;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace HairiMobilesBuild;

internal class Program
{
    private static readonly string[] MenuItems =
    {
        "Clean All Previous Builds",
        "Build Complete Release (All Steps)",
        "Clean Build",
        "Build Android Application",
        "Validate APK",
        "Stage APK",
        "Create Release ZIP",
        "Build Information",
        "Exit"
    };

    private static int selectedIndex = 0;
    private static readonly BuildLogger Logger = new();
    private static readonly BuildSettings Settings = new()
    {
        Configuration = "Debug"
    };

    private static BuildContext Context = new();

    private static void Main(string[] args)
    {
        Console.Title = "HAIRI MOBILES | Build Automation";
        Console.CursorVisible = false;

        try
        {
            InitializeBuildContext();

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                ShowDashboard();

                int choice = ShowMenu();

                Console.Clear();

                if (choice == 8)
                {
                    ShowExitMessage();
                    isRunning = false;
                    continue;
                }

                if (choice == 7)
                {
                    ShowBuildInformation();
                    WaitForKey();
                    continue;
                }

                RunSelectedTask(choice);

                WaitForKey();

                //Console.Clear();
                //Console.SetCursorPosition(0, 0);
                //Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Application error: {ex.Message}");
            WaitForKey();
        }
        finally
        {
            Console.Clear();
            Console.CursorVisible = true;
        }
    }

    private static void InitializeBuildContext()
    {
        string root = FindSolutionDirectory();

        Context = new BuildContext
        {
            SolutionDirectory = root,
            AppProjectDirectory = Path.Combine(root, "HairiMobilesApp"),
            BuildProjectDirectory = Path.Combine(root, "HairiMobilesBuild"),
            BuildOutputDirectory = Path.Combine(root, "HairiMobilesBuild", "BuildOutput"),
            ApkOutputDirectory = Path.Combine(root, "HairiMobilesBuild", "BuildOutput", "APK"),
            ReleaseOutputDirectory = Path.Combine(root, "HairiMobilesBuild", "BuildOutput", "Release"),
            Configuration = Settings.Configuration,
            TargetFramework = Settings.TargetFramework,
            RuntimeIdentifier = Settings.RuntimeIdentifier
        };

        Logger.Success("Build environment initialized.");
    }

    private static string FindSolutionDirectory()
    {
        string[] startingPaths =
        {
            Directory.GetCurrentDirectory(),
            AppContext.BaseDirectory
        };

        foreach (string startPath in startingPaths)
        {
            DirectoryInfo? directory = new DirectoryInfo(startPath);

            while (directory != null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "HairiMobiles.slnx")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }
        }

        throw new DirectoryNotFoundException(
            "HairiMobiles.slnx could not be found.");
    }

    private static void ShowDashboard()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        string[] logo =
        {
            @" _   _    _    ___ ____  ___",
            @"| | | |  / \  |_ _|  _ \|_ _|",
            @"| |_| | / _ \  | || |_) || |",
            @"|  _  |/ ___ \ | ||  _ < | |",
            @"|_| |_/_/   \_\___|_| \_\___|"
        };

        //string[] logo =
        //{
        //    @" _   _    _    ___ ____     __  __  ___  ____ ___ _     _____ ____ ",
        //    @"| | | |  / \  |_ _|  _ \   |  \/  |/ _ \| __ )_ _| |   | ____/ ___|",
        //    @"| |_| | / _ \  | || |_) |  | |\/| | | | |  _ \| || |   |  _|| |    ",
        //    @"|  _  |/ ___ \ | ||  _ <   | |  | | |_| | |_) | || |___| |__| |___ ",
        //    @"|_| |_/_/   \_\___|_| \_\  |_|  |_|\___/|____/___|_____|_____\____/"
        //};

        foreach (string line in logo)
        {
            WriteCentered(line);
        }

        Console.ResetColor();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        WriteCentered(new string('─', 70));
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        WriteCentered("HAIRI MOBILES - BUILD AUTOMATION SYSTEM");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        WriteCentered(new string('─', 70));
        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;
        WriteCentered("Application : HairiMobilesApp");
        WriteCentered("Build Tool  : HairiMobilesBuild");
        WriteCentered("Platform    : Android");
        WriteCentered("Framework   : .NET MAUI");
        WriteCentered($"Build       : {Settings.Configuration}");
        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        WriteCentered(new string('─', 70));
        Console.ResetColor();
    }

    private static void WriteCentered(string text)
    {
        int width = Console.WindowWidth;
        int left = Math.Max(0, (width - text.Length) / 2);

        Console.SetCursorPosition(left, Console.CursorTop);
        Console.WriteLine(text);
    }

    private static int ShowMenu()
    {
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        WriteCentered("Select the task you would like to run");
        Console.ResetColor();

        Console.WriteLine();

        int menuStartLine = Console.CursorTop;

        while (true)
        {
            Console.SetCursorPosition(0, menuStartLine);

            for (int i = 0; i < MenuItems.Length; i++)
            {
                string menuText = i == selectedIndex
                    ? $">  {MenuItems[i]}"
                    : $"   {MenuItems[i]}";

                int left = Math.Max(
                    0,
                    (Console.WindowWidth - menuText.Length) / 2);

                Console.SetCursorPosition(left, Console.CursorTop);

                Console.ForegroundColor = i == selectedIndex
                    ? ConsoleColor.Green
                    : ConsoleColor.Gray;

                Console.WriteLine(menuText);
                Console.ResetColor();
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.UpArrow)
            {
                selectedIndex--;

                if (selectedIndex < 0)
                    selectedIndex = MenuItems.Length - 1;
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                selectedIndex++;

                if (selectedIndex >= MenuItems.Length)
                    selectedIndex = 0;
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                return selectedIndex;
            }
        }
    }

    private static void RunSelectedTask(int choice)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        try
        {
            // Clear previous ZIP history before every build task.
            if (choice >= 1 && choice <= 6)
            {
                CleanPreviousReleaseZipFiles();
            }

            switch (choice)
            {
                case 0:
                    CleanAllPreviousBuilds();
                    break;

                case 1:
                    BuildCompleteRelease();
                    break;

                case 2:
                    new CleanBuildTask().CleanBuild();
                    break;

                case 3:
                    new BuildSolutionsTask().BuildAndroidApplication();
                    break;

                case 4:
                    new ValidateBuildTask().ValidateApk();
                    break;

                case 5:
                    new StageApkTask().StageApk();
                    break;

                case 6:
                    new CreateReleaseTask().CreateReleaseZip();
                    break;
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Task failed: {ex.Message}");
        }
        finally
        {
            stopwatch.Stop();

            Console.WriteLine();
            WriteCentered(
                $"Total Duration : {stopwatch.Elapsed:hh\\:mm\\:ss\\.fff}");
        }
    }

    private static void CleanPreviousReleaseZipFiles()
    {
        string releaseDirectory = Context.ReleaseOutputDirectory;

        if (!Directory.Exists(releaseDirectory))
        {
            Logger.Info("No previous release ZIP history found.");
            return;
        }

        string[] zipFiles = Directory.GetFiles(
            releaseDirectory,
            "*.zip",
            SearchOption.AllDirectories);

        foreach (string zipFile in zipFiles)
        {
            File.SetAttributes(zipFile, FileAttributes.Normal);
            File.Delete(zipFile);

            Logger.Success($"Previous ZIP deleted: {zipFile}");
        }

        Logger.Info(
            $"Previous ZIP cleanup completed. Deleted: {zipFiles.Length}");
    }

    // COMPLETE AUTOMATIC RELEASE PIPELINE

    private static void BuildCompleteRelease()
    {
        Logger.Section("COMPLETE ANDROID RELEASE PIPELINE");

        Console.WriteLine();
        Logger.Info("Starting automatic release process...");

        string appBinDirectory = Path.Combine(
            Context.AppProjectDirectory, "bin");

        string appObjDirectory = Path.Combine(
            Context.AppProjectDirectory, "obj");

        string stagedApk = Path.Combine(
            Context.ApkOutputDirectory, "HairiMobilesApp.apk");

        // STEP 1: CLEAN PREVIOUS BUILD OUTPUT

        if (!RunPipelineStep(
            "STEP 1 - CLEAN PREVIOUS BUILDS",
            () =>
            {
                new CleanBuildTask().CleanBuild();

                ClearDirectoryContents(Context.ApkOutputDirectory);
                ClearDirectoryContents(Context.ReleaseOutputDirectory);
            },
            () =>
                !Directory.Exists(appBinDirectory)
                && !Directory.Exists(appObjDirectory)
                && Directory.Exists(Context.ApkOutputDirectory)
                && Directory.Exists(Context.ReleaseOutputDirectory)
                && Directory.GetFileSystemEntries(
                    Context.ApkOutputDirectory).Length == 0
                && Directory.GetFileSystemEntries(
                    Context.ReleaseOutputDirectory).Length == 0,
            "Old APK, ZIP or application build files were not cleaned."))
        {

            return;
        }

        // STEP 2: BUILD ANDROID APPLICATION

        if (!RunPipelineStep(
            "STEP 2 - BUILD ANDROID APPLICATION",
            () => new BuildSolutionsTask().BuildAndroidApplication(),
            () => Directory.Exists(appBinDirectory)
                  && Directory.GetFiles(
                      appBinDirectory,
                      "*.apk",
                      SearchOption.AllDirectories).Length > 0,
            "Android APK was not generated."))
        {
            return;
        }

        // STEP 3: STAGE APK

        try
        {
            if (File.Exists(stagedApk))
                File.Delete(stagedApk);
        }
        catch (Exception ex)
        {
            Logger.Error(
                $"Could not remove previous staged APK: {ex.Message}");
            return;
        }

        if (!RunPipelineStep(
            "STEP 3 - STAGE APK",
            () => new StageApkTask().StageApk(),
            () => File.Exists(stagedApk)
                  && new FileInfo(stagedApk).Length > 0,
            "APK staging failed."))
        {
            return;
        }

        // STEP 4: VALIDATE APK

        if (!RunPipelineStep(
            "STEP 4 - VALIDATE APK",
            () => new ValidateBuildTask().ValidateApk(),
            () => File.Exists(stagedApk)
                  && new FileInfo(stagedApk).Length > 0,
            "APK validation failed."))
        {
            return;
        }

        // STEP 5: CREATE RELEASE ZIP

        Directory.CreateDirectory(Context.ReleaseOutputDirectory);

        HashSet<string> previousZipFiles =
            new HashSet<string>(
                Directory.GetFiles(
                    Context.ReleaseOutputDirectory,
                    "*.zip"),
                StringComparer.OrdinalIgnoreCase);

        if (!RunPipelineStep(
            "STEP 5 - CREATE RELEASE ZIP",
            () => new CreateReleaseTask().CreateReleaseZip(),
            () => Directory.GetFiles(
                    Context.ReleaseOutputDirectory,
                    "*.zip")
                .Any(file => !previousZipFiles.Contains(file)),
            "A new release ZIP was not created."))
        {
            return;
        }

        Logger.Section("RELEASE COMPLETED SUCCESSFULLY");
        Logger.Success("All five pipeline steps completed.");

        Console.WriteLine();
        Console.WriteLine($"APK Folder     : {Context.ApkOutputDirectory}");
        Console.WriteLine($"Release Folder : {Context.ReleaseOutputDirectory}");
    }

    private static bool RunPipelineStep(
        string stepName,
        Action action,
        Func<bool> verify,
        string failureMessage)
    {
        Logger.Section(stepName);

        Stopwatch stopwatch = Stopwatch.StartNew();

        try
        {
            action();

            if (!verify())
            {
                Logger.Error(failureMessage);
                return false;
            }

            Logger.Success($"{stepName} completed successfully.");
            return true;
        }
        catch (Exception ex)
        {
            Logger.Error($"{stepName} failed: {ex.Message}");
            return false;
        }
        finally
        {
            stopwatch.Stop();

            Console.WriteLine(
                $"Step Duration : {stopwatch.Elapsed:hh\\:mm\\:ss\\.fff}");
        }
    }

    // CLEAR DIRECTORY CONTENTS

    private static void ClearDirectoryContents(string directoryPath)
    {
        Directory.CreateDirectory(directoryPath);

        foreach (string file in Directory.GetFiles(
            directoryPath, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
            File.Delete(file);

            Logger.Success($"Deleted old file: {file}");
        }

        foreach (string directory in Directory.GetDirectories(
            directoryPath, "*", SearchOption.AllDirectories)
            .OrderByDescending(path => path.Length))
        {
            Directory.Delete(directory, false);
        }

        Logger.Success($"Folder cleaned: {directoryPath}");
    }

    // CLEAN ALL PREVIOUS BUILDS

    private static void CleanAllPreviousBuilds()
    {
        Console.WriteLine();

        Logger.Warning(
            "This operation will delete previous Release ZIP files only.");

        Console.WriteLine();

        WriteCentered("Only previous Release ZIP files will be deleted.");
        WriteCentered("APK, bin and obj folders will remain untouched.");

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        WriteCentered("Do you want to continue? (Y/N)");
        Console.ResetColor();

        ConsoleKeyInfo confirmation = Console.ReadKey(true);

        if (confirmation.Key != ConsoleKey.Y)
        {
            Logger.Info("Cleanup cancelled by user.");
            return;
        }

        CleanPreviousReleaseZipFiles();

        Logger.Success("Previous release cleanup completed.");
    }

    private static void ShowBuildInformation()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine();
        WriteCentered(new string('=', 56));
        WriteCentered("BUILD INFORMATION");
        WriteCentered(new string('=', 56));

        Console.ResetColor();
        Console.WriteLine();

        WriteCentered("Project Name   : HairiMobilesApp");
        WriteCentered("Build Tool     : HairiMobilesBuild");
        WriteCentered("Platform       : Android");
        WriteCentered("Framework      : .NET MAUI");
        WriteCentered($"Configuration  : {Settings.Configuration}");
        WriteCentered($"Target         : {Settings.TargetFramework}");
        WriteCentered($"Runtime        : {Settings.RuntimeIdentifier}");
        WriteCentered("Package Format : APK");

        Console.WriteLine();
        WriteCentered(new string('=', 56));
    }

    private static void ShowExitMessage()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine();
        WriteCentered(new string('=', 56));
        WriteCentered("THANK YOU FOR USING HAIRI MOBILES");
        WriteCentered(new string('=', 56));

        Console.ResetColor();
        Console.WriteLine();

        WriteCentered("Build Automation System closed successfully.");
    }
    private static void WaitForKey()
    {
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        WriteCentered("Press any key to return to the main menu...");
        Console.ResetColor();

        Console.ReadKey(true);

        Console.ResetColor();
        Console.Clear();
        Console.SetCursorPosition(0, 0);
    }

    private static void ClearConsoleHistory()
    {
        try
        {
            // Clear terminal scrollback history
            Console.Write("\u001b[3J");

            // Clear visible screen
            Console.Write("\u001b[2J");

            // Move cursor to top-left
            Console.Write("\u001b[H");

            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.ResetColor();
        }
        catch
        {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
        }
    }

}
