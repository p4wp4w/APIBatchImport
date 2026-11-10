using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace APIBatchImport.Services;

/// <summary>
/// Menangani pengiriman HTTP request ke ERP7, ERPX,
/// atau endpoint API lainnya.
/// </summary>
public sealed class ApiCaller : IDisposable
{
    private readonly HttpClient httpClient;

    /// <summary>
    /// Membuat instance ApiCaller dengan timeout tertentu.
    /// </summary>
    /// <param name="timeoutSeconds">
    /// Timeout request dalam detik.
    /// </param>
    public ApiCaller(int timeoutSeconds)
    {
        int safeTimeout =
            Math.Clamp(
                timeoutSeconds,
                5,
                1800);

        var handler =
            new HttpClientHandler
            {
                AutomaticDecompression =
                    DecompressionMethods.GZip |
                    DecompressionMethods.Deflate |
                    DecompressionMethods.Brotli
            };

        httpClient =
            new HttpClient(handler)
            {
                Timeout =
                    TimeSpan.FromSeconds(
                        safeTimeout)
            };
    }

    /// <summary>
    /// Mengirim satu HTTP request.
    /// </summary>
    public async Task<ApiCallResult> SendAsync(
        ApiCallRequest apiRequest,
        CancellationToken cancellationToken)
    {
        var stopwatch =
            Stopwatch.StartNew();

        try
        {
            using var requestMessage =
                CreateHttpRequestMessage(
                    apiRequest);

            using HttpResponseMessage response =
                await httpClient.SendAsync(
                    requestMessage,
                    HttpCompletionOption.ResponseContentRead,
                    cancellationToken);

            string responseBody =
                await ReadResponseBodyAsync(
                    response,
                    cancellationToken);

            stopwatch.Stop();

            return new ApiCallResult
            {
                Sequence =
                    apiRequest.Sequence,

                RunningNumber =
                    apiRequest.RunningNumber,

                Param1 =
                    apiRequest.Param1,

                Param2 =
                    apiRequest.Param2,

                StatusCode =
                    (int)response.StatusCode,

                ReasonPhrase =
                    response.ReasonPhrase ?? "",

                IsSuccess =
                    response.IsSuccessStatusCode,

                DurationMilliseconds =
                    stopwatch.ElapsedMilliseconds,

                RequestBody =
                    apiRequest.RequestBody,

                ResponseBody =
                    responseBody,

                ErrorMessage =
                    "",

                WasCancelled =
                    false
            };
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();

            return new ApiCallResult
            {
                Sequence =
                    apiRequest.Sequence,

                RunningNumber =
                    apiRequest.RunningNumber,

                Param1 =
                    apiRequest.Param1,

                Param2 =
                    apiRequest.Param2,

                StatusCode =
                    null,

                ReasonPhrase =
                    "",

                IsSuccess =
                    false,

                DurationMilliseconds =
                    stopwatch.ElapsedMilliseconds,

                RequestBody =
                    apiRequest.RequestBody,

                ResponseBody =
                    "",

                ErrorMessage =
                    "Request was cancelled.",

                WasCancelled =
                    true
            };
        }
        catch (TaskCanceledException exception)
        {
            stopwatch.Stop();

            return new ApiCallResult
            {
                Sequence =
                    apiRequest.Sequence,

                RunningNumber =
                    apiRequest.RunningNumber,

                Param1 =
                    apiRequest.Param1,

                Param2 =
                    apiRequest.Param2,

                StatusCode =
                    null,

                ReasonPhrase =
                    "",

                IsSuccess =
                    false,

                DurationMilliseconds =
                    stopwatch.ElapsedMilliseconds,

                RequestBody =
                    apiRequest.RequestBody,

                ResponseBody =
                    "",

                ErrorMessage =
                    "The request timed out. " +
                    exception.Message,

                WasCancelled =
                    false
            };
        }
        catch (HttpRequestException exception)
        {
            stopwatch.Stop();

            return new ApiCallResult
            {
                Sequence =
                    apiRequest.Sequence,

                RunningNumber =
                    apiRequest.RunningNumber,

                Param1 =
                    apiRequest.Param1,

                Param2 =
                    apiRequest.Param2,

                StatusCode =
                    exception.StatusCode.HasValue
                        ? (int)exception.StatusCode.Value
                        : null,

                ReasonPhrase =
                    "",

                IsSuccess =
                    false,

                DurationMilliseconds =
                    stopwatch.ElapsedMilliseconds,

                RequestBody =
                    apiRequest.RequestBody,

                ResponseBody =
                    "",

                ErrorMessage =
                    BuildHttpErrorMessage(
                        exception),

                WasCancelled =
                    false
            };
        }
        catch (Exception exception)
        {
            stopwatch.Stop();

            return new ApiCallResult
            {
                Sequence =
                    apiRequest.Sequence,

                RunningNumber =
                    apiRequest.RunningNumber,

                Param1 =
                    apiRequest.Param1,

                Param2 =
                    apiRequest.Param2,

                StatusCode =
                    null,

                ReasonPhrase =
                    "",

                IsSuccess =
                    false,

                DurationMilliseconds =
                    stopwatch.ElapsedMilliseconds,

                RequestBody =
                    apiRequest.RequestBody,

                ResponseBody =
                    "",

                ErrorMessage =
                    exception.Message,

                WasCancelled =
                    false
            };
        }
    }

    /// <summary>
    /// Membentuk HttpRequestMessage berdasarkan konfigurasi
    /// dari MainForm.
    /// </summary>
    private static HttpRequestMessage CreateHttpRequestMessage(
        ApiCallRequest apiRequest)
    {
        var requestMessage =
            new HttpRequestMessage(
                new HttpMethod(
                    apiRequest.HttpMethod),
                apiRequest.ApiUrl);

        ApplyCommonHeaders(
            requestMessage);

        ApplyAuthentication(
            requestMessage,
            apiRequest);

        ApplyCustomHeaders(
            requestMessage,
            apiRequest.CustomHeaders);

        ApplyRequestBody(
            requestMessage,
            apiRequest);

        return requestMessage;
    }

    /// <summary>
    /// Menambahkan header umum.
    /// </summary>
    private static void ApplyCommonHeaders(
        HttpRequestMessage requestMessage)
    {
        requestMessage.Headers.Accept.Clear();

        requestMessage.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue(
                "*/*"));

        requestMessage.Headers.UserAgent.ParseAdd(
            "U4-Bulk-API-Import-Tool/1.0");
    }

    /// <summary>
    /// Mengatur autentikasi berdasarkan Product.
    ///
    /// ERP7:
    /// Basic Authentication menggunakan username/password.
    ///
    /// ERPX:
    /// Bearer Authentication menggunakan authentication token.
    ///
    /// Custom:
    /// Menggunakan Bearer jika token tersedia.
    /// Jika tidak, menggunakan Basic jika username tersedia.
    /// </summary>
    private static void ApplyAuthentication(
        HttpRequestMessage requestMessage,
        ApiCallRequest apiRequest)
    {
        switch (apiRequest.Product.Trim().ToUpperInvariant())
        {
            case "ERP7":
                {
                    ApplyBasicAuthentication(
                        requestMessage,
                        apiRequest.Username,
                        apiRequest.Password);

                    break;
                }

            case "ERPX":
                {
                    ApplyBearerAuthentication(
                        requestMessage,
                        apiRequest.AuthenticationToken);

                    break;
                }

            case "CUSTOM":
                {
                    if (!string.IsNullOrWhiteSpace(
                            apiRequest.AuthenticationToken))
                    {
                        ApplyBearerAuthentication(
                            requestMessage,
                            apiRequest.AuthenticationToken);
                    }
                    else if (!string.IsNullOrWhiteSpace(
                                 apiRequest.Username))
                    {
                        ApplyBasicAuthentication(
                            requestMessage,
                            apiRequest.Username,
                            apiRequest.Password);
                    }

                    break;
                }

            default:
                {
                    throw new InvalidOperationException(
                        $"Unsupported product: {apiRequest.Product}");
                }
        }
    }

    private static void ApplyBasicAuthentication(
        HttpRequestMessage requestMessage,
        string username,
        string password)
    {
        string credentials =
            $"{username}:{password}";

        byte[] credentialBytes =
            Encoding.UTF8.GetBytes(
                credentials);

        string encodedCredentials =
            Convert.ToBase64String(
                credentialBytes);

        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Basic",
                encodedCredentials);
    }

    private static void ApplyBearerAuthentication(
        HttpRequestMessage requestMessage,
        string token)
    {
        string cleanToken =
            CleanBearerToken(token);

        requestMessage.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                cleanToken);
    }

    /// <summary>
    /// Memungkinkan user memasukkan token dengan atau tanpa
    /// tulisan "Bearer".
    /// </summary>
    private static string CleanBearerToken(
        string token)
    {
        string cleanToken =
            token.Trim();

        const string bearerPrefix =
            "Bearer ";

        if (cleanToken.StartsWith(
                bearerPrefix,
                StringComparison.OrdinalIgnoreCase))
        {
            cleanToken =
                cleanToken[
                    bearerPrefix.Length..]
                .Trim();
        }

        return cleanToken;
    }

    /// <summary>
    /// Menambahkan custom headers jika nantinya template
    /// membutuhkan header tambahan.
    /// </summary>
    private static void ApplyCustomHeaders(
        HttpRequestMessage requestMessage,
        Dictionary<string, string> customHeaders)
    {
        foreach (KeyValuePair<string, string> header
                 in customHeaders)
        {
            if (string.IsNullOrWhiteSpace(
                    header.Key))
            {
                continue;
            }

            requestMessage.Headers.TryAddWithoutValidation(
                header.Key.Trim(),
                header.Value);
        }
    }

    /// <summary>
    /// Menambahkan request body untuk POST, PUT, atau PATCH.
    /// GET dan DELETE tidak diberi body.
    /// </summary>
    private static void ApplyRequestBody(
        HttpRequestMessage requestMessage,
        ApiCallRequest apiRequest)
    {
        bool methodSupportsBody =
            apiRequest.HttpMethod.Equals(
                "POST",
                StringComparison.OrdinalIgnoreCase) ||
            apiRequest.HttpMethod.Equals(
                "PUT",
                StringComparison.OrdinalIgnoreCase) ||
            apiRequest.HttpMethod.Equals(
                "PATCH",
                StringComparison.OrdinalIgnoreCase);

        if (!methodSupportsBody)
        {
            return;
        }

        requestMessage.Content =
            new StringContent(
                apiRequest.RequestBody ?? "",
                Encoding.UTF8,
                apiRequest.ContentType);
    }

    /// <summary>
    /// Membaca response body. Response kosong tetap dikembalikan
    /// sebagai string kosong.
    /// </summary>
    private static async Task<string> ReadResponseBodyAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.Content is null)
        {
            return "";
        }

        return await response.Content.ReadAsStringAsync(
            cancellationToken);
    }

    private static string BuildHttpErrorMessage(
        HttpRequestException exception)
    {
        if (exception.StatusCode.HasValue)
        {
            return
                $"HTTP error {(int)exception.StatusCode.Value} " +
                $"({exception.StatusCode.Value}). " +
                exception.Message;
        }

        return exception.Message;
    }

    public void Dispose()
    {
        httpClient.Dispose();
    }
}

/// <summary>
/// Data yang diperlukan untuk mengirim satu API request.
/// </summary>
public sealed class ApiCallRequest
{
    public int Sequence { get; set; }

    public int RunningNumber { get; set; }

    public string Param1 { get; set; } = "";

    public string Param2 { get; set; } = "";

    public string Product { get; set; } = "";

    public string ApiUrl { get; set; } = "";

    public string HttpMethod { get; set; } = "POST";

    public string ContentType { get; set; } =
        "application/json";

    public string Username { get; set; } = "";

    public string Password { get; set; } = "";

    public string AuthenticationToken { get; set; } = "";

    public string RequestBody { get; set; } = "";

    public Dictionary<string, string> CustomHeaders
    {
        get;
        set;
    } = new();
}

/// <summary>
/// Hasil dari satu API request.
/// </summary>
public sealed class ApiCallResult
{
    public int Sequence { get; set; }

    public int RunningNumber { get; set; }

    public string Param1 { get; set; } = "";

    public string Param2 { get; set; } = "";

    public int? StatusCode { get; set; }

    public string ReasonPhrase { get; set; } = "";

    public bool IsSuccess { get; set; }

    public long DurationMilliseconds { get; set; }

    public string RequestBody { get; set; } = "";

    public string ResponseBody { get; set; } = "";

    public string ErrorMessage { get; set; } = "";

    public bool WasCancelled { get; set; }

    public string GetDisplayResponse()
    {
        if (!string.IsNullOrWhiteSpace(
                ErrorMessage))
        {
            return ErrorMessage;
        }

        if (!string.IsNullOrWhiteSpace(
                ResponseBody))
        {
            return ResponseBody;
        }

        if (StatusCode.HasValue)
        {
            return
                $"HTTP {StatusCode.Value} " +
                ReasonPhrase;
        }

        return "No response.";
    }
}