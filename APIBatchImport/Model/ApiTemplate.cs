using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIBatchImport.Models;

/// <summary>
/// Configuration that can be saved into a reusable API template.
///
/// Authentication credentials are deliberately excluded.
/// Username, password, and authentication tokens must be
/// entered by the user when the application runs.
/// </summary>
public sealed class ApiTemplate
{
    // =========================================================
    // TEMPLATE INFORMATION
    // =========================================================

    public string Name { get; set; } =
        "New API Template";

    public string Description { get; set; } =
        "";

    // =========================================================
    // API CONFIGURATION
    // =========================================================

    /// <summary>
    /// ERP7, ERPX, or Custom.
    /// </summary>
    public string Product { get; set; } =
        "ERP7";

    /// <summary>
    /// POST, PUT, PATCH, GET, or DELETE.
    /// </summary>
    public string HttpMethod { get; set; } =
        "POST";

    public string ApiUrl { get; set; } =
        "";

    /// <summary>
    /// JSON or XML.
    /// </summary>
    public string BodyType { get; set; } =
        "JSON";

    // =========================================================
    // REQUEST BODY
    // =========================================================

    /// <summary>
    /// API request body.
    ///
    /// The body can contain:
    ///
    /// $PARAM1$
    /// $PARAM2$
    /// </summary>
    public string RequestBody { get; set; } =
        "";

    // =========================================================
    // PARAMETERS
    // =========================================================

    public bool UseParam1 { get; set; } =
        true;

    public bool UseParam2 { get; set; } =
        false;

    // =========================================================
    // NUMBER PROCESS
    // =========================================================

    public int ProcessFrom { get; set; } =
        1;

    public int ProcessTo { get; set; } =
        1;

    // =========================================================
    // PROCESSING OPTIONS
    // =========================================================

    public int TimeoutSeconds { get; set; } =
        100;

    public int DelayMilliseconds { get; set; } =
        0;

    // =========================================================
    // LOGGING OPTIONS
    // =========================================================

    public bool WriteLogFile { get; set; } =
        true;

    public bool LogFailedRequestBody { get; set; } =
        true;

    // =========================================================
    // OPTIONAL CUSTOM HEADERS
    // =========================================================

    /// <summary>
    /// Optional HTTP headers for APIs that require additional
    /// non-sensitive headers.
    ///
    /// Passwords and authentication tokens should never be
    /// stored here.
    /// </summary>
    public Dictionary<string, string> CustomHeaders
    {
        get;
        set;
    } = new();

    // =========================================================
    // TEMPLATE VERSION
    // =========================================================

    /// <summary>
    /// Template format version.
    /// Useful if the template structure changes in the future.
    /// </summary>
    public int TemplateVersion { get; set; } =
        1;
}
