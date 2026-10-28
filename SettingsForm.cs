namespace NotTheMatrix
{
    public class SettingsForm : Form
    {
        private ComboBox theme = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private ComboBox characterSet = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private TextBox customCharacters = new TextBox { Width = 220 };
        private ComboBox fontName = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private NumericUpDown fontSize = new NumericUpDown { Minimum = 8, Maximum = 96, Width = 60 };
        private CheckBox fontBold = new CheckBox { Text = "Bold", AutoSize = true };
        // trackbars reserve room for ticks by default, which throws off the row labels
        private TrackBar speed = new TrackBar { Minimum = 1, Maximum = 10, Width = 150, TickStyle = TickStyle.None, AutoSize = false, Height = 26 };
        private TrackBar density = new TrackBar { Minimum = 1, Maximum = 10, Width = 150, TickStyle = TickStyle.None, AutoSize = false, Height = 26 };
        private NumericUpDown startDelay = new NumericUpDown { Minimum = 0, Maximum = 300, Width = 60 };
        private CheckBox fadingTrails = new CheckBox { Text = "Fading trails", AutoSize = true };
        private CheckBox glitches = new CheckBox { Text = "Random glitches", AutoSize = true };
        private CheckBox mirrorCharacters = new CheckBox { Text = "Mirror characters (movie style)", AutoSize = true };
        private CheckBox exitOnMouseMove = new CheckBox { Text = "Exit when the mouse moves", AutoSize = true };
        private CheckBox primaryMonitorOnly = new CheckBox { Text = "Primary monitor only", AutoSize = true };

        public SettingsForm(Settings settings)
        {
            Text = "Not The Matrix Settings";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(10);

            theme.Items.AddRange(Theme.Names);
            characterSet.Items.AddRange(Settings.CharacterSets);
            fontName.Items.AddRange(GetMonospaceFonts());
            if (!fontName.Items.Contains(settings.FontName))
                fontName.Items.Add(settings.FontName);
            characterSet.SelectedIndexChanged += (s, e) => customCharacters.Enabled = (string?)characterSet.SelectedItem == "Custom";

            // System style lets windows draw them, the default style comes out blank in dark mode
            var tryIt = new Button { Text = "Try it", FlatStyle = FlatStyle.System };
            var ok = new Button { Text = "OK", FlatStyle = FlatStyle.System };
            var cancel = new Button { Text = "Cancel", FlatStyle = FlatStyle.System };
            tryIt.Click += (s, e) => TryIt();
            ok.Click += (s, e) =>
            {
                ReadSettings().Save();
                Close();
            };
            cancel.Click += (s, e) => Close();
            AcceptButton = ok;
            CancelButton = cancel;

            var layout = new TableLayoutPanel { ColumnCount = 2, AutoSize = true };
            AddRow(layout, "Theme", theme);
            AddRow(layout, "Characters", characterSet);
            AddRow(layout, "Custom characters", customCharacters);
            AddRow(layout, "Font", fontName);
            AddRow(layout, "Font size", Flow(fontSize, fontBold));
            AddRow(layout, "Speed", Flow(Caption("Calm"), speed, Caption("Frantic")));
            AddRow(layout, "Density", Flow(Caption("Sparse"), density, Caption("Packed")));
            AddRow(layout, "Max start delay", Flow(startDelay, Caption("seconds")));
            AddRow(layout, string.Empty, fadingTrails);
            AddRow(layout, string.Empty, glitches);
            AddRow(layout, string.Empty, mirrorCharacters);
            AddRow(layout, string.Empty, exitOnMouseMove);
            AddRow(layout, string.Empty, primaryMonitorOnly);
            AddRow(layout, string.Empty, Flow(tryIt, ok, cancel));
            Controls.Add(layout);

            ShowSettings(settings);
        }

        private void ShowSettings(Settings settings)
        {
            theme.SelectedItem = settings.ThemeName;
            if (theme.SelectedIndex < 0)
                theme.SelectedIndex = 0;
            characterSet.SelectedItem = settings.CharacterSet;
            if (characterSet.SelectedIndex < 0)
                characterSet.SelectedIndex = 0;
            customCharacters.Text = settings.CustomCharacters;
            customCharacters.Enabled = settings.CharacterSet == "Custom";
            fontName.SelectedItem = settings.FontName;
            fontSize.Value = Math.Clamp(settings.FontSize, 8, 96);
            fontBold.Checked = settings.FontBold;
            speed.Value = Math.Clamp(settings.Speed, 1, 10);
            density.Value = Math.Clamp(settings.Density, 1, 10);
            startDelay.Value = Math.Clamp(settings.StartDelay, 0, 300);
            fadingTrails.Checked = settings.FadingTrails;
            glitches.Checked = settings.Glitches;
            mirrorCharacters.Checked = settings.MirrorCharacters;
            exitOnMouseMove.Checked = settings.ExitOnMouseMove;
            primaryMonitorOnly.Checked = settings.PrimaryMonitorOnly;
        }

        private Settings ReadSettings()
        {
            return new Settings
            {
                ThemeName = (string?)theme.SelectedItem ?? "Green",
                CharacterSet = (string?)characterSet.SelectedItem ?? Settings.CharacterSets[0],
                CustomCharacters = customCharacters.Text,
                FontName = (string?)fontName.SelectedItem ?? Constants.DEFAULT_FONT,
                FontSize = (int)fontSize.Value,
                FontBold = fontBold.Checked,
                Speed = speed.Value,
                Density = density.Value,
                StartDelay = (int)startDelay.Value,
                FadingTrails = fadingTrails.Checked,
                Glitches = glitches.Checked,
                MirrorCharacters = mirrorCharacters.Checked,
                ExitOnMouseMove = exitOnMouseMove.Checked,
                PrimaryMonitorOnly = primaryMonitorOnly.Checked
            };
        }

        // run it fullscreen with what's on the form, without saving
        private void TryIt()
        {
            using (var matrix = new NotTheMatrix("fullscreen", ReadSettings()))
                matrix.ShowDialog(this);
        }

        // fixed width fonts only, otherwise the columns look like a ransom note
        private static string[] GetMonospaceFonts()
        {
            var names = new List<string>();
            foreach (var family in FontFamily.Families)
            {
                if (!family.IsStyleAvailable(FontStyle.Regular))
                    continue;

                using (var font = new Font(family, 20, FontStyle.Regular, GraphicsUnit.Pixel))
                {
                    if (TextRenderer.MeasureText("iiii", font).Width == TextRenderer.MeasureText("WWWW", font).Width)
                        names.Add(family.Name);
                }
            }
            return names.ToArray();
        }

        private static void AddRow(TableLayoutPanel layout, string text, Control control)
        {
            layout.Controls.Add(new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left });
            layout.Controls.Add(control);
        }

        private static FlowLayoutPanel Flow(params Control[] controls)
        {
            var flow = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            flow.Controls.AddRange(controls);
            return flow;
        }

        private static Label Caption(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(3, 6, 3, 0) };
        }
    }
}
