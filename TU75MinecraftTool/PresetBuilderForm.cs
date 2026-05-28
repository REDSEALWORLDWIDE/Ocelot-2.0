using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TU75MinecraftTool.Models;

namespace TU75MinecraftTool
{
    public sealed class PresetBuilderForm : Form
    {
        private readonly string _presetDirectory;
        private readonly List<PatchOperation> _operations;

        private TextBox txtName;
        private TextBox txtDescription;
        private CheckBox chkOfflineOnly;
        private CheckBox chkHostOnly;
        private CheckBox chkRequireMock;
        private CheckBox chkDisabled;

        private ComboBox cmbOperationKind;
        private TextBox txtTarget;
        private TextBox txtValue;
        private TextBox txtNotes;
        private ListBox lstOperations;

        private TextBox txtPlain;
        private ComboBox cmbEncoding;
        private TextBox txtHex;
        private TextBox txtNumber;
        private ComboBox cmbNumberType;
        private CheckBox chkBigEndian;
        private TextBox txtDecoded;

        private Button btnSave;
        private Button btnClose;

        public bool PresetSaved { get; private set; }

        public PresetBuilderForm(string presetDirectory)
        {
            _presetDirectory = presetDirectory;
            _operations = new List<PatchOperation>();

            Text = "Ocelot Offline Host Preset Builder / Hex Creator";
            Width = 980;
            Height = 720;
            MinimumSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterParent;

            BuildUi();
        }

        private void BuildUi()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(10) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            Controls.Add(root);

            var titlePanel = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(250, 250, 250) };
            root.Controls.Add(titlePanel, 0, 0);

            var title = new Label
            {
                Text = "Ocelot Offline Host Builder",
                AutoSize = true,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                Location = new Point(12, 10),
                ForeColor = Color.FromArgb(35, 35, 35)
            };
            titlePanel.Controls.Add(title);

            var sub = new Label
            {
                Text = "Build active offline host-only preset files, validate hex, encode/decode text and numbers, then save directly into your Presets folder.",
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                Location = new Point(16, 54),
                ForeColor = Color.FromArgb(90, 90, 90)
            };
            titlePanel.Controls.Add(sub);

            var tabs = new TabControl { Dock = DockStyle.Fill };
            root.Controls.Add(tabs, 0, 1);

            var presetTab = new TabPage("Preset File");
            var hexTab = new TabPage("Hex Creator / Decoder");
            tabs.TabPages.Add(presetTab);
            tabs.TabPages.Add(hexTab);

            BuildPresetTab(presetTab);
            BuildHexTab(hexTab);

            var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };
            root.Controls.Add(bottom, 0, 2);

            btnClose = new Button { Text = "Close", Width = 110, Height = 28 };
            btnClose.Click += delegate { Close(); };
            bottom.Controls.Add(btnClose);

            btnSave = new Button { Text = "Save Preset", Width = 130, Height = 28 };
            btnSave.Click += delegate { SavePreset(); };
            bottom.Controls.Add(btnSave);
        }

        private void BuildPresetTab(TabPage tab)
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(8) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            tab.Controls.Add(root);

            var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 16 };
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(left, 0, 0);

            AddLabel(left, "Preset name", 0);
            txtName = new TextBox { Dock = DockStyle.Fill, Text = "My Offline Preset" };
            left.Controls.Add(txtName, 1, 0);

            AddLabel(left, "Description", 1);
            txtDescription = new TextBox { Dock = DockStyle.Fill, Text = "Created with Ocelot Preset Builder." };
            left.Controls.Add(txtDescription, 1, 1);

            chkOfflineOnly = new CheckBox { Text = "offlineonly=true", Checked = true, Dock = DockStyle.Fill };
            left.Controls.Add(chkOfflineOnly, 0, 2);
            left.SetColumnSpan(chkOfflineOnly, 2);

            chkHostOnly = new CheckBox { Text = "hostonly=true", Checked = true, Dock = DockStyle.Fill };
            left.Controls.Add(chkHostOnly, 0, 3);
            left.SetColumnSpan(chkHostOnly, 2);

            chkRequireMock = new CheckBox { Text = "requiremocktransport=true (safest default)", Checked = true, Dock = DockStyle.Fill };
            left.Controls.Add(chkRequireMock, 0, 4);
            left.SetColumnSpan(chkRequireMock, 2);

            chkDisabled = new CheckBox { Text = "Save as disabled template", Checked = false, Dock = DockStyle.Fill, Visible = false };
            var activePresetNote = new Label { Text = "This build saves active .preset files only. Disabled templates were removed.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(80, 80, 80) };
            left.Controls.Add(activePresetNote, 0, 5);
            left.SetColumnSpan(activePresetNote, 2);

            var opHeader = new Label { Text = "Add Operation", Font = new Font("Segoe UI", 10f, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            left.Controls.Add(opHeader, 0, 6);
            left.SetColumnSpan(opHeader, 2);

            AddLabel(left, "Kind", 7);
            cmbOperationKind = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOperationKind.Items.Add("read");
            cmbOperationKind.Items.Add("write");
            cmbOperationKind.Items.Add("command");
            cmbOperationKind.SelectedIndex = 1;
            left.Controls.Add(cmbOperationKind, 1, 7);

            AddLabel(left, "Target", 8);
            txtTarget = new TextBox { Dock = DockStyle.Fill, Text = "MyOffsetKey" };
            left.Controls.Add(txtTarget, 1, 8);

            AddLabel(left, "Value", 9);
            txtValue = new TextBox { Dock = DockStyle.Fill, Text = "00 00 00 00" };
            left.Controls.Add(txtValue, 1, 9);

            AddLabel(left, "Notes", 10);
            txtNotes = new TextBox { Dock = DockStyle.Fill, Text = "Offline test operation" };
            left.Controls.Add(txtNotes, 1, 10);

            var btnAdd = new Button { Text = "Add Operation", Dock = DockStyle.Fill };
            btnAdd.Click += delegate { AddOperation(); };
            left.Controls.Add(btnAdd, 0, 11);

            var btnRemove = new Button { Text = "Remove Selected", Dock = DockStyle.Fill };
            btnRemove.Click += delegate { RemoveSelectedOperation(); };
            left.Controls.Add(btnRemove, 1, 11);

            var help = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "Preset operation format:\r\n" +
                       "read | OffsetKeyOr0xAddress | byteLength | notes\r\n" +
                       "write | OffsetKeyOr0xAddress | hex bytes | notes\r\n" +
                       "command | raw command | | notes\r\n\r\n" +
                       "Use offset keys from TU75.profile when possible. Direct 0x addresses also work, but bad addresses can freeze/crash a console. Keep requiremocktransport=true until you have personally verified your legal/offline values."
            };
            left.Controls.Add(help, 0, 12);
            left.SetColumnSpan(help, 2);
            left.SetRowSpan(help, 4);

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(right, 1, 0);

            var opListTitle = new Label { Text = "Preset Operations", Font = new Font("Segoe UI", 10f, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            right.Controls.Add(opListTitle, 0, 0);

            lstOperations = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 9f) };
            right.Controls.Add(lstOperations, 0, 1);
        }

        private void BuildHexTab(TabPage tab)
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(8) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tab.Controls.Add(root);

            var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 12 };
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(left, 0, 0);

            var textHeader = new Label { Text = "Text / Hex", Font = new Font("Segoe UI", 10f, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            left.Controls.Add(textHeader, 0, 0);
            left.SetColumnSpan(textHeader, 2);

            AddLabel(left, "Plain text", 1);
            txtPlain = new TextBox { Dock = DockStyle.Fill, Text = "Ocelot" };
            left.Controls.Add(txtPlain, 1, 1);

            AddLabel(left, "Encoding", 2);
            cmbEncoding = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEncoding.Items.Add("ASCII");
            cmbEncoding.Items.Add("UTF-8");
            cmbEncoding.Items.Add("Unicode LE");
            cmbEncoding.SelectedIndex = 0;
            left.Controls.Add(cmbEncoding, 1, 2);

            var btnTextToHex = new Button { Text = "Text -> Hex", Dock = DockStyle.Fill };
            btnTextToHex.Click += delegate { TextToHex(); };
            left.Controls.Add(btnTextToHex, 0, 3);

            var btnHexToText = new Button { Text = "Hex -> Text", Dock = DockStyle.Fill };
            btnHexToText.Click += delegate { HexToText(); };
            left.Controls.Add(btnHexToText, 1, 3);

            AddLabel(left, "Hex bytes", 4);
            txtHex = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 120, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 9f), Text = "4F 63 65 6C 6F 74" };
            left.Controls.Add(txtHex, 0, 5);
            left.SetColumnSpan(txtHex, 2);

            var btnValidate = new Button { Text = "Validate / Normalize Hex", Dock = DockStyle.Fill };
            btnValidate.Click += delegate { ValidateHex(); };
            left.Controls.Add(btnValidate, 0, 6);
            left.SetColumnSpan(btnValidate, 2);

            AddLabel(left, "Decoded", 7);
            txtDecoded = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 140, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 9f), ReadOnly = true };
            left.Controls.Add(txtDecoded, 0, 8);
            left.SetColumnSpan(txtDecoded, 2);

            var btnUseHex = new Button { Text = "Use Hex as Write Value", Dock = DockStyle.Fill };
            btnUseHex.Click += delegate { txtValue.Text = txtHex.Text.Trim(); };
            left.Controls.Add(btnUseHex, 0, 9);
            left.SetColumnSpan(btnUseHex, 2);

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 12 };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(right, 1, 0);

            var numHeader = new Label { Text = "Number Encoder", Font = new Font("Segoe UI", 10f, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            right.Controls.Add(numHeader, 0, 0);
            right.SetColumnSpan(numHeader, 2);

            AddLabel(right, "Number", 1);
            txtNumber = new TextBox { Dock = DockStyle.Fill, Text = "1.0" };
            right.Controls.Add(txtNumber, 1, 1);

            AddLabel(right, "Type", 2);
            cmbNumberType = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNumberType.Items.Add("float32");
            cmbNumberType.Items.Add("double64");
            cmbNumberType.Items.Add("int32");
            cmbNumberType.Items.Add("uint32");
            cmbNumberType.Items.Add("int16");
            cmbNumberType.Items.Add("uint16");
            cmbNumberType.Items.Add("byte");
            cmbNumberType.SelectedIndex = 0;
            right.Controls.Add(cmbNumberType, 1, 2);

            chkBigEndian = new CheckBox { Text = "Big endian / Xbox PPC style", Checked = true, Dock = DockStyle.Fill };
            right.Controls.Add(chkBigEndian, 0, 3);
            right.SetColumnSpan(chkBigEndian, 2);

            var btnNumberToHex = new Button { Text = "Number -> Hex", Dock = DockStyle.Fill };
            btnNumberToHex.Click += delegate { NumberToHex(); };
            right.Controls.Add(btnNumberToHex, 0, 4);
            right.SetColumnSpan(btnNumberToHex, 2);

            var explanation = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "Useful conversions:\r\n" +
                       "float32 1.0 big endian = 3F 80 00 00\r\n" +
                       "float32 2.0 big endian = 40 00 00 00\r\n" +
                       "int32 1 big endian = 00 00 00 01\r\n\r\n" +
                       "Xbox 360 PowerPC values are commonly big-endian. This builder defaults to big-endian for safer console-style encoding."
            };
            right.Controls.Add(explanation, 0, 5);
            right.SetColumnSpan(explanation, 2);
            right.SetRowSpan(explanation, 7);
        }

        private void AddLabel(TableLayoutPanel panel, string text, int row)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        }

        private void AddOperation()
        {
            try
            {
                string kind = (cmbOperationKind.SelectedItem == null ? "" : cmbOperationKind.SelectedItem.ToString()).Trim().ToLowerInvariant();
                string target = txtTarget.Text.Trim();
                string value = txtValue.Text.Trim();

                if (kind.Length == 0) throw new InvalidOperationException("Choose an operation kind.");
                if (target.Length == 0) throw new InvalidOperationException("Target cannot be blank.");

                if (kind == "write")
                {
                    value = NormalizeHex(value);
                }
                else if (kind == "read")
                {
                    int length;
                    if (!int.TryParse(value, out length) || length <= 0) throw new FormatException("Read value must be a positive byte length.");
                    value = length.ToString(CultureInfo.InvariantCulture);
                }
                else if (kind == "command")
                {
                    value = "";
                }
                else
                {
                    throw new InvalidOperationException("Unknown operation kind.");
                }

                var op = new PatchOperation { Kind = kind, Target = target, Value = value, Notes = txtNotes.Text.Trim() };
                _operations.Add(op);
                RefreshOperationList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Operation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveSelectedOperation()
        {
            int index = lstOperations.SelectedIndex;
            if (index < 0 || index >= _operations.Count) return;
            _operations.RemoveAt(index);
            RefreshOperationList();
        }

        private void RefreshOperationList()
        {
            lstOperations.Items.Clear();
            for (int i = 0; i < _operations.Count; i++)
            {
                PatchOperation op = _operations[i];
                lstOperations.Items.Add(string.Format("operation.{0}={1}|{2}|{3}|{4}", i + 1, op.Kind, op.Target, op.Value, op.Notes));
            }
        }

        private void SavePreset()
        {
            try
            {
                string name = txtName.Text.Trim();
                if (name.Length == 0) throw new InvalidOperationException("Preset name cannot be blank.");
                if (_operations.Count == 0) throw new InvalidOperationException("Add at least one operation before saving.");
                if (!Directory.Exists(_presetDirectory)) Directory.CreateDirectory(_presetDirectory);

                string fileBase = SanitizeFileName(name.Replace(' ', '_'));
                string extension = ".preset";
                string filePath = Path.Combine(_presetDirectory, fileBase + extension);
                int duplicate = 2;
                while (File.Exists(filePath))
                {
                    filePath = Path.Combine(_presetDirectory, fileBase + "_" + duplicate.ToString(CultureInfo.InvariantCulture) + extension);
                    duplicate++;
                }

                var sb = new StringBuilder();
                sb.AppendLine("# Created by Ocelot Preset Builder");
                sb.AppendLine("# Review every address/value before testing on hardware.");
                sb.AppendLine("name=" + name);
                sb.AppendLine("description=" + txtDescription.Text.Trim());
                sb.AppendLine("offlineonly=" + BoolText(chkOfflineOnly.Checked));
                sb.AppendLine("hostonly=" + BoolText(chkHostOnly.Checked));
                sb.AppendLine("requiremocktransport=" + BoolText(chkRequireMock.Checked));
                                for (int i = 0; i < _operations.Count; i++)
                {
                    PatchOperation op = _operations[i];
                    sb.AppendLine(string.Format("operation.{0}={1}|{2}|{3}|{4}", i + 1, op.Kind, op.Target, op.Value, op.Notes));
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                PresetSaved = true;
                MessageBox.Show(this, "Saved preset:\n" + filePath, "Preset saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TextToHex()
        {
            try
            {
                byte[] data = GetSelectedEncoding().GetBytes(txtPlain.Text);
                txtHex.Text = ToHex(data);
                txtDecoded.Text = "Encoded " + data.Length + " byte(s).";
            }
            catch (Exception ex)
            {
                txtDecoded.Text = "TEXT ENCODE ERROR: " + ex.Message;
            }
        }

        private void HexToText()
        {
            try
            {
                byte[] data = ParseHexBytes(txtHex.Text);
                txtDecoded.Text = GetSelectedEncoding().GetString(data);
            }
            catch (Exception ex)
            {
                txtDecoded.Text = "HEX DECODE ERROR: " + ex.Message;
            }
        }

        private void ValidateHex()
        {
            try
            {
                txtHex.Text = NormalizeHex(txtHex.Text);
                txtDecoded.Text = "Valid hex. Byte count: " + ParseHexBytes(txtHex.Text).Length.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                txtDecoded.Text = "HEX ERROR: " + ex.Message;
            }
        }

        private void NumberToHex()
        {
            try
            {
                string type = cmbNumberType.SelectedItem == null ? "float32" : cmbNumberType.SelectedItem.ToString();
                byte[] data;
                if (type == "float32") data = BitConverter.GetBytes(float.Parse(txtNumber.Text, CultureInfo.InvariantCulture));
                else if (type == "double64") data = BitConverter.GetBytes(double.Parse(txtNumber.Text, CultureInfo.InvariantCulture));
                else if (type == "int32") data = BitConverter.GetBytes(int.Parse(txtNumber.Text, CultureInfo.InvariantCulture));
                else if (type == "uint32") data = BitConverter.GetBytes(uint.Parse(txtNumber.Text, CultureInfo.InvariantCulture));
                else if (type == "int16") data = BitConverter.GetBytes(short.Parse(txtNumber.Text, CultureInfo.InvariantCulture));
                else if (type == "uint16") data = BitConverter.GetBytes(ushort.Parse(txtNumber.Text, CultureInfo.InvariantCulture));
                else if (type == "byte") data = new byte[] { byte.Parse(txtNumber.Text, CultureInfo.InvariantCulture) };
                else throw new InvalidOperationException("Unknown number type.");

                bool machineLittle = BitConverter.IsLittleEndian;
                bool wantBig = chkBigEndian.Checked;
                if (data.Length > 1 && machineLittle == wantBig) Array.Reverse(data);

                txtHex.Text = ToHex(data);
                txtDecoded.Text = type + " encoded as " + (wantBig ? "big endian" : "little endian") + ".";
            }
            catch (Exception ex)
            {
                txtDecoded.Text = "NUMBER ENCODE ERROR: " + ex.Message;
            }
        }

        private Encoding GetSelectedEncoding()
        {
            string value = cmbEncoding.SelectedItem == null ? "ASCII" : cmbEncoding.SelectedItem.ToString();
            if (value == "UTF-8") return Encoding.UTF8;
            if (value == "Unicode LE") return Encoding.Unicode;
            return Encoding.ASCII;
        }

        private static string NormalizeHex(string text)
        {
            return ToHex(ParseHexBytes(text));
        }

        private static byte[] ParseHexBytes(string text)
        {
            string hex = text.Replace(" ", "").Replace("-", "").Replace(",", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
            hex = hex.Replace("0x", "").Replace("0X", "");
            if (hex.Length == 0) return new byte[0];
            if (hex.Length % 2 != 0) throw new FormatException("Hex byte string must have an even number of digits.");
            byte[] data = new byte[hex.Length / 2];
            for (int i = 0; i < data.Length; i++) data[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return data;
        }

        private static string ToHex(byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", " ");
        }

        private static string SanitizeFileName(string text)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) text = text.Replace(c, '_');
            return text;
        }

        private static string BoolText(bool value)
        {
            return value ? "true" : "false";
        }
    }
}
