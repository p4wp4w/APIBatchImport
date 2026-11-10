using APIBatchImport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace APIBatchImport.Services;

/// <summary>
/// Handles loading and saving reusable API templates.
/// </summary>
public static class TemplateService
{
    // =========================================================
    // JSON OPTIONS
    // =========================================================

    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented = true,

            PropertyNameCaseInsensitive = true,

            PropertyNamingPolicy =
                JsonNamingPolicy.CamelCase
        };

    // =========================================================
    // GET TEMPLATE DIRECTORY
    // =========================================================

    /// <summary>
    /// Returns the standard Templates directory beside
    /// the application executable.
    /// </summary>
    public static string GetTemplateDirectory()
    {
        AppPaths.EnsureDirectories();

        return AppPaths.TemplatesDirectory;
    }

    // =========================================================
    // LOAD TEMPLATE
    // =========================================================

    public static async Task<ApiTemplate> LoadAsync(
        string filePath)
    {
        if (string.IsNullOrWhiteSpace(
                filePath))
        {
            throw new ArgumentException(
                "Template file path cannot be empty.",
                nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "The selected template file was not found.",
                filePath);
        }

        await using FileStream stream =
            new(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

        ApiTemplate? template;

        try
        {
            template =
                await JsonSerializer
                    .DeserializeAsync<ApiTemplate>(
                        stream,
                        JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                "The selected file is not a valid " +
                "API Bulk Import template." +
                Environment.NewLine +
                Environment.NewLine +
                exception.Message,
                exception);
        }

        if (template == null)
        {
            throw new InvalidDataException(
                "The selected template is empty or invalid.");
        }

        ValidateTemplate(
            template);

        return template;
    }

    // =========================================================
    // SAVE TEMPLATE
    // =========================================================

    public static async Task SaveAsync(
        string filePath,
        ApiTemplate template)
    {
        if (string.IsNullOrWhiteSpace(
                filePath))
        {
            throw new ArgumentException(
                "Template file path cannot be empty.",
                nameof(filePath));
        }

        ArgumentNullException.ThrowIfNull(
            template);

        ValidateTemplate(
            template);

        string? directory =
            Path.GetDirectoryName(
                filePath);

        if (!string.IsNullOrWhiteSpace(
                directory))
        {
            Directory.CreateDirectory(
                directory);
        }

        string json =
            JsonSerializer.Serialize(
                template,
                JsonOptions);

        await File.WriteAllTextAsync(
            filePath,
            json,
            new UTF8Encoding(
                encoderShouldEmitUTF8Identifier: false));
    }

    // =========================================================
    // GET TEMPLATE FILES
    // =========================================================

    /// <summary>
    /// Returns all JSON template files in the standard
    /// Templates directory.
    /// </summary>
    public static IReadOnlyList<string> GetTemplateFiles()
    {
        AppPaths.EnsureDirectories();

        string templateDirectory =
            AppPaths.TemplatesDirectory;

        if (!Directory.Exists(
                templateDirectory))
        {
            return Array.Empty<string>();
        }

        return Directory
            .GetFiles(
                templateDirectory,
                "*.json",
                SearchOption.TopDirectoryOnly)
            .OrderBy(
                file => Path.GetFileName(file),
                StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    // =========================================================
    // TEMPLATE EXISTS
    // =========================================================

    public static bool TemplateExists(
        string fileName)
    {
        if (string.IsNullOrWhiteSpace(
                fileName))
        {
            return false;
        }

        string completePath =
            Path.Combine(
                GetTemplateDirectory(),
                fileName);

        return File.Exists(
            completePath);
    }

    // =========================================================
    // CREATE SAFE FILE NAME
    // =========================================================

    /// <summary>
    /// Converts a template name into a safe JSON file name.
    ///
    /// Example:
    ///
    /// ERPX Incoming Invoice
    ///
    /// becomes:
    ///
    /// ERPX_Incoming_Invoice.json
    /// </summary>
    public static string CreateSafeFileName(
        string templateName)
    {
        if (string.IsNullOrWhiteSpace(
                templateName))
        {
            templateName =
                "New_Template";
        }

        string safeName =
            templateName.Trim();

        foreach (char invalidCharacter
                 in Path.GetInvalidFileNameChars())
        {
            safeName =
                safeName.Replace(
                    invalidCharacter,
                    '_');
        }

        safeName =
            safeName.Replace(
                ' ',
                '_');

        while (safeName.Contains(
                   "__",
                   StringComparison.Ordinal))
        {
            safeName =
                safeName.Replace(
                    "__",
                    "_");
        }

        safeName =
            safeName.Trim(
                '_');

        if (string.IsNullOrWhiteSpace(
                safeName))
        {
            safeName =
                "New_Template";
        }

        if (!safeName.EndsWith(
                ".json",
                StringComparison.OrdinalIgnoreCase))
        {
            safeName +=
                ".json";
        }

        return safeName;
    }

    // =========================================================
    // CREATE DEFAULT TEMPLATE PATH
    // =========================================================

    public static string CreateDefaultTemplatePath(
        string templateName)
    {
        string fileName =
            CreateSafeFileName(
                templateName);

        return Path.Combine(
            GetTemplateDirectory(),
            fileName);
    }

    // =========================================================
    // VALIDATE TEMPLATE
    // =========================================================

    private static void ValidateTemplate(
        ApiTemplate template)
    {
        // -----------------------------------------------------
        // Template Version
        // -----------------------------------------------------

        if (template.TemplateVersion < 1)
        {
            throw new InvalidDataException(
                "TemplateVersion must be 1 or greater.");
        }

        // -----------------------------------------------------
        // Product
        // -----------------------------------------------------

        string[] supportedProducts =
        {
            "ERP7",
            "ERPX",
            "Custom"
        };

        bool productSupported =
            supportedProducts.Any(
                product =>
                    product.Equals(
                        template.Product,
                        StringComparison.OrdinalIgnoreCase));

        if (!productSupported)
        {
            throw new InvalidDataException(
                $"Unsupported Product: {template.Product}");
        }

        // -----------------------------------------------------
        // HTTP Method
        // -----------------------------------------------------

        string[] supportedHttpMethods =
        {
            "POST",
            "PUT",
            "PATCH",
            "GET",
            "DELETE"
        };

        bool methodSupported =
            supportedHttpMethods.Any(
                method =>
                    method.Equals(
                        template.HttpMethod,
                        StringComparison.OrdinalIgnoreCase));

        if (!methodSupported)
        {
            throw new InvalidDataException(
                $"Unsupported HTTP Method: " +
                $"{template.HttpMethod}");
        }

        // -----------------------------------------------------
        // Body Type
        // -----------------------------------------------------

        bool bodyTypeSupported =
            template.BodyType.Equals(
                "JSON",
                StringComparison.OrdinalIgnoreCase) ||
            template.BodyType.Equals(
                "XML",
                StringComparison.OrdinalIgnoreCase);

        if (!bodyTypeSupported)
        {
            throw new InvalidDataException(
                $"Unsupported Body Type: " +
                $"{template.BodyType}");
        }

        // -----------------------------------------------------
        // Number Process
        // -----------------------------------------------------

        if (template.ProcessFrom < 0)
        {
            throw new InvalidDataException(
                "ProcessFrom cannot be negative.");
        }

        if (template.ProcessTo < 0)
        {
            throw new InvalidDataException(
                "ProcessTo cannot be negative.");
        }

        if (template.ProcessFrom >
            template.ProcessTo)
        {
            throw new InvalidDataException(
                "ProcessFrom cannot be greater than ProcessTo.");
        }

        // -----------------------------------------------------
        // Timeout
        // -----------------------------------------------------

        if (template.TimeoutSeconds < 5 ||
            template.TimeoutSeconds > 1800)
        {
            throw new InvalidDataException(
                "TimeoutSeconds must be between " +
                "5 and 1800 seconds.");
        }

        // -----------------------------------------------------
        // Delay
        // -----------------------------------------------------

        if (template.DelayMilliseconds < 0 ||
            template.DelayMilliseconds > 60000)
        {
            throw new InvalidDataException(
                "DelayMilliseconds must be between " +
                "0 and 60000 milliseconds.");
        }

        // -----------------------------------------------------
        // PARAM1
        // -----------------------------------------------------

        if (template.RequestBody.Contains(
                "$PARAM1$",
                StringComparison.OrdinalIgnoreCase) &&
            !template.UseParam1)
        {
            throw new InvalidDataException(
                "The RequestBody contains $PARAM1$, " +
                "but UseParam1 is false.");
        }

        // -----------------------------------------------------
        // PARAM2
        // -----------------------------------------------------

        if (template.RequestBody.Contains(
                "$PARAM2$",
                StringComparison.OrdinalIgnoreCase) &&
            !template.UseParam2)
        {
            throw new InvalidDataException(
                "The RequestBody contains $PARAM2$, " +
                "but UseParam2 is false.");
        }
    }
}
