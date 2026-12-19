using System;
using System.Collections.Generic;
using System.Text;

namespace HairiMobilesBuild.Core
{

    public class BuildResult
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? OutputPath { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.Now;

        public static BuildResult Successful(string message, string? outputPath = null)
        {
            return new BuildResult
            {
                Success = true,
                Message = message,
                OutputPath = outputPath
            };
        }

        public static BuildResult Failed(string message)
        {
            return new BuildResult
            {
                Success = false,
                Message = message
            };
        }
    }

}
