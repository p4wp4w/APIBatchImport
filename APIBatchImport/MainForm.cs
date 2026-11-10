using APIBatchImport.Models;
using APIBatchImport.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace APIBatchImport;

public class MainForm : Form
{
    // =========================================================
    // API CONFIGURATION
    // =========================================================

    private readonly ComboBox cmbProduct = new();
    private readonly ComboBox cmbHttpMethod = new();
    private readonly ComboBox cmbBodyType = new();

    private readonly TextBox txtApiUrl = new();
    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly TextBox txtAuthenticationToken = new();

    private readonly NumericUpDown numTimeoutSeconds = new();

    private readonly ComboBox cmbTemplate = new();

    // =========================================================
    // REQUEST BODY
    // =========================================================

    private readonly GroupBox grpRequestBody = new();
    private readonly TextBox txtRequestBody = new();

    // =========================================================
    // BULK PROCESSING
    // =========================================================

    private readonly CheckBox chkUseParam1 = new();
    private readonly CheckBox chkUseParam2 = new();

    private readonly NumericUpDown numProcessFrom = new();
    private readonly NumericUpDown numProcessTo = new();

    // =========================================================
    // PROCESSING OPTIONS
    // =========================================================

    private readonly NumericUpDown numDelayMilliseconds = new();

    private readonly CheckBox chkWriteLogFile = new();
    private readonly CheckBox chkLogFailedRequestBody = new();

    // =========================================================
    // BUTTONS
    // =========================================================

    private readonly Button btnLoadTemplate = new();
    private readonly Button btnSaveTemplate = new();
    private readonly Button btnOpenLogs = new();
    private readonly Button btnRefreshTemplates = new();

    private readonly Button btnPreviewRequest = new();
    private readonly Button btnTestRequest = new();
    private readonly Button btnCallApi = new();
    private readonly Button btnCancel = new();
    private readonly Button btnClearResults = new();

    // =========================================================
    // PROGRESS / STATUS
    // =========================================================

    private readonly ProgressBar progressBar = new();

    private readonly Label lblStatus = new();
    private readonly Label lblProcessed = new();
    private readonly Label lblSuccess = new();
    private readonly Label lblFailed = new();

    // =========================================================
    // RESULTS
    // =========================================================

    private readonly DataGridView dgvResults = new();
    private readonly Dictionary<string, string> templateFiles = new(StringComparer.OrdinalIgnoreCase);

    // =========================================================
    // PROCESS CONTROL
    // =========================================================

    private CancellationTokenSource? cancellationTokenSource;

    // =========================================================
    // CONSTRUCTOR
    // =========================================================

    public MainForm()
    {
        EnsureApplicationFolders();

        InitializeWindow();

        InitializeControls();

        BuildLayout();

        SetDefaultValues();

        WireEvents();

        UpdateProductControls();

        UpdateParameterControls();

        UpdateLoggingControls();

        UpdateRequestBodyTitle();

        Shown += MainForm_Shown;
    }

    // =========================================================
    // WINDOW
    // =========================================================

    private void InitializeWindow()
    {
        Text = "U4 Bulk API Import Tool";

        Width = 1180;
        Height = 900;

        MinimumSize = new Size(
            980,
            720);

        StartPosition =
            FormStartPosition.CenterScreen;

        AutoScaleMode =
            AutoScaleMode.Font;
    }

    // =========================================================
    // INITIALIZE CONTROLS
    // =========================================================

    private void InitializeControls()
    {
        // =========================================================
        // TEMPLATE DROPDOWN
        // =========================================================

        cmbTemplate.DropDownStyle =
            ComboBoxStyle.DropDownList;

        cmbTemplate.Width =
            300;

        cmbTemplate.DropDownWidth =
            450;


        // =========================================================
        // PRODUCT
        // =========================================================

        cmbProduct.DropDownStyle =
            ComboBoxStyle.DropDownList;

        cmbProduct.Items.AddRange(
            new object[]
            {
            "ERP7",
            "ERPX",
            "Custom"
            });


        // =========================================================
        // HTTP METHOD
        // =========================================================

        cmbHttpMethod.DropDownStyle =
            ComboBoxStyle.DropDownList;

        cmbHttpMethod.Items.AddRange(
            new object[]
            {
            "POST",
            "PUT",
            "PATCH",
            "GET",
            "DELETE"
            });


        // =========================================================
        // BODY TYPE
        // =========================================================

        cmbBodyType.DropDownStyle =
            ComboBoxStyle.DropDownList;

        cmbBodyType.Items.AddRange(
            new object[]
            {
            "JSON",
            "XML"
            });


        // =========================================================
        // API URL
        // =========================================================

        txtApiUrl.PlaceholderText =
            "https://server/api/endpoint";


        // =========================================================
        // USERNAME
        // =========================================================

        txtUsername.PlaceholderText =
            "ERP7 username";


        // =========================================================
        // PASSWORD
        // =========================================================

        txtPassword.PlaceholderText =
            "ERP7 password";

        txtPassword.UseSystemPasswordChar =
            true;


        // =========================================================
        // AUTHENTICATION TOKEN
        // =========================================================

        txtAuthenticationToken.PlaceholderText =
            "ERPX authentication token";

        txtAuthenticationToken.UseSystemPasswordChar =
            true;


        // =========================================================
        // TIMEOUT
        // =========================================================

        numTimeoutSeconds.Minimum =
            5;

        numTimeoutSeconds.Maximum =
            1800;

        numTimeoutSeconds.Width =
            120;


        // =========================================================
        // REQUEST BODY EDITOR
        // =========================================================

        txtRequestBody.Multiline =
            true;

        txtRequestBody.ScrollBars =
            ScrollBars.Both;

        txtRequestBody.WordWrap =
            false;

        txtRequestBody.AcceptsTab =
            true;

        txtRequestBody.Font =
            new Font(
                "Consolas",
                10);

        txtRequestBody.Dock =
            DockStyle.Fill;


        // =========================================================
        // PARAM1
        // =========================================================

        chkUseParam1.Text =
            "Use PARAM1";


        // =========================================================
        // PARAM2
        //
        // Manual Java behavior:
        //
        // PARAM2 = Running Number % 10
        //
        // Example:
        //
        // 20  -> 0
        // 21  -> 1
        // 22  -> 2
        // 23  -> 3
        // 100 -> 0
        // =========================================================

        chkUseParam2.Text =
            "Use PARAM2 (Number % 10)";


        // =========================================================
        // PROCESS FROM
        // =========================================================

        numProcessFrom.Minimum =
            0;

        numProcessFrom.Maximum =
            1_000_000_000;

        numProcessFrom.Width =
            115;


        // =========================================================
        // PROCESS TO
        // =========================================================

        numProcessTo.Minimum =
            0;

        numProcessTo.Maximum =
            1_000_000_000;

        numProcessTo.Width =
            115;


        // =========================================================
        // DELAY BETWEEN REQUESTS
        // =========================================================

        numDelayMilliseconds.Minimum =
            0;

        numDelayMilliseconds.Maximum =
            60_000;

        numDelayMilliseconds.Increment =
            100;

        numDelayMilliseconds.Width =
            110;


        // =========================================================
        // LOGGING OPTIONS
        // =========================================================

        chkWriteLogFile.Text =
            "Write Log File";

        chkLogFailedRequestBody.Text =
            "Log Failed Request Body";


        // =========================================================
        // TEMPLATE BUTTONS
        // =========================================================

        btnLoadTemplate.Text =
            "Load Template";

        btnLoadTemplate.AutoSize =
            true;


        btnSaveTemplate.Text =
            "Save Template";

        btnSaveTemplate.AutoSize =
            true;


        btnRefreshTemplates.Text =
            "Refresh";

        btnRefreshTemplates.AutoSize =
            true;


        btnOpenLogs.Text =
            "Open Logs";

        btnOpenLogs.AutoSize =
            true;


        // =========================================================
        // API BUTTONS
        // =========================================================

        btnPreviewRequest.Text =
            "Preview Request";

        btnPreviewRequest.AutoSize =
            true;


        btnTestRequest.Text =
            "Test Request";

        btnTestRequest.AutoSize =
            true;


        btnCallApi.Text =
            "Call API";

        btnCallApi.AutoSize =
            true;


        btnCancel.Text =
            "Cancel";

        btnCancel.AutoSize =
            true;

        btnCancel.Enabled =
            false;


        btnClearResults.Text =
            "Clear Results";

        btnClearResults.AutoSize =
            true;


        // =========================================================
        // PROGRESS BAR
        // =========================================================

        progressBar.Minimum =
            0;

        progressBar.Maximum =
            100;

        progressBar.Value =
            0;

        progressBar.Width =
            275;

        progressBar.Height =
            25;


        // =========================================================
        // STATUS LABEL
        // =========================================================

        lblStatus.Text =
            "Ready";

        lblStatus.AutoSize =
            true;

        lblStatus.Padding =
            new Padding(
                10,
                5,
                0,
                0);


        // =========================================================
        // COUNTERS
        // =========================================================

        lblProcessed.Text =
            "Processed: 0";

        lblProcessed.AutoSize =
            true;


        lblSuccess.Text =
            "Success: 0";

        lblSuccess.AutoSize =
            true;


        lblFailed.Text =
            "Failed: 0";

        lblFailed.AutoSize =
            true;


        // =========================================================
        // RESULT GRID
        // =========================================================

        dgvResults.ReadOnly =
            true;

        dgvResults.AllowUserToAddRows =
            false;

        dgvResults.AllowUserToDeleteRows =
            false;

        dgvResults.AllowUserToResizeRows =
            false;

        dgvResults.RowHeadersVisible =
            false;

        dgvResults.MultiSelect =
            false;

        dgvResults.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;


        // =========================================================
        // IMPORTANT:
        //
        // Keep fixed row heights.
        // This avoids DataGridView attempting to calculate large
        // dynamic row heights while HTTP results are being added.
        // =========================================================

        dgvResults.AutoSizeRowsMode =
            DataGridViewAutoSizeRowsMode.None;

        dgvResults.RowTemplate.Height =
            24;


        // =========================================================
        // COLUMN HEADERS
        // =========================================================

        dgvResults.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.AutoSize;


        // =========================================================
        // COLUMN WIDTH
        // =========================================================

        dgvResults.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;


        // =========================================================
        // DOCK
        // =========================================================

        dgvResults.Dock =
            DockStyle.Fill;


        // =========================================================
        // VISUAL / SELECTION SETTINGS
        // =========================================================

        dgvResults.BackgroundColor =
            SystemColors.Window;

        dgvResults.BorderStyle =
            BorderStyle.Fixed3D;

        dgvResults.AutoGenerateColumns =
            false;


        // =========================================================
        // ADD COLUMNS
        // =========================================================

        dgvResults.Columns.Clear();


        dgvResults.Columns.Add(
            "Sequence",
            "#");


        dgvResults.Columns.Add(
            "RunningNumber",
            "Number");


        dgvResults.Columns.Add(
            "Param1",
            "PARAM1");


        dgvResults.Columns.Add(
            "Param2",
            "PARAM2");


        dgvResults.Columns.Add(
            "HttpStatus",
            "HTTP");


        dgvResults.Columns.Add(
            "Result",
            "Result");


        dgvResults.Columns.Add(
            "Duration",
            "Duration ms");


        dgvResults.Columns.Add(
            "Response",
            "Response / Error");


        // =========================================================
        // COLUMN RELATIVE WIDTH
        // =========================================================

        dgvResults.Columns["Sequence"]!
            .FillWeight =
            35;


        dgvResults.Columns["RunningNumber"]!
            .FillWeight =
            65;


        dgvResults.Columns["Param1"]!
            .FillWeight =
            65;


        dgvResults.Columns["Param2"]!
            .FillWeight =
            55;


        dgvResults.Columns["HttpStatus"]!
            .FillWeight =
            55;


        dgvResults.Columns["Result"]!
            .FillWeight =
            65;


        dgvResults.Columns["Duration"]!
            .FillWeight =
            70;


        dgvResults.Columns["Response"]!
            .FillWeight =
            250;


        // =========================================================
        // PREVENT RESPONSE FROM CREATING MULTI-LINE ROWS
        // =========================================================

        dgvResults.DefaultCellStyle.WrapMode =
            DataGridViewTriState.False;


        // =========================================================
        // ALIGNMENT
        // =========================================================

        dgvResults.Columns["Sequence"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;


        dgvResults.Columns["RunningNumber"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;


        dgvResults.Columns["Param1"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;


        dgvResults.Columns["Param2"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;


        dgvResults.Columns["HttpStatus"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;


        dgvResults.Columns["Result"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;


        dgvResults.Columns["Duration"]!
            .DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight;


        // =========================================================
        // TOOLTIP FOR LONG RESPONSE
        // =========================================================

        dgvResults.ShowCellToolTips =
            true;
    }

    // =========================================================
    // MAIN FORM SHOW
    // =========================================================

    private async void MainForm_Shown(
    object? sender,
    EventArgs e)
    {
        try
        {
            await RefreshTemplatesAsync();

            if (cmbTemplate.Items.Count > 0)
            {
                lblStatus.Text =
                    $"{cmbTemplate.Items.Count} " +
                    "template(s) available.";
            }
            else
            {
                lblStatus.Text =
                    "No templates found. " +
                    "Create one using Save Template.";
            }
        }
        catch (Exception exception)
        {
            lblStatus.Text =
                "Unable to load template list.";

            MessageBox.Show(
                exception.Message,
                "Template Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // RESULT GRID
    // =========================================================

    private void InitializeResultsGrid()
    {
        dgvResults.ReadOnly = true;

        dgvResults.AllowUserToAddRows =
            false;

        dgvResults.AllowUserToDeleteRows =
            false;

        dgvResults.AllowUserToResizeRows =
            false;

        dgvResults.RowHeadersVisible =
            false;

        dgvResults.MultiSelect =
            false;

        dgvResults.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        dgvResults.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        dgvResults.Dock =
            DockStyle.Fill;

        dgvResults.Columns.Add(
            "Sequence",
            "#");

        dgvResults.Columns.Add(
            "RunningNumber",
            "Number");

        dgvResults.Columns.Add(
            "Param1",
            "PARAM1");

        dgvResults.Columns.Add(
            "Param2",
            "PARAM2");

        dgvResults.Columns.Add(
            "HttpStatus",
            "HTTP");

        dgvResults.Columns.Add(
            "Result",
            "Result");

        dgvResults.Columns.Add(
            "Duration",
            "Duration ms");

        dgvResults.Columns.Add(
            "Response",
            "Response / Error");

        dgvResults.Columns["Sequence"]!.FillWeight =
            35;

        dgvResults.Columns["RunningNumber"]!.FillWeight =
            65;

        dgvResults.Columns["Param1"]!.FillWeight =
            65;

        dgvResults.Columns["Param2"]!.FillWeight =
            55;

        dgvResults.Columns["HttpStatus"]!.FillWeight =
            55;

        dgvResults.Columns["Result"]!.FillWeight =
            65;

        dgvResults.Columns["Duration"]!.FillWeight =
            70;

        dgvResults.Columns["Response"]!.FillWeight =
            250;
    }

    // =========================================================
    // BUILD LAYOUT
    // =========================================================

    private void BuildLayout()
    {
        var mainPanel =
            new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 1,
                RowCount = 6
            };

        mainPanel.RowStyles.Add(
            new RowStyle(
                SizeType.AutoSize));

        mainPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Absolute,
                300));

        mainPanel.RowStyles.Add(
            new RowStyle(
                SizeType.AutoSize));

        mainPanel.RowStyles.Add(
            new RowStyle(
                SizeType.AutoSize));

        mainPanel.RowStyles.Add(
            new RowStyle(
                SizeType.AutoSize));

        mainPanel.RowStyles.Add(
            new RowStyle(
                SizeType.Percent,
                100));

        Controls.Add(
            mainPanel);

        BuildApiConfigurationSection(
            mainPanel);

        BuildRequestBodySection(
            mainPanel);

        BuildBulkProcessingSection(
            mainPanel);

        BuildProcessingOptionsSection(
            mainPanel);

        BuildActionSection(
            mainPanel);

        BuildResultsSection(
            mainPanel);
    }

    // =========================================================
    // API CONFIGURATION UI
    // =========================================================

    private void BuildApiConfigurationSection(
        TableLayoutPanel mainPanel)
    {
        var configurationGroup =
            new GroupBox
            {
                Text = "API Configuration",
                Dock = DockStyle.Top,
                AutoSize = true
            };

        var configurationPanel =
            new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Padding = new Padding(10),
                ColumnCount = 4
            };

        configurationPanel.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Absolute,
                150));

        configurationPanel.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,
                50));

        configurationPanel.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Absolute,
                150));

        configurationPanel.ColumnStyles.Add(
            new ColumnStyle(
                SizeType.Percent,
                50));

        // Product / HTTP Method
        AddConfigurationRow(
            configurationPanel,
            0,
            "Product",
            cmbProduct,
            "HTTP Method",
            cmbHttpMethod);

        // API URL / Body Type
        AddConfigurationRow(
            configurationPanel,
            1,
            "API URL",
            txtApiUrl,
            "Body Type",
            cmbBodyType);

        // Username / Password
        AddConfigurationRow(
            configurationPanel,
            2,
            "User Name",
            txtUsername,
            "Password",
            txtPassword);

        // Token / Timeout
        AddConfigurationRow(
            configurationPanel,
            3,
            "Authentication Token",
            txtAuthenticationToken,
            "Timeout (sec)",
            numTimeoutSeconds);

        // TEMPLATE SELECTION
        
        var templatePanel =
            new FlowLayoutPanel
            {
                AutoSize = true,

                WrapContents = true,

                Padding =
                    new Padding(
                        0,
                        6,
                        0,
                        6)
            };

        templatePanel.Controls.Add(
            CreateLabel("Template"));

        templatePanel.Controls.Add(
            cmbTemplate);

        templatePanel.Controls.Add(
            btnLoadTemplate);

        templatePanel.Controls.Add(
            btnSaveTemplate);

        templatePanel.Controls.Add(
            btnRefreshTemplates);

        templatePanel.Controls.Add(
            btnOpenLogs);

        configurationPanel.Controls.Add(
            templatePanel,
            0,
            4);

        configurationPanel.SetColumnSpan(
            templatePanel,
            4);

        configurationGroup.Controls.Add(
            configurationPanel);

        mainPanel.Controls.Add(
            configurationGroup,
            0,
            0);
    }

    // =========================================================
    // REFRESH Template
    // =========================================================

    private async Task RefreshTemplatesAsync(
    string? selectFilePath = null)
    {
        templateFiles.Clear();

        cmbTemplate.Items.Clear();

        IReadOnlyList<string> files =
            TemplateService.GetTemplateFiles();

        foreach (string filePath in files)
        {
            try
            {
                // Validate that this is really a template file.
                await TemplateService.LoadAsync(
                    filePath);

                // Use FILE NAME as the dropdown display name.
                string displayName =
                    Path.GetFileNameWithoutExtension(
                        filePath);

                // Make filename easier to read.
                displayName =
                    displayName.Replace(
                        "_",
                        " ");

                displayName =
                    displayName.Replace(
                        "-",
                        " ");

                string originalDisplayName =
                    displayName;

                int duplicateNumber = 2;

                while (templateFiles.ContainsKey(
                           displayName))
                {
                    displayName =
                        $"{originalDisplayName} " +
                        $"({duplicateNumber})";

                    duplicateNumber++;
                }

                templateFiles.Add(
                    displayName,
                    filePath);

                cmbTemplate.Items.Add(
                    displayName);
            }
            catch
            {
                // Invalid JSON/template files are ignored.
            }
        }

        // Select newly saved/previously selected template.
        if (!string.IsNullOrWhiteSpace(
                selectFilePath))
        {
            string selectedFullPath =
                Path.GetFullPath(
                    selectFilePath);

            foreach (
                KeyValuePair<string, string> item
                in templateFiles)
            {
                string itemFullPath =
                    Path.GetFullPath(
                        item.Value);

                if (itemFullPath.Equals(
                        selectedFullPath,
                        StringComparison.OrdinalIgnoreCase))
                {
                    cmbTemplate.SelectedItem =
                        item.Key;

                    return;
                }
            }
        }

        if (cmbTemplate.Items.Count > 0)
        {
            cmbTemplate.SelectedIndex = 0;
        }
    }

    // =========================================================
    // REQUEST BODY UI
    // =========================================================

    private void BuildRequestBodySection(
        TableLayoutPanel mainPanel)
    {
        grpRequestBody.Text =
            "Request Body";

        grpRequestBody.Dock =
            DockStyle.Fill;

        grpRequestBody.Padding =
            new Padding(10);

        grpRequestBody.Controls.Add(
            txtRequestBody);

        mainPanel.Controls.Add(
            grpRequestBody,
            0,
            1);
    }

    // =========================================================
    // BULK PROCESS UI
    // =========================================================

    private void BuildBulkProcessingSection(
        TableLayoutPanel mainPanel)
    {
        var bulkGroup =
            new GroupBox
            {
                Text = "Number Process and Parameters",
                Dock = DockStyle.Top,
                AutoSize = true
            };

        var bulkPanel =
            new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(10)
            };

        bulkPanel.Controls.Add(
            chkUseParam1);

        bulkPanel.Controls.Add(
            CreateSpacer(8));

        bulkPanel.Controls.Add(
            chkUseParam2);

        bulkPanel.Controls.Add(
            CreateSpacer(20));

        bulkPanel.Controls.Add(
            CreateLabel("From"));

        bulkPanel.Controls.Add(
            numProcessFrom);

        bulkPanel.Controls.Add(
            CreateLabel("To"));

        bulkPanel.Controls.Add(
            numProcessTo);

        bulkGroup.Controls.Add(
            bulkPanel);

        mainPanel.Controls.Add(
            bulkGroup,
            0,
            2);
    }

    // =========================================================
    // PROCESSING OPTIONS UI
    // =========================================================

    private void BuildProcessingOptionsSection(
        TableLayoutPanel mainPanel)
    {
        var optionsGroup =
            new GroupBox
            {
                Text = "Processing and Logging Options",
                Dock = DockStyle.Top,
                AutoSize = true
            };

        var optionsPanel =
            new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(10)
            };

        optionsPanel.Controls.Add(
            CreateLabel(
                "Delay between requests (ms)"));

        optionsPanel.Controls.Add(
            numDelayMilliseconds);

        optionsPanel.Controls.Add(
            CreateSpacer(20));

        optionsPanel.Controls.Add(
            chkWriteLogFile);

        optionsPanel.Controls.Add(
            chkLogFailedRequestBody);

        optionsGroup.Controls.Add(
            optionsPanel);

        mainPanel.Controls.Add(
            optionsGroup,
            0,
            3);
    }

    // =========================================================
    // ACTION UI
    // =========================================================

    private void BuildActionSection(
        TableLayoutPanel mainPanel)
    {
        var actionContainer =
            new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 2,
                Padding =
                    new Padding(
                        0,
                        8,
                        0,
                        8)
            };

        var buttonPanel =
            new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true
            };

        buttonPanel.Controls.Add(
            btnPreviewRequest);

        buttonPanel.Controls.Add(
            btnTestRequest);

        buttonPanel.Controls.Add(
            btnCallApi);

        buttonPanel.Controls.Add(
            btnCancel);

        buttonPanel.Controls.Add(
            btnClearResults);

        buttonPanel.Controls.Add(
            CreateSpacer(20));

        buttonPanel.Controls.Add(
            progressBar);

        buttonPanel.Controls.Add(
            lblStatus);

        var counterPanel =
            new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding =
                    new Padding(
                        0,
                        5,
                        0,
                        0)
            };

        counterPanel.Controls.Add(
            lblProcessed);

        counterPanel.Controls.Add(
            CreateSpacer(20));

        counterPanel.Controls.Add(
            lblSuccess);

        counterPanel.Controls.Add(
            CreateSpacer(20));

        counterPanel.Controls.Add(
            lblFailed);

        actionContainer.Controls.Add(
            buttonPanel,
            0,
            0);

        actionContainer.Controls.Add(
            counterPanel,
            0,
            1);

        mainPanel.Controls.Add(
            actionContainer,
            0,
            4);
    }

    // =========================================================
    // RESULTS UI
    // =========================================================

    private void BuildResultsSection(
        TableLayoutPanel mainPanel)
    {
        var resultsGroup =
            new GroupBox
            {
                Text = "API Results",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

        resultsGroup.Controls.Add(
            dgvResults);

        mainPanel.Controls.Add(
            resultsGroup,
            0,
            5);
    }

    // =========================================================
    // LAYOUT HELPERS
    // =========================================================

    private static void AddConfigurationRow(
        TableLayoutPanel panel,
        int row,
        string leftLabelText,
        Control leftControl,
        string rightLabelText,
        Control rightControl)
    {
        panel.RowStyles.Add(
            new RowStyle(
                SizeType.AutoSize));

        panel.Controls.Add(
            CreateLabel(leftLabelText),
            0,
            row);

        leftControl.Dock =
            DockStyle.Fill;

        leftControl.Margin =
            new Padding(
                3,
                3,
                12,
                3);

        panel.Controls.Add(
            leftControl,
            1,
            row);

        panel.Controls.Add(
            CreateLabel(rightLabelText),
            2,
            row);

        rightControl.Dock =
            DockStyle.Fill;

        rightControl.Margin =
            new Padding(3);

        panel.Controls.Add(
            rightControl,
            3,
            row);
    }

    private static Label CreateLabel(
        string text)
    {
        return new Label
        {
            Text = text,

            AutoSize = true,

            Anchor =
                AnchorStyles.Left,

            Margin =
                new Padding(
                    5,
                    8,
                    5,
                    5)
        };
    }

    private static Label CreateSpacer(
        int width)
    {
        return new Label
        {
            Text = "",
            AutoSize = false,
            Width = width,
            Height = 10
        };
    }

    // =========================================================
    // DEFAULT VALUES
    // =========================================================

    private void SetDefaultValues()
    {
        cmbProduct.SelectedItem =
            "ERP7";

        cmbHttpMethod.SelectedItem =
            "POST";

        cmbBodyType.SelectedItem =
            "JSON";

        numTimeoutSeconds.Value =
            100;

        chkUseParam1.Checked =
            true;

        chkUseParam2.Checked =
            true;

        numProcessFrom.Value =
            20;

        numProcessTo.Value =
            23;

        numDelayMilliseconds.Value =
            0;

        chkWriteLogFile.Checked =
            true;

        chkLogFailedRequestBody.Checked =
            true;

        SetJsonExample();

        ResetProgress();
    }

    // =========================================================
    // EVENTS
    // =========================================================

    private void WireEvents()
    {
        cmbProduct.SelectedIndexChanged +=
            CmbProduct_SelectedIndexChanged;

        cmbBodyType.SelectedIndexChanged +=
            CmbBodyType_SelectedIndexChanged;

        chkUseParam1.CheckedChanged +=
            ChkParameter_CheckedChanged;

        chkUseParam2.CheckedChanged +=
            ChkParameter_CheckedChanged;

        chkWriteLogFile.CheckedChanged +=
            ChkWriteLogFile_CheckedChanged;

        numProcessFrom.ValueChanged +=
            NumberProcess_ValueChanged;

        numProcessTo.ValueChanged +=
            NumberProcess_ValueChanged;

        btnLoadTemplate.Click +=
            BtnLoadTemplate_Click;

        btnSaveTemplate.Click +=
            BtnSaveTemplate_Click;

        btnOpenLogs.Click +=
            BtnOpenLogs_Click;

        btnPreviewRequest.Click +=
            BtnPreviewRequest_Click;

        btnTestRequest.Click +=
            BtnTestRequest_Click;

        btnCallApi.Click +=
            BtnCallApi_Click;

        btnCancel.Click +=
            BtnCancel_Click;

        btnClearResults.Click +=
            BtnClearResults_Click;

        btnRefreshTemplates.Click +=  BtnRefreshTemplates_Click;
    }

    // =========================================================
    // PRODUCT CHANGED
    // =========================================================

    private void CmbProduct_SelectedIndexChanged(
        object? sender,
        EventArgs e)
    {
        UpdateProductControls();
    }

    // =========================================================
    // BODY TYPE CHANGED
    // =========================================================

    private void CmbBodyType_SelectedIndexChanged(
        object? sender,
        EventArgs e)
    {
        UpdateRequestBodyTitle();

        if (!ShouldReplaceCurrentExample())
        {
            return;
        }

        if (cmbBodyType.Text == "XML")
        {
            SetXmlExample();
        }
        else
        {
            SetJsonExample();
        }
    }

    // =========================================================
    // PARAMETER CHANGED
    // =========================================================

    private void ChkParameter_CheckedChanged(
        object? sender,
        EventArgs e)
    {
        UpdateParameterControls();
    }

    // =========================================================
    // LOGGING CHANGED
    // =========================================================

    private void ChkWriteLogFile_CheckedChanged(
        object? sender,
        EventArgs e)
    {
        UpdateLoggingControls();
    }

    // =========================================================
    // NUMBER PROCESS CHANGED
    // =========================================================

    private void NumberProcess_ValueChanged(
        object? sender,
        EventArgs e)
    {
        UpdateExpectedTotalStatus();
    }

    // =========================================================
    // PRODUCT BEHAVIOR
    // =========================================================

    private void UpdateProductControls()
    {
        switch (cmbProduct.Text)
        {
            case "ERP7":

                txtUsername.Enabled =
                    true;

                txtPassword.Enabled =
                    true;

                txtAuthenticationToken.Enabled =
                    false;

                txtAuthenticationToken.Clear();

                txtUsername.BackColor =
                    SystemColors.Window;

                txtPassword.BackColor =
                    SystemColors.Window;

                txtAuthenticationToken.BackColor =
                    SystemColors.Control;

                break;

            case "ERPX":

                txtUsername.Enabled =
                    false;

                txtPassword.Enabled =
                    false;

                txtAuthenticationToken.Enabled =
                    true;

                txtUsername.Clear();
                txtPassword.Clear();

                txtUsername.BackColor =
                    SystemColors.Control;

                txtPassword.BackColor =
                    SystemColors.Control;

                txtAuthenticationToken.BackColor =
                    SystemColors.Window;

                break;

            default:

                txtUsername.Enabled =
                    true;

                txtPassword.Enabled =
                    true;

                txtAuthenticationToken.Enabled =
                    true;

                txtUsername.BackColor =
                    SystemColors.Window;

                txtPassword.BackColor =
                    SystemColors.Window;

                txtAuthenticationToken.BackColor =
                    SystemColors.Window;

                break;
        }
    }

    // =========================================================
    // REQUEST BODY TITLE
    // =========================================================

    private void UpdateRequestBodyTitle()
    {
        string bodyType =
            string.IsNullOrWhiteSpace(
                cmbBodyType.Text)
                ? "JSON"
                : cmbBodyType.Text;

        grpRequestBody.Text =
            $"Request Body - {bodyType} " +
            "($PARAM1$ and $PARAM2$ supported)";
    }

    // =========================================================
    // CHECK DEFAULT EXAMPLE
    // =========================================================

    private bool ShouldReplaceCurrentExample()
    {
        if (string.IsNullOrWhiteSpace(
                txtRequestBody.Text))
        {
            return true;
        }

        if (txtRequestBody.Text.Contains(
                "\"invoiceNumber\": \"AS$PARAM1$\"",
                StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (txtRequestBody.Text.Contains(
                "<invoiceNumber>AS$PARAM1$</invoiceNumber>",
                StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    // =========================================================
    // JSON EXAMPLE
    // =========================================================

    private void SetJsonExample()
    {
        txtRequestBody.Text =
@"{
  ""companyId"": ""EN"",
  ""transactionType"": ""IN"",
  ""transactionDate"": ""2024-07-11"",
  ""invoiceNumber"": ""AS$PARAM1$"",
  ""supplierId"": ""1000$PARAM2$"",
  ""description"": ""Bulk API test"",
  ""status"": ""N"",
  ""payableCurrencyAmount"": -100.0,
  ""paymentMethod"": ""IP"",
  ""paymentCurrency"": ""GBP"",
  ""invoiceDetails"": [
    {
      ""accountingInformation"": {
        ""account"": ""4010""
      },
      ""lineNumber"": 1,
      ""currencyAmount"": 100.0,
      ""taxInformation"": {
        ""taxCode"": ""D3"",
        ""taxSystem"": ""AS""
      }
    }
  ]
}";
    }

    // =========================================================
    // XML EXAMPLE
    // =========================================================

    private void SetXmlExample()
    {
        txtRequestBody.Text =
@"<registeredIncomingInvoice>
  <companyId>EN</companyId>
  <transactionType>IN</transactionType>
  <transactionDate>2024-07-11</transactionDate>
  <invoiceNumber>AS$PARAM1$</invoiceNumber>
  <supplierId>1000$PARAM2$</supplierId>
  <description>Bulk API test</description>
  <status>N</status>
  <payableCurrencyAmount>-100.0</payableCurrencyAmount>
  <paymentMethod>IP</paymentMethod>
  <paymentCurrency>GBP</paymentCurrency>
</registeredIncomingInvoice>";
    }

    // =========================================================
    // PARAMETER CONTROLS
    // =========================================================

    private void UpdateParameterControls()
    {
        bool rangeRequired =
            chkUseParam1.Checked ||
            chkUseParam2.Checked;

        numProcessFrom.Enabled =
            rangeRequired;

        numProcessTo.Enabled =
            rangeRequired;

        UpdateExpectedTotalStatus();
    }

    // =========================================================
    // TOTAL REQUEST STATUS
    // =========================================================

    private void UpdateExpectedTotalStatus()
    {
        if (numProcessFrom.Value >
            numProcessTo.Value)
        {
            lblStatus.Text =
                "From must be less than or equal to To.";

            return;
        }

        int total =
            GetTotalProcessCount();

        lblStatus.Text =
            $"Ready. Total requests: {total}.";
    }

    // =========================================================
    // TOTAL PROCESS COUNT
    // =========================================================

    private int GetTotalProcessCount()
    {
        decimal difference =
            numProcessTo.Value -
            numProcessFrom.Value +
            1;

        if (difference < 1)
        {
            return 0;
        }

        if (difference > int.MaxValue)
        {
            return int.MaxValue;
        }

        return (int)difference;
    }

    // =========================================================
    // PARAM1
    // =========================================================

    private string GetParam1Value(
        int runningNumber)
    {
        if (!chkUseParam1.Checked)
        {
            return "";
        }

        return runningNumber.ToString();
    }

    // =========================================================
    // PARAM2
    // =========================================================

    private string GetParam2Value(
        int runningNumber)
    {
        if (!chkUseParam2.Checked)
        {
            return "";
        }

        return (runningNumber % 10)
            .ToString();
    }

    // =========================================================
    // GENERATE REQUEST BODY
    // =========================================================

    private string GenerateRequestBody(
        int runningNumber)
    {
        string generatedBody =
            txtRequestBody.Text;

        if (chkUseParam1.Checked)
        {
            generatedBody =
                ReplaceParameter(
                    generatedBody,
                    "$PARAM1$",
                    GetParam1Value(
                        runningNumber));
        }

        if (chkUseParam2.Checked)
        {
            generatedBody =
                ReplaceParameter(
                    generatedBody,
                    "$PARAM2$",
                    GetParam2Value(
                        runningNumber));
        }

        return generatedBody;
    }

    // =========================================================
    // REPLACE PARAMETER
    // =========================================================

    private static string ReplaceParameter(
        string input,
        string parameterName,
        string parameterValue)
    {
        return input.Replace(
            parameterName,
            parameterValue,
            StringComparison.OrdinalIgnoreCase);
    }

    // =========================================================
    // CONTENT TYPE
    // =========================================================

    private string GetContentType()
    {
        if (cmbBodyType.Text == "XML")
        {
            return "application/xml";
        }

        return "application/json";
    }

    // =========================================================
    // VALIDATION
    // =========================================================

    private bool ValidateConfiguration(
        out string validationError)
    {
        validationError = "";

        // -----------------------------------------------------
        // API URL
        // -----------------------------------------------------

        if (string.IsNullOrWhiteSpace(
                txtApiUrl.Text))
        {
            validationError =
                "API URL cannot be empty.";

            return false;
        }

        if (!Uri.TryCreate(
                txtApiUrl.Text.Trim(),
                UriKind.Absolute,
                out var apiUri))
        {
            validationError =
                "Please enter a valid API URL.";

            return false;
        }

        if (apiUri.Scheme !=
                Uri.UriSchemeHttp &&
            apiUri.Scheme !=
                Uri.UriSchemeHttps)
        {
            validationError =
                "API URL must use HTTP or HTTPS.";

            return false;
        }

        // -----------------------------------------------------
        // ERP7 Authentication
        // -----------------------------------------------------

        if (cmbProduct.Text == "ERP7")
        {
            if (string.IsNullOrWhiteSpace(
                    txtUsername.Text))
            {
                validationError =
                    "User Name is required for ERP7.";

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                    txtPassword.Text))
            {
                validationError =
                    "Password is required for ERP7.";

                return false;
            }
        }

        // -----------------------------------------------------
        // ERPX Authentication
        // -----------------------------------------------------

        if (cmbProduct.Text == "ERPX")
        {
            if (string.IsNullOrWhiteSpace(
                    txtAuthenticationToken.Text))
            {
                validationError =
                    "Authentication Token is required for ERPX.";

                return false;
            }
        }

        // -----------------------------------------------------
        // Number Process Range
        // -----------------------------------------------------

        if (numProcessFrom.Value >
            numProcessTo.Value)
        {
            validationError =
                "Number Process From must be less than " +
                "or equal to Number Process To.";

            return false;
        }

        // -----------------------------------------------------
        // Request Body
        // -----------------------------------------------------

        bool methodRequiresBody =
            cmbHttpMethod.Text == "POST" ||
            cmbHttpMethod.Text == "PUT" ||
            cmbHttpMethod.Text == "PATCH";

        if (methodRequiresBody &&
            string.IsNullOrWhiteSpace(
                txtRequestBody.Text))
        {
            validationError =
                $"Request Body cannot be empty for " +
                $"{cmbHttpMethod.Text}.";

            return false;
        }

        // -----------------------------------------------------
        // PARAM1 validation
        // -----------------------------------------------------

        if (txtRequestBody.Text.Contains(
                "$PARAM1$",
                StringComparison.OrdinalIgnoreCase) &&
            !chkUseParam1.Checked)
        {
            validationError =
                "Request Body contains $PARAM1$, " +
                "but Use PARAM1 is not selected.";

            return false;
        }

        // -----------------------------------------------------
        // PARAM2 validation
        // -----------------------------------------------------

        if (txtRequestBody.Text.Contains(
                "$PARAM2$",
                StringComparison.OrdinalIgnoreCase) &&
            !chkUseParam2.Checked)
        {
            validationError =
                "Request Body contains $PARAM2$, " +
                "but Use PARAM2 is not selected.";

            return false;
        }

        // -----------------------------------------------------
        // Generate sample body using From
        // -----------------------------------------------------

        int sampleRunningNumber =
            (int)numProcessFrom.Value;

        string generatedBody =
            GenerateRequestBody(
                sampleRunningNumber);

        // -----------------------------------------------------
        // Validate JSON
        // -----------------------------------------------------

        if (cmbBodyType.Text == "JSON" &&
            methodRequiresBody)
        {
            try
            {
                using JsonDocument document =
                    JsonDocument.Parse(
                        generatedBody);
            }
            catch (JsonException exception)
            {
                validationError =
                    "Generated JSON Request Body is invalid." +
                    Environment.NewLine +
                    Environment.NewLine +
                    exception.Message;

                return false;
            }
        }

        // -----------------------------------------------------
        // Validate XML
        // -----------------------------------------------------

        if (cmbBodyType.Text == "XML" &&
            methodRequiresBody)
        {
            try
            {
                XDocument.Parse(
                    generatedBody);
            }
            catch (Exception exception)
            {
                validationError =
                    "Generated XML Request Body is invalid." +
                    Environment.NewLine +
                    Environment.NewLine +
                    exception.Message;

                return false;
            }
        }

        // -----------------------------------------------------
        // Validate timeout
        // -----------------------------------------------------

        if (numTimeoutSeconds.Value < 5)
        {
            validationError =
                "Timeout must be at least 5 seconds.";

            return false;
        }

        return true;
    }

    // =========================================================
    // LOGGING CONTROLS
    // =========================================================

    private void UpdateLoggingControls()
    {
        chkLogFailedRequestBody.Enabled =
            chkWriteLogFile.Checked;

        if (!chkWriteLogFile.Checked)
        {
            chkLogFailedRequestBody.Checked =
                false;
        }
    }

    // =========================================================
    // LOAD TEMPLATE
    // =========================================================

    private async void BtnLoadTemplate_Click(
    object? sender,
    EventArgs e)
    {
        try
        {
            if (cmbTemplate.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a template.",
                    "Load Template",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string templateName =
                cmbTemplate.SelectedItem.ToString()
                ?? "";

            if (!templateFiles.TryGetValue(
                    templateName,
                    out string? templatePath))
            {
                MessageBox.Show(
                    "The selected template could not be found.",
                    "Load Template",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                await RefreshTemplatesAsync();

                return;
            }

            ApiTemplate template =
                await TemplateService.LoadAsync(
                    templatePath);

            ApplyTemplateToScreen(
                template);

            lblStatus.Text =
                $"Template loaded: {template.Name}";

            MessageBox.Show(
                $"Template loaded successfully." +
                Environment.NewLine +
                Environment.NewLine +
                $"Name: {template.Name}" +
                Environment.NewLine +
                $"Product: {template.Product}" +
                Environment.NewLine +
                $"Method: {template.HttpMethod}" +
                Environment.NewLine +
                $"Body Type: {template.BodyType}" +
                Environment.NewLine +
                $"Process: {template.ProcessFrom} " +
                $"to {template.ProcessTo}" +
                Environment.NewLine +
                Environment.NewLine +
                "Please enter the required authentication credentials.",
                "Template Loaded",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            lblStatus.Text =
                "Unable to load template.";

            MessageBox.Show(
                exception.Message,
                "Load Template Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // SAVE TEMPLATE
    // =========================================================

    private async void BtnSaveTemplate_Click(
    object? sender,
    EventArgs e)
    {
        try
        {
            // Validate the configuration first.
            //
            // We deliberately do not call ValidateConfiguration()
            // because that method requires credentials.
            // Credentials are intentionally not stored in templates.

            if (string.IsNullOrWhiteSpace(
                    cmbProduct.Text))
            {
                MessageBox.Show(
                    "Please select a Product.",
                    "Template Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    cmbHttpMethod.Text))
            {
                MessageBox.Show(
                    "Please select an HTTP Method.",
                    "Template Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(
                    cmbBodyType.Text))
            {
                MessageBox.Show(
                    "Please select a Body Type.",
                    "Template Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (numProcessFrom.Value >
                numProcessTo.Value)
            {
                MessageBox.Show(
                    "Number Process From cannot be greater than To.",
                    "Template Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Create template object from current screen.

            ApiTemplate template =
                ReadTemplateFromScreen();

            string templateDirectory =
                TemplateService.GetTemplateDirectory();

            string suggestedFileName =
                TemplateService.CreateSafeFileName(
                    template.Name);

            using var dialog =
                new SaveFileDialog
                {
                    Title =
                        "Save API Template",

                    Filter =
                        "API Template (*.json)|*.json",

                    DefaultExt =
                        "json",

                    AddExtension =
                        true,

                    InitialDirectory =
                        templateDirectory,

                    FileName =
                        suggestedFileName,

                    OverwritePrompt =
                        true,

                    RestoreDirectory =
                        true
                };

            DialogResult dialogResult =
                dialog.ShowDialog(this);

            if (dialogResult !=
                DialogResult.OK)
            {
                return;
            }

            // Use the selected filename as the template name
            // if the current template still has its generic name.

            if (string.IsNullOrWhiteSpace(
                    template.Name) ||
                template.Name.Equals(
                    "New API Template",
                    StringComparison.OrdinalIgnoreCase))
            {
                template.Name =
                    Path.GetFileNameWithoutExtension(
                        dialog.FileName);
            }

            template.Name =
                Path.GetFileNameWithoutExtension(
                    dialog.FileName)
                .Replace("_", " ")
                .Replace("-", " ");

            await TemplateService.SaveAsync(
                dialog.FileName,
                template);

            await RefreshTemplatesAsync(
                dialog.FileName);

            lblStatus.Text =
                $"Template saved: " +
                $"{Path.GetFileName(dialog.FileName)}";

            MessageBox.Show(
                $"Template saved successfully." +
                Environment.NewLine +
                Environment.NewLine +
                $"File:" +
                Environment.NewLine +
                dialog.FileName +
                Environment.NewLine +
                Environment.NewLine +
                "Username, password, and authentication token " +
                "were not saved.",
                "Template Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            lblStatus.Text =
                "Unable to save template.";

            MessageBox.Show(
                exception.Message,
                "Save Template Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // READ TEMPLATE
    // =========================================================

    private ApiTemplate ReadTemplateFromScreen()
    {
        string templateName =
            $"{cmbProduct.Text} " +
            $"{cmbHttpMethod.Text} Template";

        var template =
            new ApiTemplate
            {
                Name =
                    templateName,

                Description =
                    "API Bulk Import Template",

                Product =
                    cmbProduct.Text,

                HttpMethod =
                    cmbHttpMethod.Text,

                ApiUrl =
                    txtApiUrl.Text.Trim(),

                BodyType =
                    cmbBodyType.Text,

                RequestBody =
                    txtRequestBody.Text,

                UseParam1 =
                    chkUseParam1.Checked,

                UseParam2 =
                    chkUseParam2.Checked,

                ProcessFrom =
                    (int)numProcessFrom.Value,

                ProcessTo =
                    (int)numProcessTo.Value,

                TimeoutSeconds =
                    (int)numTimeoutSeconds.Value,

                DelayMilliseconds =
                    (int)numDelayMilliseconds.Value,

                WriteLogFile =
                    chkWriteLogFile.Checked,

                LogFailedRequestBody =
                    chkLogFailedRequestBody.Checked,

                TemplateVersion =
                    1
            };

        return template;
    }

    // =========================================================
    // APPLY TEMPLATE
    // =========================================================

    private void ApplyTemplateToScreen(
    ApiTemplate template)
    {
        // =====================================================
        // PRODUCT
        // =====================================================

        SetComboBoxValue(
            cmbProduct,
            template.Product,
            "ERP7");

        // =====================================================
        // HTTP METHOD
        // =====================================================

        SetComboBoxValue(
            cmbHttpMethod,
            template.HttpMethod,
            "POST");

        // =====================================================
        // BODY TYPE
        // =====================================================

        SetComboBoxValue(
            cmbBodyType,
            template.BodyType,
            "JSON");

        // =====================================================
        // API URL
        // =====================================================

        txtApiUrl.Text =
            template.ApiUrl;

        // =====================================================
        // REQUEST BODY
        // =====================================================

        txtRequestBody.Text =
            template.RequestBody;

        // =====================================================
        // PARAMETERS
        // =====================================================

        chkUseParam1.Checked =
            template.UseParam1;

        chkUseParam2.Checked =
            template.UseParam2;

        // =====================================================
        // NUMBER PROCESS
        // =====================================================

        numProcessFrom.Value =
            ClampNumericValue(
                template.ProcessFrom,
                numProcessFrom);

        numProcessTo.Value =
            ClampNumericValue(
                template.ProcessTo,
                numProcessTo);

        // =====================================================
        // TIMEOUT
        // =====================================================

        numTimeoutSeconds.Value =
            ClampNumericValue(
                template.TimeoutSeconds,
                numTimeoutSeconds);

        // =====================================================
        // DELAY
        // =====================================================

        numDelayMilliseconds.Value =
            ClampNumericValue(
                template.DelayMilliseconds,
                numDelayMilliseconds);

        // =====================================================
        // LOGGING
        // =====================================================

        chkWriteLogFile.Checked =
            template.WriteLogFile;

        chkLogFailedRequestBody.Checked =
            template.WriteLogFile &&
            template.LogFailedRequestBody;

        // =====================================================
        // SECURITY
        //
        // Never load credentials from a template.
        // =====================================================

        txtUsername.Clear();

        txtPassword.Clear();

        txtAuthenticationToken.Clear();

        // =====================================================
        // REFRESH SCREEN LOGIC
        // =====================================================

        UpdateProductControls();

        UpdateParameterControls();

        UpdateLoggingControls();

        UpdateRequestBodyTitle();

        UpdateExpectedTotalStatus();
    }

    // =========================================================
    // Set ComboBox
    // =========================================================

    private static void SetComboBoxValue(
    ComboBox comboBox,
    string value,
    string fallbackValue)
    {
        string requestedValue =
            value?.Trim() ?? "";

        foreach (object item
                 in comboBox.Items)
        {
            string itemText =
                item.ToString() ?? "";

            if (itemText.Equals(
                    requestedValue,
                    StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedItem =
                    item;

                return;
            }
        }

        foreach (object item
                 in comboBox.Items)
        {
            string itemText =
                item.ToString() ?? "";

            if (itemText.Equals(
                    fallbackValue,
                    StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedItem =
                    item;

                return;
            }
        }

        if (comboBox.Items.Count > 0)
        {
            comboBox.SelectedIndex =
                0;
        }
    }

    // =========================================================
    // ClampNumericValue
    // =========================================================

    private static decimal ClampNumericValue(
    int value,
    NumericUpDown control)
    {
        decimal numericValue =
            value;

        if (numericValue <
            control.Minimum)
        {
            return control.Minimum;
        }

        if (numericValue >
            control.Maximum)
        {
            return control.Maximum;
        }

        return numericValue;
    }

    // =========================================================
    // Ensure Application Folders
    // =========================================================

    private static void EnsureApplicationFolders()
    {
        AppPaths.EnsureDirectories();
    }

    // =========================================================
    // OPEN LOGS
    // =========================================================

    private void BtnOpenLogs_Click(
    object? sender,
    EventArgs e)
    {
        try
        {
            AppPaths.EnsureDirectories();

            Process.Start(
                new ProcessStartInfo
                {
                    FileName =
                        AppPaths.LogsDirectory,

                    UseShellExecute =
                        true
                });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                exception.ToString(),
                "Unable to open log folder",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // PREVIEW REQUEST
    // =========================================================

    private void BtnPreviewRequest_Click(
        object? sender,
        EventArgs e)
    {
        int runningNumber =
            (int)numProcessFrom.Value;

        string param1 =
            GetParam1Value(
                runningNumber);

        string param2 =
            GetParam2Value(
                runningNumber);

        string generatedBody =
            GenerateRequestBody(
                runningNumber);

        string preview =
            "REQUEST PREVIEW" +
            Environment.NewLine +
            "========================================" +
            Environment.NewLine +
            $"Product: {cmbProduct.Text}" +
            Environment.NewLine +
            $"HTTP Method: {cmbHttpMethod.Text}" +
            Environment.NewLine +
            $"API URL: {txtApiUrl.Text}" +
            Environment.NewLine +
            $"Body Type: {cmbBodyType.Text}" +
            Environment.NewLine +
            $"Content-Type: {GetContentType()}" +
            Environment.NewLine +
            $"Running Number: {runningNumber}" +
            Environment.NewLine +
            $"PARAM1: {param1}" +
            Environment.NewLine +
            $"PARAM2: {param2}" +
            Environment.NewLine +
            Environment.NewLine +
            "GENERATED BODY" +
            Environment.NewLine +
            "========================================" +
            Environment.NewLine +
            generatedBody;

        ShowTextDialog(
            "Preview Request",
            preview);
    }

    // =========================================================
    // TEST REQUEST
    // =========================================================

    private async void BtnTestRequest_Click(
    object? sender,
    EventArgs e)
    {
        // =====================================================
        // VALIDATION
        // =====================================================

        if (!ValidateConfiguration(
                out string validationError))
        {
            MessageBox.Show(
                validationError,
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // =====================================================
        // PREPARE ONE TEST REQUEST
        // =====================================================

        int runningNumber =
            (int)numProcessFrom.Value;

        string param1 =
            GetParam1Value(
                runningNumber);

        string param2 =
            GetParam2Value(
                runningNumber);

        string generatedBody =
            GenerateRequestBody(
                runningNumber);

        var apiRequest =
            new ApiCallRequest
            {
                Sequence = 1,

                RunningNumber =
                    runningNumber,

                Param1 =
                    param1,

                Param2 =
                    param2,

                Product =
                    cmbProduct.Text,

                ApiUrl =
                    txtApiUrl.Text.Trim(),

                HttpMethod =
                    cmbHttpMethod.Text,

                ContentType =
                    GetContentType(),

                Username =
                    txtUsername.Text,

                Password =
                    txtPassword.Text,

                AuthenticationToken =
                    txtAuthenticationToken.Text,

                RequestBody =
                    generatedBody
            };

        // =====================================================
        // RESET SCREEN
        // =====================================================

        dgvResults.Rows.Clear();

        progressBar.Minimum = 0;
        progressBar.Maximum = 1;
        progressBar.Value = 0;

        lblProcessed.Text =
            "Processed: 0 / 1";

        lblSuccess.Text =
            "Success: 0";

        lblFailed.Text =
            "Failed: 0";

        lblStatus.Text =
            "Sending test request...";

        SetRunningState(true);

        cancellationTokenSource =
            new CancellationTokenSource();

        DateTime processStarted =
            DateTime.UtcNow;

        int processedCount = 0;
        int successCount = 0;
        int failedCount = 0;

        ApiCallResult? testResult = null;

        // =====================================================
        // CREATE LOGGER
        // =====================================================

        await using var logger =
            new FileLogger(
                chkWriteLogFile.Checked);

        try
        {
            await logger.StartProcessAsync(
                cmbProduct.Text,
                cmbHttpMethod.Text,
                txtApiUrl.Text.Trim(),
                cmbBodyType.Text,
                runningNumber,
                runningNumber,
                1);

            await logger.LogMessageAsync(
                "Test Request started.");

            // =================================================
            // SEND HTTP REQUEST
            // =================================================

            using var apiCaller =
                new ApiCaller(
                    (int)numTimeoutSeconds.Value);

            testResult =
                await apiCaller.SendAsync(
                    apiRequest,
                    cancellationTokenSource.Token);

            processedCount = 1;

            if (testResult.IsSuccess)
            {
                successCount = 1;
            }
            else
            {
                failedCount = 1;
            }

            // =================================================
            // WRITE RESULT TO LOG
            // =================================================

            await logger.LogResultAsync(
                testResult,
                chkLogFailedRequestBody.Checked);

            // =================================================
            // DISPLAY RESULT
            // =================================================

            AddResultToGrid(
                testResult);

            progressBar.Value = 1;

            lblProcessed.Text =
                "Processed: 1 / 1";

            lblSuccess.Text =
                $"Success: {successCount}";

            lblFailed.Text =
                $"Failed: {failedCount}";

            // =================================================
            // SUCCESS
            // =================================================

            if (testResult.IsSuccess)
            {
                lblStatus.Text =
                    $"Test succeeded. HTTP " +
                    $"{testResult.StatusCode}.";

                MessageBox.Show(
                    BuildResultMessage(
                        testResult),
                    "Test Request Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            // =================================================
            // CANCELLED
            // =================================================

            else if (testResult.WasCancelled)
            {
                lblStatus.Text =
                    "Test request was cancelled.";

                MessageBox.Show(
                    BuildResultMessage(
                        testResult),
                    "Test Request Cancelled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // =================================================
            // FAILED
            // =================================================

            else
            {
                string statusDescription =
                    testResult.StatusCode.HasValue
                        ? $"HTTP {testResult.StatusCode}"
                        : "No HTTP response";

                lblStatus.Text =
                    $"Test failed. {statusDescription}.";

                MessageBox.Show(
                    BuildResultMessage(
                        testResult),
                    "Test Request Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        catch (Exception exception)
        {
            failedCount =
                processedCount == 0
                    ? 1
                    : failedCount;

            lblFailed.Text =
                $"Failed: {failedCount}";

            lblStatus.Text =
                "Unexpected error during test request.";

            await logger.LogMessageAsync(
                "Unexpected error: " +
                exception);

            MessageBox.Show(
                exception.Message,
                "Unexpected Test Request Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            bool wasCancelled =
                cancellationTokenSource?
                    .IsCancellationRequested
                ?? false;

            TimeSpan duration =
                DateTime.UtcNow -
                processStarted;

            await logger.FinishProcessAsync(
                processedCount,
                successCount,
                failedCount,
                duration,
                wasCancelled);

            SetRunningState(false);

            cancellationTokenSource?.Dispose();

            cancellationTokenSource =
                null;

            // Show the log name in the status bar.
            if (!string.IsNullOrWhiteSpace(
                    logger.FilePath))
            {
                lblStatus.Text +=
                    $" Log: " +
                    $"{Path.GetFileName(logger.FilePath)}";
            }
        }
    }

    // =========================================================
    // CALL API
    // =========================================================

    private async void BtnCallApi_Click(
    object? sender,
    EventArgs e)
    {
        // =====================================================
        // VALIDATION
        // =====================================================

        if (!ValidateConfiguration(
                out string validationError))
        {
            MessageBox.Show(
                validationError,
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // =====================================================
        // PROCESS RANGE
        // =====================================================

        int from =
            (int)numProcessFrom.Value;

        int to =
            (int)numProcessTo.Value;

        int total =
            GetTotalProcessCount();

        if (total <= 0)
        {
            MessageBox.Show(
                "No API request was generated from the selected range.",
                "Invalid Process Range",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // Prevent accidental very large executions.
        // This limit can be increased later if required.
        const int maximumRequestsPerRun =
            100000;

        if (total > maximumRequestsPerRun)
        {
            MessageBox.Show(
                $"The selected range contains {total:N0} requests." +
                Environment.NewLine +
                Environment.NewLine +
                $"The maximum allowed in one run is " +
                $"{maximumRequestsPerRun:N0} requests." +
                Environment.NewLine +
                Environment.NewLine +
                "Please reduce the Number Process range.",
                "Range Too Large",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        // =====================================================
        // CONFIRMATION
        // =====================================================

        string loggingDescription =
            chkWriteLogFile.Checked
                ? "Enabled"
                : "Disabled";

        DialogResult confirmation =
            MessageBox.Show(
                $"The application will send {total:N0} " +
                $"API request(s)." +
                Environment.NewLine +
                Environment.NewLine +
                $"Product: {cmbProduct.Text}" +
                Environment.NewLine +
                $"Process range: {from} to {to}" +
                Environment.NewLine +
                $"API URL: {txtApiUrl.Text.Trim()}" +
                Environment.NewLine +
                $"Method: {cmbHttpMethod.Text}" +
                Environment.NewLine +
                $"Body type: {cmbBodyType.Text}" +
                Environment.NewLine +
                $"Delay: {numDelayMilliseconds.Value} ms" +
                Environment.NewLine +
                $"Logging: {loggingDescription}" +
                Environment.NewLine +
                Environment.NewLine +
                "Do you want to continue?",
                "Confirm Bulk API Process",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

        if (confirmation !=
            DialogResult.Yes)
        {
            return;
        }

        // =====================================================
        // RESET SCREEN
        // =====================================================

        dgvResults.Rows.Clear();

        progressBar.Minimum = 0;

        progressBar.Maximum =
            Math.Max(
                1,
                total);

        progressBar.Value = 0;

        int processedCount = 0;
        int successCount = 0;
        int failedCount = 0;

        lblProcessed.Text =
            $"Processed: 0 / {total}";

        lblSuccess.Text =
            "Success: 0";

        lblFailed.Text =
            "Failed: 0";

        lblStatus.Text =
            "Starting bulk API process...";

        SetRunningState(true);

        cancellationTokenSource =
            new CancellationTokenSource();

        DateTime processStarted =
            DateTime.UtcNow;

        // =====================================================
        // CREATE ONE LOGGER FOR THE COMPLETE BATCH
        // =====================================================

        await using var logger =
            new FileLogger(
                chkWriteLogFile.Checked);

        try
        {
            await logger.StartProcessAsync(
                cmbProduct.Text,
                cmbHttpMethod.Text,
                txtApiUrl.Text.Trim(),
                cmbBodyType.Text,
                from,
                to,
                total);

            await logger.LogMessageAsync(
                "Bulk API process started.");

            // One HttpClient instance is reused for the full batch.
            using var apiCaller =
                new ApiCaller(
                    (int)numTimeoutSeconds.Value);

            // =================================================
            // PROCESS EACH RUNNING NUMBER
            // =================================================

            for (int runningNumber = from;
                 runningNumber <= to;
                 runningNumber++)
            {
                if (cancellationTokenSource
                    .IsCancellationRequested)
                {
                    await logger.LogMessageAsync(
                        "Cancellation was requested before " +
                        $"processing number {runningNumber}.");

                    break;
                }

                int sequence =
                    runningNumber -
                    from +
                    1;

                string param1 =
                    GetParam1Value(
                        runningNumber);

                string param2 =
                    GetParam2Value(
                        runningNumber);

                string generatedBody =
                    GenerateRequestBody(
                        runningNumber);

                var apiRequest =
                    new ApiCallRequest
                    {
                        Sequence =
                            sequence,

                        RunningNumber =
                            runningNumber,

                        Param1 =
                            param1,

                        Param2 =
                            param2,

                        Product =
                            cmbProduct.Text,

                        ApiUrl =
                            txtApiUrl.Text.Trim(),

                        HttpMethod =
                            cmbHttpMethod.Text,

                        ContentType =
                            GetContentType(),

                        Username =
                            txtUsername.Text,

                        Password =
                            txtPassword.Text,

                        AuthenticationToken =
                            txtAuthenticationToken.Text,

                        RequestBody =
                            generatedBody
                    };

                lblStatus.Text =
                    $"Sending request {sequence:N0} " +
                    $"of {total:N0}. Number: {runningNumber}.";

                // =============================================
                // SEND REQUEST
                // =============================================

                ApiCallResult result =
                    await apiCaller.SendAsync(
                        apiRequest,
                        cancellationTokenSource.Token);

                processedCount++;

                if (result.IsSuccess)
                {
                    successCount++;
                }
                else
                {
                    failedCount++;
                }

                // =============================================
                // WRITE RESULT TO LOG
                // =============================================

                await logger.LogResultAsync(
                    result,
                    chkLogFailedRequestBody.Checked);

                // =============================================
                // UPDATE GRID
                // =============================================

                AddResultToGrid(
                    result);

                // =============================================
                // UPDATE SCREEN COUNTERS
                // =============================================

                progressBar.Value =
                    Math.Min(
                        processedCount,
                        progressBar.Maximum);

                lblProcessed.Text =
                    $"Processed: {processedCount:N0} / {total:N0}";

                lblSuccess.Text =
                    $"Success: {successCount:N0}";

                lblFailed.Text =
                    $"Failed: {failedCount:N0}";

                // A cancellation result means the current HTTP
                // request was cancelled. Stop the batch.
                if (result.WasCancelled)
                {
                    await logger.LogMessageAsync(
                        $"Request #{sequence} was cancelled.");

                    break;
                }

                // =============================================
                // DELAY BEFORE NEXT REQUEST
                // =============================================

                int delayMilliseconds =
                    (int)numDelayMilliseconds.Value;

                bool hasAnotherRequest =
                    runningNumber < to;

                if (delayMilliseconds > 0 &&
                    hasAnotherRequest)
                {
                    lblStatus.Text =
                        $"Waiting {delayMilliseconds:N0} ms " +
                        $"before request {sequence + 1:N0}...";

                    try
                    {
                        await Task.Delay(
                            delayMilliseconds,
                            cancellationTokenSource.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        await logger.LogMessageAsync(
                            "Process cancelled during request delay.");

                        break;
                    }
                }
            }

            // =================================================
            // FINAL STATUS
            // =================================================

            bool wasCancelled =
                cancellationTokenSource
                    .IsCancellationRequested;

            if (wasCancelled)
            {
                lblStatus.Text =
                    $"Cancelled. Processed " +
                    $"{processedCount:N0} of {total:N0}.";

                MessageBox.Show(
                    $"The bulk API process was cancelled." +
                    Environment.NewLine +
                    Environment.NewLine +
                    $"Processed: {processedCount:N0} of {total:N0}" +
                    Environment.NewLine +
                    $"Success: {successCount:N0}" +
                    Environment.NewLine +
                    $"Failed: {failedCount:N0}",
                    "API Process Cancelled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                lblStatus.Text =
                    $"Completed. Success: {successCount:N0}, " +
                    $"Failed: {failedCount:N0}.";

                MessageBox.Show(
                    $"Bulk API process completed." +
                    Environment.NewLine +
                    Environment.NewLine +
                    $"Total processed: {processedCount:N0}" +
                    Environment.NewLine +
                    $"Success: {successCount:N0}" +
                    Environment.NewLine +
                    $"Failed: {failedCount:N0}",
                    "API Process Completed",
                    MessageBoxButtons.OK,
                    failedCount == 0
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Warning);
            }
        }
        catch (Exception exception)
        {
            lblStatus.Text =
                "Unexpected error during bulk API processing.";

            await logger.LogMessageAsync(
                "Unexpected bulk processing error: " +
                exception);

            MessageBox.Show(
                exception.Message,
                "Unexpected Bulk API Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            bool wasCancelled =
                cancellationTokenSource?
                    .IsCancellationRequested
                ?? false;

            TimeSpan duration =
                DateTime.UtcNow -
                processStarted;

            // Always write a summary, including when the process
            // was cancelled or an unexpected exception occurred.
            await logger.FinishProcessAsync(
                processedCount,
                successCount,
                failedCount,
                duration,
                wasCancelled);

            SetRunningState(false);

            cancellationTokenSource?.Dispose();

            cancellationTokenSource =
                null;

            // Add the log name to the final status.
            if (!string.IsNullOrWhiteSpace(
                    logger.FilePath))
            {
                lblStatus.Text +=
                    $" Log: " +
                    $"{Path.GetFileName(logger.FilePath)}";
            }
        }
    }

    // =========================================================
    // CANCEL
    // =========================================================

    private void BtnCancel_Click(
        object? sender,
        EventArgs e)
    {
        cancellationTokenSource?.Cancel();

        lblStatus.Text =
            "Cancellation requested.";

        btnCancel.Enabled =
            false;
    }

    // =========================================================
    // REFRESH UI
    // =========================================================

    private async void BtnRefreshTemplates_Click(
    object? sender,
    EventArgs e)
    {
        try
        {
            string? currentTemplate =
                cmbTemplate.SelectedItem?
                    .ToString();

            string? currentPath =
                null;

            if (!string.IsNullOrWhiteSpace(
                    currentTemplate) &&
                templateFiles.TryGetValue(
                    currentTemplate,
                    out string? path))
            {
                currentPath =
                    path;
            }

            await RefreshTemplatesAsync(
                currentPath);

            lblStatus.Text =
                $"Templates refreshed. " +
                $"{cmbTemplate.Items.Count} template(s) found.";
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "Refresh Templates Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // =========================================================
    // CLEAR RESULTS
    // =========================================================

    private void BtnClearResults_Click(
        object? sender,
        EventArgs e)
    {
        dgvResults.Rows.Clear();

        ResetProgress();
    }

    // =========================================================
    // RUNNING STATE
    // =========================================================

    private void SetRunningState(
    bool isRunning)
    {
        cmbTemplate.Enabled =
            !isRunning;

        btnRefreshTemplates.Enabled =
            !isRunning;

        btnLoadTemplate.Enabled =
            !isRunning;

        btnSaveTemplate.Enabled =
            !isRunning;

        btnPreviewRequest.Enabled =
            !isRunning;

        btnTestRequest.Enabled =
            !isRunning;

        btnCallApi.Enabled =
            !isRunning;

        btnClearResults.Enabled =
            !isRunning;

        cmbProduct.Enabled =
            !isRunning;

        cmbHttpMethod.Enabled =
            !isRunning;

        cmbBodyType.Enabled =
            !isRunning;

        txtApiUrl.Enabled =
            !isRunning;

        txtRequestBody.Enabled =
            !isRunning;

        chkUseParam1.Enabled =
            !isRunning;

        chkUseParam2.Enabled =
            !isRunning;

        numProcessFrom.Enabled =
            !isRunning &&
            (
                chkUseParam1.Checked ||
                chkUseParam2.Checked
            );

        numProcessTo.Enabled =
            !isRunning &&
            (
                chkUseParam1.Checked ||
                chkUseParam2.Checked
            );

        numDelayMilliseconds.Enabled =
            !isRunning;

        numTimeoutSeconds.Enabled =
            !isRunning;

        chkWriteLogFile.Enabled =
            !isRunning;

        chkLogFailedRequestBody.Enabled =
            !isRunning &&
            chkWriteLogFile.Checked;

        btnCancel.Enabled =
            isRunning;

        if (isRunning)
        {
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            txtAuthenticationToken.Enabled = false;
        }
        else
        {
            UpdateProductControls();
            UpdateParameterControls();
            UpdateLoggingControls();
        }
    }

    // =========================================================
    // RESET PROGRESS
    // =========================================================

    private void ResetProgress()
    {
        progressBar.Minimum = 0;
        progressBar.Maximum = 100;
        progressBar.Value = 0;

        lblProcessed.Text =
            "Processed: 0";

        lblSuccess.Text =
            "Success: 0";

        lblFailed.Text =
            "Failed: 0";

        lblStatus.Text =
            "Ready";
    }

    // =========================================================
    // PREVIEW DIALOG
    // =========================================================

    private void ShowTextDialog(
        string title,
        string content)
    {
        using var dialog =
            new Form
            {
                Text = title,

                Width = 850,

                Height = 650,

                StartPosition =
                    FormStartPosition.CenterParent,

                MinimumSize =
                    new Size(
                        600,
                        400)
            };

        var previewTextBox =
            new TextBox
            {
                Multiline = true,

                ReadOnly = true,

                ScrollBars =
                    ScrollBars.Both,

                WordWrap = false,

                Dock =
                    DockStyle.Fill,

                Font =
                    new Font(
                        "Consolas",
                        10),

                Text =
                    content
            };

        var closeButton =
            new Button
            {
                Text = "Close",

                AutoSize = true
            };

        closeButton.Click +=
            (_, _) =>
                dialog.Close();

        var buttonPanel =
            new FlowLayoutPanel
            {
                Dock =
                    DockStyle.Bottom,

                Height = 45,

                FlowDirection =
                    FlowDirection.RightToLeft,

                Padding =
                    new Padding(5)
            };

        buttonPanel.Controls.Add(
            closeButton);

        dialog.Controls.Add(
            previewTextBox);

        dialog.Controls.Add(
            buttonPanel);

        dialog.ShowDialog(
            this);
    }

    //========================================================
    // BuildResultMessage
    //========================================================

    private static string BuildResultMessage(
    ApiCallResult result)
    {
        string status =
            result.StatusCode.HasValue
                ? $"{result.StatusCode.Value} " +
                  result.ReasonPhrase
                : "N/A";

        return
            $"Running Number: {result.RunningNumber}" +
            Environment.NewLine +
            $"PARAM1: {result.Param1}" +
            Environment.NewLine +
            $"PARAM2: {result.Param2}" +
            Environment.NewLine +
            $"HTTP Status: {status}" +
            Environment.NewLine +
            $"Duration: {result.DurationMilliseconds} ms" +
            Environment.NewLine +
            Environment.NewLine +
            "Response / Error:" +
            Environment.NewLine +
            result.GetDisplayResponse();
    }

    //=========================================================
    // Add Result to Grid
    //=========================================================

    private void AddResultToGrid(
    ApiCallResult result)
    {
        string httpStatus =
            result.StatusCode.HasValue
                ? result.StatusCode.Value.ToString()
                : "N/A";

        string outcome;

        if (result.WasCancelled)
        {
            outcome = "Cancelled";
        }
        else if (result.IsSuccess)
        {
            outcome = "Success";
        }
        else
        {
            outcome = "Failed";
        }

        string responseText =
            LimitText(
                result.GetDisplayResponse(),
                1000);

        int rowIndex =
            dgvResults.Rows.Add(
                result.Sequence,
                result.RunningNumber,
                result.Param1,
                result.Param2,
                httpStatus,
                outcome,
                result.DurationMilliseconds,
                responseText);

        DataGridViewRow row =
            dgvResults.Rows[rowIndex];

        if (result.IsSuccess)
        {
            row.DefaultCellStyle.BackColor =
                Color.Honeydew;
        }
        else if (result.WasCancelled)
        {
            row.DefaultCellStyle.BackColor =
                Color.LemonChiffon;
        }
        else
        {
            row.DefaultCellStyle.BackColor =
                Color.MistyRose;
        }

        // Do not force FirstDisplayedScrollingRowIndex here.
        // WinForms can throw:
        // "No room is available to display rows"
        // while the DataGridView is resizing/layouting.

        if (rowIndex >= 0)
        {
            dgvResults.ClearSelection();

            row.Selected =
                true;
        }
    }

    // =========================================================
    // LIMIT TEXT
    // =========================================================

    private static string LimitText(
        string value,
        int maximumLength)
    {
        if (string.IsNullOrEmpty(
                value))
        {
            return "";
        }

        if (value.Length <=
            maximumLength)
        {
            return value;
        }

        return value[
                   ..maximumLength] +
               "...";
    }
}