
using System;
using System.IO;
using HairiMobilesBuild.Core;

namespace HairiMobilesBuild.Tasks
{
    public class CleanAllPreviousBuildsTask
    {
        private readonly BuildContext _context;
        private readonly BuildLogger _logger;

        public CleanAllPreviousBuildsTask(
            BuildContext context,
            BuildLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public BuildResult Execute()
        {
            try
            {
                _logger.Section("CLEAN ALL PREVIOUS BUILDS");

                string releaseDirectory = Path.Combine(
                    _context.BuildOutputDirectory,
                    "Release");

                _logger.Info(
                    $"Release Folder: {releaseDirectory}");

                if (!Directory.Exists(releaseDirectory))
                {
                    _logger.Info(
                        "Release folder not found. Nothing to clean.");

                    return BuildResult.Successful(
                        "No previous release ZIP files found.");
                }

                string[] zipFiles = Directory.GetFiles(
                    releaseDirectory,
                    "*.zip",
                    SearchOption.AllDirectories);

                if (zipFiles.Length == 0)
                {
                    _logger.Info(
                        "No previous release ZIP files found.");
                }

                foreach (string zipFile in zipFiles)
                {
                    File.SetAttributes(
                        zipFile,
                        FileAttributes.Normal);

                    File.Delete(zipFile);

                    _logger.Success(
                        $"Deleted previous release: {zipFile}");
                }

                _logger.Success(
                    $"Cleanup completed. {zipFiles.Length} previous ZIP file(s) deleted.");

                return BuildResult.Successful(
                    "Previous release ZIP files cleaned successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(
                    $"Cleanup failed: {ex.Message}");

                return BuildResult.Failed(
                    $"Cleanup failed: {ex.Message}");
            }
        }
    }
}
