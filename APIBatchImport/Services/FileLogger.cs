using APIBatchImport.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text;
using System.Threading.Tasks;

namespace APIBatchImport.Services;

public sealed class FileLogger : IAsyncDisposable
{
    private readonly StreamWriter? writer;

    public string? FilePath { get; }

    public bool IsEnabled =>
        writer != null;

    // =========================================================
    // CONSTRUCTOR
    // =========================================================

    public FileLogger(
    bool enabled)
    {
        if (!enabled)
        {
            return;
        }

        AppPaths.EnsureDirectories();

        string logFolder =
            AppPaths.LogsDirectory;

        string fileName =
            $"API_{DateTime.Now:yyyyMMdd_HHmmss}.log";

        FilePath =
            Path.Combine(
                logFolder,
                fileName);

        writer =
            new StreamWriter(
                FilePath,
                append: false,
                new UTF8Encoding(false))
            {
                AutoFlush = true
            };
    }

    // =========================================================
    // START PROCESS
    // =========================================================

    public async Task StartProcessAsync(
        string product,
        string httpMethod,
        string apiUrl,
        string bodyType,
        int from,
        int to,
        int totalRequests)
    {
        if (writer == null)
        {
            return;
        }

        await WriteLineAsync(
            "============================================================");

        await WriteLineAsync(
            "U4 BULK API IMPORT TOOL");

        await WriteLineAsync(
            "============================================================");

        await WriteLineAsync(
            $"Started       : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");

        await WriteLineAsync(
            $"Product       : {product}");

        await WriteLineAsync(
            $"HTTP Method   : {httpMethod}");

        await WriteLineAsync(
            $"API URL       : {SanitizeUrl(apiUrl)}");

        await WriteLineAsync(
            $"Body Type     : {bodyType}");

        await WriteLineAsync(
            $"Process From  : {from}");

        await WriteLineAsync(
            $"Process To    : {to}");

        await WriteLineAsync(
            $"Total Requests: {totalRequests}");

        await WriteLineAsync("");

        await WriteLineAsync(
            "IMPORTANT:");

        await WriteLineAsync(
            "Password and Authentication Token are not recorded.");

        await WriteLineAsync("");

        await WriteLineAsync(
            "------------------------------------------------------------");

        await WriteLineAsync(
            "REQUEST RESULTS");

        await WriteLineAsync(
            "------------------------------------------------------------");
    }

    // =========================================================
    // LOG ONE API RESULT
    // =========================================================

    public async Task LogResultAsync(
        ApiCallResult result,
        bool logFailedRequestBody)
    {
        if (writer == null)
        {
            return;
        }

        string httpStatus =
            result.StatusCode.HasValue
                ? result.StatusCode.Value.ToString()
                : "N/A";

        string resultStatus;

        if (result.WasCancelled)
        {
            resultStatus =
                "CANCELLED";
        }
        else if (result.IsSuccess)
        {
            resultStatus =
                "SUCCESS";
        }
        else
        {
            resultStatus =
                "FAILED";
        }

        await WriteLineAsync("");

        await WriteLineAsync(
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] " +
            $"Request #{result.Sequence}");

        await WriteLineAsync(
            $"Number        : {result.RunningNumber}");

        await WriteLineAsync(
            $"PARAM1        : {result.Param1}");

        await WriteLineAsync(
            $"PARAM2        : {result.Param2}");

        await WriteLineAsync(
            $"HTTP Status   : {httpStatus}");

        if (!string.IsNullOrWhiteSpace(
                result.ReasonPhrase))
        {
            await WriteLineAsync(
                $"Reason         : {result.ReasonPhrase}");
        }

        await WriteLineAsync(
            $"Result         : {resultStatus}");

        await WriteLineAsync(
            $"Duration       : {result.DurationMilliseconds} ms");

        // -----------------------------------------------------
        // ERROR
        // -----------------------------------------------------

        if (!string.IsNullOrWhiteSpace(
                result.ErrorMessage))
        {
            await WriteLineAsync(
                $"Error          : {LimitText(
                    result.ErrorMessage,
                    10000)}");
        }

        // -----------------------------------------------------
        // RESPONSE BODY
        // -----------------------------------------------------

        if (!string.IsNullOrWhiteSpace(
                result.ResponseBody))
        {
            await WriteLineAsync(
                "Response:");

            await WriteLineAsync(
                LimitText(
                    result.ResponseBody,
                    20000));
        }

        // -----------------------------------------------------
        // FAILED REQUEST BODY
        // -----------------------------------------------------

        if (!result.IsSuccess &&
            logFailedRequestBody &&
            !string.IsNullOrWhiteSpace(
                result.RequestBody))
        {
            await WriteLineAsync(
                "Failed Request Body:");

            await WriteLineAsync(
                LimitText(
                    result.RequestBody,
                    20000));
        }

        await WriteLineAsync(
            "------------------------------------------------------------");
    }

    // =========================================================
    // FINISH PROCESS
    // =========================================================

    public async Task FinishProcessAsync(
        int processedCount,
        int successCount,
        int failedCount,
        TimeSpan duration,
        bool cancelled)
    {
        if (writer == null)
        {
            return;
        }

        await WriteLineAsync("");

        await WriteLineAsync(
            "============================================================");

        await WriteLineAsync(
            "SUMMARY");

        await WriteLineAsync(
            "============================================================");

        await WriteLineAsync(
            $"Finished      : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");

        await WriteLineAsync(
            $"Processed     : {processedCount}");

        await WriteLineAsync(
            $"Success       : {successCount}");

        await WriteLineAsync(
            $"Failed        : {failedCount}");

        await WriteLineAsync(
            $"Cancelled     : {cancelled}");

        await WriteLineAsync(
            $"Duration      : {FormatDuration(duration)}");

        if (processedCount > 0)
        {
            double averageMilliseconds =
                duration.TotalMilliseconds /
                processedCount;

            await WriteLineAsync(
                $"Average       : {averageMilliseconds:N0} ms/request");
        }

        await WriteLineAsync(
            "============================================================");
    }

    // =========================================================
    // OPTIONAL MESSAGE
    // =========================================================

    public async Task LogMessageAsync(
        string message)
    {
        if (writer == null)
        {
            return;
        }

        await WriteLineAsync(
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}");
    }

    // =========================================================
    // WRITE LINE
    // =========================================================

    private async Task WriteLineAsync(
        string text)
    {
        if (writer == null)
        {
            return;
        }

        await writer.WriteLineAsync(
            text);
    }

    // =========================================================
    // SANITIZE URL
    // =========================================================

    private static string SanitizeUrl(
        string rawUrl)
    {
        if (!Uri.TryCreate(
                rawUrl,
                UriKind.Absolute,
                out Uri? uri))
        {
            return rawUrl;
        }

        try
        {
            var builder =
                new UriBuilder(uri)
                {
                    UserName = "",
                    Password = ""
                };

            return builder.Uri.ToString();
        }
        catch
        {
            return rawUrl;
        }
    }

    // =========================================================
    // LIMIT TEXT
    // =========================================================

    private static string LimitText(
        string text,
        int maximumLength)
    {
        if (string.IsNullOrEmpty(text))
        {
            return "";
        }

        if (text.Length <= maximumLength)
        {
            return text;
        }

        return
            text[..maximumLength] +
            Environment.NewLine +
            "...[TRUNCATED]";
    }

    // =========================================================
    // FORMAT DURATION
    // =========================================================

    private static string FormatDuration(
        TimeSpan duration)
    {
        if (duration.TotalHours >= 1)
        {
            return duration.ToString(
                @"hh\:mm\:ss\.fff");
        }

        return duration.ToString(
            @"mm\:ss\.fff");
    }

    // =========================================================
    // DISPOSE
    // =========================================================

    public async ValueTask DisposeAsync()
    {
        if (writer != null)
        {
            await writer.FlushAsync();

            await writer.DisposeAsync();
        }
    }
}
