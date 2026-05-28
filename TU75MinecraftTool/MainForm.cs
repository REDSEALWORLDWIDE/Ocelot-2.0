using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TU75MinecraftTool.Models;
using TU75MinecraftTool.Services;
using TU75MinecraftTool.Transports;

namespace TU75MinecraftTool
{
    public sealed class MainForm : Form
    {
        private ComboBox cmbTransport;
        private ComboBox cmbProfiles;
        private ComboBox cmbTheme;
        private TextBox txtHost;
        private NumericUpDown numPort;
        private Button btnConnect;
        private Button btnQuickMock;
        private Button btnDisconnect;
        private Label lblStatusBadge;
        private TextBox txtStatus;
        private ListBox lstOffsets;
        private TextBox txtAddress;
        private NumericUpDown numLength;
        private TextBox txtWriteHex;
        private Button btnRead;
        private Button btnWrite;
        private TextBox txtOutput;
        private TextBox txtCommand;
        private Button btnCommand;
        private ComboBox cmbPresets;
        private Button btnApplyPreset;
        private Button btnReloadPresets;
        private TextBox txtPresetInfo;
        private CheckBox chkHostOffline;
        private CheckBox chkXboxNotifications;
        private Button btnPresetBuilder;
        private Button btnClearLog;
        private Button btnCopyLog;
        private TabControl tabs;
        private Panel heroPanel;
        private Panel sidebarPanel;

        private List<TuProfile> _profiles;
        private List<PatchPreset> _presets;
        private IXboxTransport _transport;
        private bool _darkMode;

        private Color _back;
        private Color _panel;
        private Color _panel2;
        private Color _text;
        private Color _muted;
        private Color _accent;
        private Color _danger;
        private Color _input;
        private Color _border;

        public MainForm()
        {
            Text = "Ocelot - Minecraft Xbox 360 TU75 Tool";
            Width = 1180;
            Height = 760;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1040, 680);
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            BuildUi();
            ApplyTheme(false);
            LoadProfiles();
            LoadPresets();
            UpdateStatusUi();
        }

        private void BuildUi()
        {
            var outer = new TableLayoutPanel();
            outer.Dock = DockStyle.Fill;
            outer.ColumnCount = 1;
            outer.RowCount = 2;
            outer.Padding = new Padding(10);
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(outer);

            heroPanel = new Panel();
            heroPanel.Dock = DockStyle.Fill;
            heroPanel.BorderStyle = BorderStyle.FixedSingle;
            heroPanel.Padding = new Padding(10);
            outer.Controls.Add(heroPanel, 0, 0);

            var logoFrame = new Panel();
            logoFrame.Location = new Point(10, 10);
            logoFrame.Size = new Size(132, 88);
            logoFrame.BorderStyle = BorderStyle.FixedSingle;
            logoFrame.Padding = new Padding(4);
            heroPanel.Controls.Add(logoFrame);

            var logoBox = new PictureBox();
            logoBox.Dock = DockStyle.Fill;
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoBox.Image = SafeLoadImage(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "OcelotLogo.png"));
            logoFrame.Controls.Add(logoBox);

            var titleLabel = new Label();
            titleLabel.Text = "Ocelot";
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(158, 20);
            titleLabel.Font = new Font("Segoe UI", 34f, FontStyle.Bold);
            heroPanel.Controls.Add(titleLabel);

            var subtitleLabel = new Label();
            subtitleLabel.Text = "TU75 offline host preset builder • cleaner UI • safer workflow";
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(163, 75);
            subtitleLabel.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            heroPanel.Controls.Add(subtitleLabel);

            lblStatusBadge = new Label();
            lblStatusBadge.Text = "OFFLINE";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusBadge.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblStatusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusBadge.Location = new Point(1010, 18);
            lblStatusBadge.Size = new Size(120, 32);
            heroPanel.Controls.Add(lblStatusBadge);

            var themeLabel = new Label();
            themeLabel.Text = "Theme";
            themeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            themeLabel.AutoSize = true;
            themeLabel.Location = new Point(913, 62);
            heroPanel.Controls.Add(themeLabel);

            cmbTheme = new ComboBox();
            cmbTheme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.Items.Add("Light Mode");
            cmbTheme.Items.Add("Dark Mode");
            cmbTheme.SelectedIndex = 0;
            cmbTheme.Location = new Point(965, 58);
            cmbTheme.Width = 165;
            cmbTheme.SelectedIndexChanged += delegate { ApplyTheme(cmbTheme.SelectedIndex == 1); };
            heroPanel.Controls.Add(cmbTheme);

            var body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 305));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.Padding = new Padding(0, 10, 0, 0);
            outer.Controls.Add(body, 0, 1);

            sidebarPanel = new Panel();
            sidebarPanel.Dock = DockStyle.Fill;
            sidebarPanel.BorderStyle = BorderStyle.FixedSingle;
            sidebarPanel.Padding = new Padding(10);
            body.Controls.Add(sidebarPanel, 0, 0);
            BuildSidebar(sidebarPanel);

            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            body.Controls.Add(tabs, 1, 0);
            BuildConnectionTab();
            BuildPresetsTab();
            BuildMemoryTab();
            BuildConsoleTab();

            Log("Ocelot overhaul loaded. Start in Mock / No Console, then use XBDM TCP only on your own offline host setup.");
        }

        private void BuildSidebar(Panel parent)
        {
            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 11;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            parent.Controls.Add(layout);

            layout.Controls.Add(MakeHeader("Quick Control"), 0, 0);

            btnQuickMock = new Button();
            btnQuickMock.Text = "Quick Mock Connect";
            btnQuickMock.Dock = DockStyle.Fill;
            btnQuickMock.Click += delegate { QuickMockConnect(); };
            layout.Controls.Add(btnQuickMock, 0, 1);

            layout.Controls.Add(MakeHeader("Safety Gates"), 0, 2);

            chkHostOffline = new CheckBox();
            chkHostOffline.Text = "I am the host / offline test only";
            chkHostOffline.Dock = DockStyle.Fill;
            chkHostOffline.CheckedChanged += delegate { UpdateStatusUi(); };
            layout.Controls.Add(chkHostOffline, 0, 3);

            chkXboxNotifications = new CheckBox();
            chkXboxNotifications.Text = "Xbox notifications ON";
            chkXboxNotifications.Dock = DockStyle.Fill;
            chkXboxNotifications.Checked = true;
            chkXboxNotifications.CheckedChanged += delegate { Log("Xbox notifications " + (chkXboxNotifications.Checked ? "enabled." : "disabled.")); };
            layout.Controls.Add(chkXboxNotifications, 0, 4);

            btnPresetBuilder = new Button();
            btnPresetBuilder.Text = "Preset Builder / Hex Creator";
            btnPresetBuilder.Dock = DockStyle.Fill;
            btnPresetBuilder.Click += delegate { OpenPresetBuilder(); };
            layout.Controls.Add(btnPresetBuilder, 0, 5);

            btnReloadPresets = new Button();
            btnReloadPresets.Text = "Reload Presets";
            btnReloadPresets.Dock = DockStyle.Fill;
            btnReloadPresets.Click += delegate { LoadPresets(); };
            layout.Controls.Add(btnReloadPresets, 0, 6);

            btnClearLog = new Button();
            btnClearLog.Text = "Clear Log";
            btnClearLog.Dock = DockStyle.Fill;
            btnClearLog.Click += delegate { txtOutput.Clear(); };
            layout.Controls.Add(btnClearLog, 0, 7);

            var tip = new Label();
            tip.Text = "This build is an easier preset/hex builder. It does not ship live cheat offsets; add only your own verified offline values.";
            tip.Dock = DockStyle.Fill;
            tip.TextAlign = ContentAlignment.TopLeft;
            layout.Controls.Add(tip, 0, 8);
        }

        private void BuildConnectionTab()
        {
            var page = new TabPage("Connect");
            tabs.TabPages.Add(page);

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 9;
            layout.Padding = new Padding(14);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.Controls.Add(layout);

            AddRow(layout, "Transport", 0);
            cmbTransport = new ComboBox();
            cmbTransport.Dock = DockStyle.Left;
            cmbTransport.Width = 240;
            cmbTransport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTransport.Items.Add("Mock / No Console");
            cmbTransport.Items.Add("XBDM TCP");
            cmbTransport.SelectedIndex = 0;
            layout.Controls.Add(cmbTransport, 1, 0);

            AddRow(layout, "Console IP", 1);
            txtHost = new TextBox();
            txtHost.Dock = DockStyle.Left;
            txtHost.Width = 240;
            txtHost.Text = "192.168.1.100";
            layout.Controls.Add(txtHost, 1, 1);

            AddRow(layout, "Port", 2);
            numPort = new NumericUpDown();
            numPort.Dock = DockStyle.Left;
            numPort.Minimum = 1;
            numPort.Maximum = 65535;
            numPort.Value = 730;
            layout.Controls.Add(numPort, 1, 2);

            AddRow(layout, "TU Profile", 3);
            cmbProfiles = new ComboBox();
            cmbProfiles.Dock = DockStyle.Left;
            cmbProfiles.Width = 260;
            cmbProfiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProfiles.SelectedIndexChanged += delegate { RefreshProfileView(); };
            layout.Controls.Add(cmbProfiles, 1, 3);

            var buttonPanel = new FlowLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.LeftToRight;
            btnConnect = new Button();
            btnConnect.Text = "Connect";
            btnConnect.Width = 120;
            btnConnect.Height = 34;
            btnConnect.Click += delegate { Connect(); };
            btnDisconnect = new Button();
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.Width = 120;
            btnDisconnect.Height = 34;
            btnDisconnect.Enabled = false;
            btnDisconnect.Click += delegate { Disconnect(); };
            buttonPanel.Controls.Add(btnConnect);
            buttonPanel.Controls.Add(btnDisconnect);
            layout.Controls.Add(buttonPanel, 1, 4);
            AddRow(layout, "Actions", 4);

            AddRow(layout, "Status", 5);
            txtStatus = new TextBox();
            txtStatus.Dock = DockStyle.Fill;
            txtStatus.ReadOnly = true;
            txtStatus.Text = "Not connected";
            layout.Controls.Add(txtStatus, 1, 5);

            var guide = new TextBox();
            guide.Dock = DockStyle.Fill;
            guide.Multiline = true;
            guide.ReadOnly = true;
            guide.ScrollBars = ScrollBars.Vertical;
            guide.Text = "Easy setup:\r\n\r\n1. Use Mock / No Console to test buttons, presets, and notifications safely.\r\n2. XBDM TCP normally uses port 730.\r\n3. Check the host/offline box before applying protected presets.\r\n4. Use Preset Builder to create preset files without hand-writing hex.\r\n5. Theme can be changed from the top-right Light/Dark selector.";
            layout.Controls.Add(guide, 0, 7);
            layout.SetColumnSpan(guide, 2);
        }

        private void BuildPresetsTab()
        {
            var page = new TabPage("Presets");
            tabs.TabPages.Add(page);

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 5;
            layout.Padding = new Padding(14);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            page.Controls.Add(layout);

            cmbPresets = new ComboBox();
            cmbPresets.Dock = DockStyle.Fill;
            cmbPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPresets.SelectedIndexChanged += delegate { ShowSelectedPresetInfo(); };
            layout.Controls.Add(cmbPresets, 0, 0);

            var presetTop = new FlowLayoutPanel();
            presetTop.Dock = DockStyle.Fill;
            presetTop.FlowDirection = FlowDirection.LeftToRight;
            var btnBuilder2 = new Button();
            btnBuilder2.Text = "Build New Preset";
            btnBuilder2.Width = 145;
            btnBuilder2.Click += delegate { OpenPresetBuilder(); };
            var btnRefresh2 = new Button();
            btnRefresh2.Text = "Refresh";
            btnRefresh2.Width = 90;
            btnRefresh2.Click += delegate { LoadPresets(); };
            presetTop.Controls.Add(btnBuilder2);
            presetTop.Controls.Add(btnRefresh2);
            layout.Controls.Add(presetTop, 1, 0);

            txtPresetInfo = new TextBox();
            txtPresetInfo.Dock = DockStyle.Fill;
            txtPresetInfo.Multiline = true;
            txtPresetInfo.ReadOnly = true;
            txtPresetInfo.ScrollBars = ScrollBars.Both;
            layout.Controls.Add(txtPresetInfo, 0, 1);
            layout.SetColumnSpan(txtPresetInfo, 2);

            btnApplyPreset = new Button();
            btnApplyPreset.Text = "Apply Selected Preset";
            btnApplyPreset.Dock = DockStyle.Fill;
            btnApplyPreset.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnApplyPreset.Click += delegate { ApplySelectedPreset(); };
            layout.Controls.Add(btnApplyPreset, 0, 2);
            layout.SetColumnSpan(btnApplyPreset, 2);

            var info = new Label();
            info.Text = "Protected presets require the host/offline checkbox. Mock-restricted presets cannot run on a live console.";
            info.Dock = DockStyle.Fill;
            info.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(info, 0, 3);
            layout.SetColumnSpan(info, 2);
        }

        private void BuildMemoryTab()
        {
            var page = new TabPage("Memory / Hex");
            tabs.TabPages.Add(page);

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 10;
            layout.Padding = new Padding(14);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.Controls.Add(layout);

            var offsetLabel = new Label();
            offsetLabel.Text = "Profile Offsets";
            offsetLabel.Dock = DockStyle.Fill;
            offsetLabel.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            layout.Controls.Add(offsetLabel, 0, 0);
            layout.SetColumnSpan(offsetLabel, 2);

            lstOffsets = new ListBox();
            lstOffsets.Dock = DockStyle.Fill;
            lstOffsets.Height = 150;
            lstOffsets.SelectedIndexChanged += delegate { OffsetSelected(); };
            layout.Controls.Add(lstOffsets, 0, 1);
            layout.SetColumnSpan(lstOffsets, 2);

            AddRow(layout, "Address", 2);
            txtAddress = new TextBox();
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Text = "0x00000000";
            layout.Controls.Add(txtAddress, 1, 2);

            AddRow(layout, "Read bytes", 3);
            numLength = new NumericUpDown();
            numLength.Dock = DockStyle.Left;
            numLength.Minimum = 1;
            numLength.Maximum = 4096;
            numLength.Value = 16;
            layout.Controls.Add(numLength, 1, 3);

            AddRow(layout, "Write hex", 4);
            txtWriteHex = new TextBox();
            txtWriteHex.Dock = DockStyle.Fill;
            txtWriteHex.Text = "00 00 00 00";
            layout.Controls.Add(txtWriteHex, 1, 4);

            var buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.LeftToRight;
            btnRead = new Button();
            btnRead.Text = "Read Memory";
            btnRead.Width = 120;
            btnRead.Click += delegate { ReadMemory(); };
            btnWrite = new Button();
            btnWrite.Text = "Write Hex";
            btnWrite.Width = 120;
            btnWrite.Click += delegate { WriteMemory(); };
            buttons.Controls.Add(btnRead);
            buttons.Controls.Add(btnWrite);
            layout.Controls.Add(buttons, 1, 5);
            AddRow(layout, "Actions", 5);
        }

        private void BuildConsoleTab()
        {
            var page = new TabPage("Console / Log");
            tabs.TabPages.Add(page);

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.Padding = new Padding(14);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            page.Controls.Add(layout);

            txtCommand = new TextBox();
            txtCommand.Dock = DockStyle.Fill;
            txtCommand.Text = "magic";
            layout.Controls.Add(txtCommand, 0, 0);

            btnCommand = new Button();
            btnCommand.Text = "Send Raw Command";
            btnCommand.Dock = DockStyle.Fill;
            btnCommand.Click += delegate { SendRawCommand(); };
            layout.Controls.Add(btnCommand, 0, 1);

            txtOutput = new TextBox();
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Multiline = true;
            txtOutput.ScrollBars = ScrollBars.Both;
            txtOutput.Font = new Font("Consolas", 9f, FontStyle.Regular);
            txtOutput.ReadOnly = true;
            layout.Controls.Add(txtOutput, 0, 2);

            var logButtons = new FlowLayoutPanel();
            logButtons.Dock = DockStyle.Fill;
            logButtons.FlowDirection = FlowDirection.LeftToRight;
            btnCopyLog = new Button();
            btnCopyLog.Text = "Copy Log";
            btnCopyLog.Width = 100;
            btnCopyLog.Click += delegate { if (txtOutput.TextLength > 0) Clipboard.SetText(txtOutput.Text); };
            var btnClear2 = new Button();
            btnClear2.Text = "Clear Log";
            btnClear2.Width = 100;
            btnClear2.Click += delegate { txtOutput.Clear(); };
            logButtons.Controls.Add(btnCopyLog);
            logButtons.Controls.Add(btnClear2);
            layout.Controls.Add(logButtons, 0, 3);
        }

        private Label MakeHeader(string text)
        {
            var label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }

        private void AddRow(TableLayoutPanel panel, string text, int row)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            var label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            panel.Controls.Add(label, 0, row);
        }

        private static Image SafeLoadImage(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var temp = Image.FromStream(fs))
                {
                    return new Bitmap(temp);
                }
            }
            catch
            {
                return null;
            }
        }

        private void ApplyTheme(bool dark)
        {
            _darkMode = dark;
            if (dark)
            {
                _back = Color.FromArgb(18, 20, 24);
                _panel = Color.FromArgb(28, 31, 38);
                _panel2 = Color.FromArgb(34, 38, 46);
                _text = Color.FromArgb(238, 238, 238);
                _muted = Color.FromArgb(180, 185, 195);
                _accent = Color.FromArgb(245, 185, 55);
                _danger = Color.FromArgb(210, 70, 70);
                _input = Color.FromArgb(42, 46, 55);
                _border = Color.FromArgb(70, 75, 85);
            }
            else
            {
                _back = Color.FromArgb(244, 246, 248);
                _panel = Color.White;
                _panel2 = Color.FromArgb(252, 247, 235);
                _text = Color.FromArgb(30, 34, 40);
                _muted = Color.FromArgb(85, 90, 100);
                _accent = Color.FromArgb(215, 142, 28);
                _danger = Color.FromArgb(185, 55, 55);
                _input = Color.White;
                _border = Color.FromArgb(210, 210, 210);
            }

            BackColor = _back;
            ForeColor = _text;
            ApplyThemeToControl(this);
            UpdateStatusUi();
        }

        private void ApplyThemeToControl(Control control)
        {
            if (control == null) return;
            if (control is TextBox)
            {
                control.BackColor = _input;
                control.ForeColor = _text;
            }
            else if (control is ComboBox || control is NumericUpDown || control is ListBox)
            {
                control.BackColor = _input;
                control.ForeColor = _text;
            }
            else if (control is Button)
            {
                control.BackColor = _accent;
                control.ForeColor = Color.Black;
            }
            else if (control is TabPage)
            {
                control.BackColor = _panel;
                control.ForeColor = _text;
            }
            else if (control is TabControl)
            {
                control.BackColor = _panel;
                control.ForeColor = _text;
            }
            else if (control is Panel || control is TableLayoutPanel || control is FlowLayoutPanel)
            {
                control.BackColor = control == heroPanel ? _panel2 : _panel;
                control.ForeColor = _text;
            }
            else if (control is Label || control is CheckBox)
            {
                control.BackColor = Color.Transparent;
                control.ForeColor = control == lblStatusBadge ? Color.White : _text;
            }

            foreach (Control child in control.Controls) ApplyThemeToControl(child);
        }

        private void UpdateStatusUi()
        {
            if (lblStatusBadge == null) return;
            bool connected = _transport != null && _transport.IsConnected;
            lblStatusBadge.Text = connected ? "CONNECTED" : (chkHostOffline != null && chkHostOffline.Checked ? "HOST ONLY" : "OFFLINE");
            lblStatusBadge.BackColor = connected ? Color.FromArgb(45, 150, 80) : (chkHostOffline != null && chkHostOffline.Checked ? _accent : _danger);
            lblStatusBadge.ForeColor = connected || !(chkHostOffline != null && chkHostOffline.Checked) ? Color.White : Color.Black;
        }

        private void LoadProfiles()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Profiles");
            _profiles = ProfileLoader.LoadProfiles(dir);
            cmbProfiles.Items.Clear();
            foreach (TuProfile profile in _profiles) cmbProfiles.Items.Add(profile);
            if (cmbProfiles.Items.Count > 0) cmbProfiles.SelectedIndex = 0;
            else Log("No profiles found. Make sure bin\\Profiles exists.");
        }

        private void LoadPresets()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Presets");
            _presets = PresetLoader.LoadPresets(dir);
            cmbPresets.Items.Clear();
            foreach (PatchPreset preset in _presets) cmbPresets.Items.Add(preset);
            if (cmbPresets.Items.Count > 0) cmbPresets.SelectedIndex = 0;
            ShowSelectedPresetInfo();
            Log("Loaded " + cmbPresets.Items.Count + " active preset file(s).");
        }

        private void RefreshProfileView()
        {
            lstOffsets.Items.Clear();
            TuProfile profile = cmbProfiles.SelectedItem as TuProfile;
            if (profile == null) return;
            foreach (OffsetEntry entry in profile.Offsets) lstOffsets.Items.Add(entry);
            Log("Loaded profile: " + profile.Name + " / " + profile.TitleUpdate);
            if (!string.IsNullOrWhiteSpace(profile.Notes)) Log("Profile notes: " + profile.Notes);
        }

        private void ShowSelectedPresetInfo()
        {
            if (txtPresetInfo == null) return;
            PatchPreset preset = cmbPresets.SelectedItem as PatchPreset;
            if (preset == null)
            {
                txtPresetInfo.Text = "No preset selected.";
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine(preset.Name);
            sb.AppendLine(new string('-', Math.Max(10, preset.Name.Length)));
            sb.AppendLine(string.IsNullOrWhiteSpace(preset.Description) ? "No description." : preset.Description);
            sb.AppendLine();
            sb.AppendLine("Rules:");
            sb.AppendLine("  Offline only: " + preset.OfflineOnly);
            sb.AppendLine("  Host only: " + preset.HostOnly);
            sb.AppendLine("  Require Mock: " + preset.RequireMockTransport);
            sb.AppendLine();
            sb.AppendLine("Operations:");
            if (preset.Operations.Count == 0) sb.AppendLine("  <none>");
            for (int i = 0; i < preset.Operations.Count; i++)
            {
                PatchOperation op = preset.Operations[i];
                sb.AppendLine("  " + (i + 1) + ". " + op.Kind + " | " + op.Target + " | " + op.Value + " | " + op.Notes);
            }
            txtPresetInfo.Text = sb.ToString();
        }

        private void OffsetSelected()
        {
            OffsetEntry entry = lstOffsets.SelectedItem as OffsetEntry;
            if (entry != null) txtAddress.Text = entry.AddressHex;
        }

        private void QuickMockConnect()
        {
            cmbTransport.SelectedIndex = 0;
            txtHost.Text = "127.0.0.1";
            numPort.Value = 730;
            Connect();
        }

        private void Connect()
        {
            try
            {
                Disconnect();
                _transport = cmbTransport.SelectedIndex == 1 ? (IXboxTransport)new XbdmTransport() : new MockTransport();
                _transport.Connect(txtHost.Text.Trim(), (int)numPort.Value, 5000);
                txtStatus.Text = "Connected: " + _transport.Name;
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                UpdateStatusUi();
                Log("Connected using " + _transport.Name + ".");
                SendXboxNotification("Ocelot connected to console");
            }
            catch (Exception ex)
            {
                txtStatus.Text = "Connection failed";
                Log("CONNECT ERROR: " + ex.Message);
                Disconnect();
            }
        }

        private void Disconnect()
        {
            if (_transport != null) _transport.Dispose();
            _transport = null;
            if (txtStatus != null) txtStatus.Text = "Not connected";
            if (btnConnect != null) btnConnect.Enabled = true;
            if (btnDisconnect != null) btnDisconnect.Enabled = false;
            UpdateStatusUi();
        }

        private void RequireTransport()
        {
            if (_transport == null || !_transport.IsConnected) throw new InvalidOperationException("Connect first.");
        }

        private void ReadMemory()
        {
            try
            {
                RequireTransport();
                uint address = ProfileLoader.ParseHexAddress(txtAddress.Text);
                byte[] data = _transport.GetMemory(address, (int)numLength.Value);
                Log(string.Format("READ 0x{0:X8}: {1}", address, ToHex(data)));
            }
            catch (Exception ex)
            {
                Log("READ ERROR: " + ex.Message);
            }
        }

        private void WriteMemory()
        {
            try
            {
                RequireTransport();
                if (!chkHostOffline.Checked) throw new InvalidOperationException("Manual writes require host/offline confirmation.");
                uint address = ProfileLoader.ParseHexAddress(txtAddress.Text);
                byte[] data = ParseHexBytes(txtWriteHex.Text);
                _transport.SetMemory(address, data);
                Log(string.Format("WRITE 0x{0:X8}: {1}", address, ToHex(data)));
            }
            catch (Exception ex)
            {
                Log("WRITE ERROR: " + ex.Message);
            }
        }

        private void OpenPresetBuilder()
        {
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Presets");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                using (var builder = new PresetBuilderForm(dir))
                {
                    builder.ShowDialog(this);
                    if (builder.PresetSaved)
                    {
                        LoadPresets();
                        Log("Preset Builder saved a preset and refreshed the preset list.");
                    }
                }
            }
            catch (Exception ex)
            {
                Log("PRESET BUILDER ERROR: " + ex.Message);
            }
        }

        private void ApplySelectedPreset()
        {
            try
            {
                RequireTransport();
                PatchPreset preset = cmbPresets.SelectedItem as PatchPreset;
                if (preset == null) throw new InvalidOperationException("Select a preset first.");

                if (preset.HostOnly && !chkHostOffline.Checked)
                    throw new InvalidOperationException("This preset is marked Host Only. Check the host/offline confirmation box before testing it.");

                if (preset.RequireMockTransport && (_transport == null || _transport.Name.IndexOf("Mock", StringComparison.OrdinalIgnoreCase) < 0))
                    throw new InvalidOperationException("This preset is restricted to Mock / No Console mode in this safety build. It will not run against a live console.");

                if (preset.OfflineOnly && !chkHostOffline.Checked)
                    throw new InvalidOperationException("This preset is marked Offline Only. Check the host/offline confirmation box before testing it.");

                string warning = "Apply preset: " + preset.Name + "?\n\n" +
                                 "This build is for offline host testing. Presets should contain only values you personally verified for your own setup.";
                DialogResult result = MessageBox.Show(this, warning, "Confirm preset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                Log("Applying preset: " + preset.Name);
                SendXboxNotification("Ocelot preset: " + preset.Name);
                if (!string.IsNullOrWhiteSpace(preset.Description)) Log("Preset notes: " + preset.Description);

                foreach (PatchOperation op in preset.Operations)
                {
                    if (op.Kind == "command")
                    {
                        string response = _transport.SendCommand(op.Target);
                        Log("PRESET COMMAND > " + op.Target);
                        Log(response.Length == 0 ? "<no response>" : response);
                    }
                    else if (op.Kind == "read")
                    {
                        uint address = ResolvePresetAddress(op.Target);
                        int length = 16;
                        if (!string.IsNullOrWhiteSpace(op.Value)) length = int.Parse(op.Value);
                        byte[] data = _transport.GetMemory(address, length);
                        Log(string.Format("PRESET READ 0x{0:X8}: {1}", address, ToHex(data)));
                    }
                    else if (op.Kind == "write")
                    {
                        uint address = ResolvePresetAddress(op.Target);
                        byte[] data = ParseHexBytes(op.Value);
                        _transport.SetMemory(address, data);
                        Log(string.Format("PRESET WRITE 0x{0:X8}: {1}", address, ToHex(data)));
                    }
                    else
                    {
                        Log("SKIPPED unknown preset operation: " + op.Kind);
                    }
                }

                Log("Preset finished.");
                SendXboxNotification("Ocelot preset finished: " + preset.Name);
            }
            catch (Exception ex)
            {
                Log("PRESET ERROR: " + ex.Message);
            }
        }

        private uint ResolvePresetAddress(string target)
        {
            if (string.IsNullOrWhiteSpace(target)) throw new FormatException("Preset target is blank.");
            if (target.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return ProfileLoader.ParseHexAddress(target);

            TuProfile profile = cmbProfiles.SelectedItem as TuProfile;
            if (profile == null) throw new InvalidOperationException("No TU profile selected.");

            foreach (OffsetEntry entry in profile.Offsets)
            {
                if (entry.Key.Equals(target, StringComparison.OrdinalIgnoreCase))
                    return ProfileLoader.ParseHexAddress(entry.AddressHex);
                if (("offset." + entry.Key).Equals(target, StringComparison.OrdinalIgnoreCase))
                    return ProfileLoader.ParseHexAddress(entry.AddressHex);
            }

            throw new KeyNotFoundException("Preset target not found in selected TU profile: " + target);
        }

        private void SendRawCommand()
        {
            try
            {
                RequireTransport();
                string command = txtCommand.Text.Trim();
                if (command.Length == 0) throw new InvalidOperationException("Command is blank.");
                string response = _transport.SendCommand(command);
                Log("> " + command);
                Log(response.Length == 0 ? "<no response>" : response);
                SendXboxNotification("Ocelot command sent");
            }
            catch (Exception ex)
            {
                Log("COMMAND ERROR: " + ex.Message);
            }
        }

        private void SendXboxNotification(string message)
        {
            try
            {
                if (chkXboxNotifications == null || !chkXboxNotifications.Checked) return;
                if (_transport == null || !_transport.IsConnected) return;

                string safe = SanitizeNotificationText(message);
                if (safe.Length == 0) return;

                if (_transport.Name.IndexOf("Mock", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Log("NOTIFY MOCK: " + safe);
                    return;
                }

                string[] commands = new string[]
                {
                    "notify \"" + safe + "\"",
                    "xnotify \"" + safe + "\"",
                    "xnotify text=\"" + safe + "\""
                };

                string lastResponse = string.Empty;
                for (int i = 0; i < commands.Length; i++)
                {
                    string response = _transport.SendCommand(commands[i]);
                    lastResponse = response == null ? string.Empty : response;
                    if (lastResponse.Length == 0 ||
                        lastResponse.StartsWith("200", StringComparison.Ordinal) ||
                        lastResponse.StartsWith("201", StringComparison.Ordinal) ||
                        lastResponse.StartsWith("202", StringComparison.Ordinal) ||
                        lastResponse.IndexOf("OK", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        Log("Xbox notification sent: " + safe);
                        return;
                    }
                }

                Log("Xbox notification command was not accepted. Last response: " + (lastResponse.Length == 0 ? "<no response>" : lastResponse));
            }
            catch (Exception ex)
            {
                Log("NOTIFICATION ERROR: " + ex.Message);
            }
        }

        private static string SanitizeNotificationText(string text)
        {
            if (text == null) return string.Empty;
            var sb = new StringBuilder();
            foreach (char c in text)
            {
                if (c == '"' || c == '\\') continue;
                if (char.IsControl(c)) continue;
                sb.Append(c);
                if (sb.Length >= 64) break;
            }
            return sb.ToString().Trim();
        }

        private static byte[] ParseHexBytes(string text)
        {
            if (text == null) throw new FormatException("Hex input is blank.");
            string hex = text.Replace(" ", "").Replace("-", "").Replace(",", "").Replace("\r", "").Replace("\n", "").Replace("\t", "").Replace("0x", "").Replace("0X", "");
            if (hex.Length == 0) throw new FormatException("Hex input is blank.");
            if (hex.Length % 2 != 0) throw new FormatException("Hex byte string must have an even number of digits.");
            byte[] data = new byte[hex.Length / 2];
            for (int i = 0; i < data.Length; i++) data[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return data;
        }

        private static string ToHex(byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", " ");
        }

        private void Log(string message)
        {
            if (txtOutput == null) return;
            txtOutput.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine);
        }
    }
}
