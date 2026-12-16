
using HairiMobilesBuild.Tasks;
using System;
using System.Diagnostics;

namespace HairiMobilesBuild;

internal class Program
{
    private static readonly string[] MenuItems =
    {
        "Build Android Application",
        "Clean Build",
        "Validate APK",
        "Stage APK",
        "Create Release ZIP",
        "Build Information",
        "Exit"
    };

    private static int selectedIndex = 0;

    private static void Main(string[] args)
    {
        Console.Title = "HAIRI MOBILES | Build Automation";
        Console.CursorVisible = false;

        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            ShowDashboard();

            int choice = ShowMenu();

            Console.Clear();

            if (choice == 6)
            {
                ShowExitMessage();
                isRunning = false;
                continue;
            }

            if (choice == 5)
            {
                ShowBuildInformation();
                WaitForKey();
                continue;
            }

            RunSelectedTask(choice);
            WaitForKey();
        }

        Console.Clear();
        Console.CursorVisible = true;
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
        WriteCentered(new string('─', 100));
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        WriteCentered("HAIRI MOBILES - BUILD AUTOMATION SYSTEM");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        WriteCentered(new string('─', 100));
        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;
        WriteCentered("Application : HairiMobilesApp");
        WriteCentered("Build Tool  : HairiMobilesBuild");
        WriteCentered("Platform    : Android");
        WriteCentered("Framework   : .NET MAUI");
        WriteCentered("Build       : Debug");
        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        WriteCentered(new string('─', 100));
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

                if (i == selectedIndex)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Gray;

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
        string taskName = MenuItems[choice];

        Stopwatch stopwatch = Stopwatch.StartNew();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        WriteCentered(new string('=', 56));
        WriteCentered(taskName.ToUpper());
        WriteCentered(new string('=', 56));
        Console.ResetColor();

        try
        {
            switch (choice)
            {
                case 0:
                    new BuildSolutionsTask().BuildAndroidApplication();
                    break;

                case 1:
                    new CleanBuildTask().CleanBuild();
                    break;

                case 2:
                    new ValidateBuildTask().ValidateApk();
                    break;

                case 3:
                    new StageApkTask().StageApk();
                    break;

                case 4:
                    new CreateReleaseTask().CreateReleaseZip();
                    break;
            }

            stopwatch.Stop();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            WriteCentered("Task execution finished.");
            Console.ResetColor();

            WriteCentered(
                $"Duration : {stopwatch.Elapsed:hh\\:mm\\:ss\\.fff}");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            WriteCentered("Task execution failed!");
            WriteCentered($"Error : {ex.Message}");
            Console.ResetColor();

            WriteCentered(
                $"Duration : {stopwatch.Elapsed:hh\\:mm\\:ss\\.fff}");
        }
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
        WriteCentered("Configuration  : Debug");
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

        // Clear previous task output before returning.
        Console.Clear();
    }
}
