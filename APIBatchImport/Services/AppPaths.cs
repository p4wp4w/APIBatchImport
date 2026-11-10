using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIBatchImport.Services;

public static class AppPaths
{
    public static string ApplicationDataDirectory
    {
        get
        {
            string localAppData =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData);

            return Path.Combine(
                localAppData,
                "U4BatchApiImportTool");
        }
    }

    public static string TemplatesDirectory =>
        Path.Combine(
            ApplicationDataDirectory,
            "Templates");

    public static string LogsDirectory =>
        Path.Combine(
            ApplicationDataDirectory,
            "Logs");

    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(
            ApplicationDataDirectory);

        Directory.CreateDirectory(
            TemplatesDirectory);

        Directory.CreateDirectory(
            LogsDirectory);
    }
}
