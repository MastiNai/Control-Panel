using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DarkControlPanel
{
    public class MainForm : Form
    {
        private const int SidebarWidth = 176;
        private const int ContentPadding = 14;

        private readonly Timer scrollTimer = new Timer();
        private readonly Timer focusTimer = new Timer();
        private readonly Timer fadeTimer = new Timer();
        private readonly Timer clockTimer = new Timer();

        private Panel overviewPage;
        private Panel settingsPage;
        private Panel activityPage;
        private Panel phonePage;
        private Panel sidebar;
        private ToggleSwitch focusSwitch;
        private ToggleSwitch animationSwitch;
        private ToggleSwitch notificationsSwitch;
        private ToggleSwitch compactSwitch;
        private Panel borderPanel;
        private Panel viewport;
        private DarkScrollBar scrollBar;
        private Label content;
        private Label focusStatus;
        private Label animationStatus;
        private Label notificationsStatus;
        private Label compactStatus;
        private Label clockLabel;
        private TextBox activityLog;
        private TextBox phoneNumber;
        private TextBox phoneLog;
        private ComboBox themeSelector;
        private float currentOffset;
        private float targetOffset;
        private float focusAmount;

        public MainForm()
        {
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Control Panel";
            ClientSize = new Size(980, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9.5f);
            DoubleBuffered = true;

            BuildUi();
            WireUpEvents();
            LoadSettings();
            ShowPage(overviewPage);
            UpdateStatus();
        }

        private void BuildUi()
        {
            sidebar = new Panel();
            sidebar.SetBounds(0, 0, SidebarWidth, 680);
            sidebar.BackColor = Theme.Card;

            Label brand = MakeLabel("NIGHT", 22, 24, new Font("Segoe UI Black", 15f), Theme.Accent);
            Label brandSub = MakeLabel("CONTROL", 22, 46, new Font("Segoe UI Semibold", 9f), Theme.TextMuted);
            sidebar.Controls.Add(brand);
            sidebar.Controls.Add(brandSub);

            Label navLabel = MakeLabel("WORKSPACE", 22, 92, new Font("Segoe UI Semibold", 8f), Theme.TextMuted);
            sidebar.Controls.Add(navLabel);

            Button overview = MakeNavButton("Overview", 18, 118, overviewPage);
            Button settings = MakeNavButton("Settings", 18, 162, settingsPage);
            Button activity = MakeNavButton("Activity", 18, 206, activityPage);
            Button phone = MakeNavButton("Phone", 18, 250, phonePage);
            overview.Tag = "active";
            ApplyNavState(overview, true);
            sidebar.Controls.Add(overview);
            sidebar.Controls.Add(settings);
            sidebar.Controls.Add(activity);
            sidebar.Controls.Add(phone);

            clockLabel = MakeLabel("00:00:00", 22, 630, new Font("Consolas", 11f), Theme.TextMuted);
            sidebar.Controls.Add(clockLabel);

            overviewPage = BuildOverviewPage();
            settingsPage = BuildSettingsPage();
            activityPage = BuildActivityPage();
            phonePage = BuildPhonePage();

            overview.Tag = overviewPage;
            settings.Tag = settingsPage;
            activity.Tag = activityPage;
            phone.Tag = phonePage;

            Controls.Add(overviewPage);
            Controls.Add(settingsPage);
            Controls.Add(activityPage);
            Controls.Add(phonePage);
            Controls.Add(sidebar);
        }

        private Button MakeNavButton(string text, int x, int y, Panel target)
        {
            Button button = new Button();
            button.Text = text;
            button.SetBounds(x, y, 140, 34);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Theme.Blend(Theme.Card, Theme.Accent, 0.12f);
            button.BackColor = Theme.Card;
            button.ForeColor = Theme.TextMuted;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
            button.Tag = target;
            button.Click += (s, e) =>
            {
                foreach (Control control in button.Parent.Controls)
                {
                    if (control is Button nav) ApplyNavState(nav, nav == button);
                }
                ShowPage((Panel)button.Tag);
            };
            return button;
        }

        private static void ApplyNavState(Button button, bool active)
        {
            button.BackColor = active ? Theme.Blend(Theme.Card, Theme.Accent, 0.16f) : Theme.Card;
            button.ForeColor = active ? Theme.Accent : Theme.TextMuted;
            button.FlatAppearance.BorderSize = 0;
        }

        private Panel BuildOverviewPage()
        {
            Panel page = MakePage("System Overview", "Live local environment status");

            page.Controls.Add(MakeStatCard("CPU LOAD", "42%", 20, 90, Theme.Accent));
            page.Controls.Add(MakeStatCard("MEMORY", "6.4 GB", 210, 90, Color.FromArgb(124, 128, 255)));
            page.Controls.Add(MakeStatCard("DISK", "68%", 400, 90, Color.FromArgb(255, 177, 92)));
            page.Controls.Add(MakeStatCard("UPTIME", "12h 48m", 590, 90, Color.FromArgb(84, 196, 248)));

            Panel quick = MakeCard(20, 210, 770, 160, "Quick Controls");
            Label focusLabel = MakeLabel("Focus Mode", 20, 42, new Font("Segoe UI Semibold", 10f), Theme.Text);
            focusStatus = MakeLabel("Disabled", 20, 68, Font, Theme.TextMuted);
            focusSwitch = MakeToggle(quick.Width - 74, 48);

            Label animationLabel = MakeLabel("Smooth Animations", 205, 42, new Font("Segoe UI Semibold", 10f), Theme.Text);
            animationStatus = MakeLabel("Enabled", 205, 68, Font, Theme.TextMuted);
            animationSwitch = MakeToggle(quick.Width - 259, 48);
            animationSwitch.Animate = false;
            animationSwitch.Checked = true;
            animationSwitch.Animate = true;

            quick.Controls.Add(focusLabel);
            quick.Controls.Add(focusStatus);
            quick.Controls.Add(focusSwitch);
            quick.Controls.Add(animationLabel);
            quick.Controls.Add(animationStatus);
            quick.Controls.Add(animationSwitch);
            page.Controls.Add(quick);

            Panel monitor = MakeCard(20, 390, 770, 230, "Reading Monitor");
            borderPanel = new Panel();
            borderPanel.SetBounds(20, 42, 600, 168);
            borderPanel.BackColor = Theme.Border;
            viewport = new Panel();
            viewport.SetBounds(2, 2, 576, 164);
            viewport.BackColor = Theme.Card;

            content = new Label();
            content.AutoSize = true;
            content.MaximumSize = new Size(viewport.Width - 2 * ContentPadding, 0);
            content.Font = new Font("Segoe UI", 10f);
            content.ForeColor = Theme.Text;
            content.BackColor = Theme.Card;
            content.Text = AboutText();
            content.Location = new Point(ContentPadding, ContentPadding);
            viewport.Controls.Add(content);

            scrollBar = new DarkScrollBar();
            scrollBar.SetBounds(578, 2, 20, 164);
            scrollBar.BackColor = Theme.Card;
            borderPanel.Controls.Add(viewport);
            borderPanel.Controls.Add(scrollBar);
            monitor.Controls.Add(borderPanel);
            page.Controls.Add(monitor);

            return page;
        }

        private Panel MakeStatCard(string title, string value, int x, int y, Color accent)
        {
            Panel card = new Panel();
            card.SetBounds(x, y, 170, 100);
            card.BackColor = Theme.Card;
            card.Controls.Add(MakeLabel(title, 16, 14, new Font("Segoe UI Semibold", 8f), Theme.TextMuted));
            card.Controls.Add(MakeLabel(value, 16, 42, new Font("Segoe UI Semibold", 20f), Theme.Text));
            Panel line = new Panel();
            line.SetBounds(16, 82, 138, 3);
            line.BackColor = accent;
            card.Controls.Add(line);
            return card;
        }

        private Panel MakeCard(int x, int y, int width, int height, string title)
        {
            Panel card = new Panel();
            card.SetBounds(x, y, width, height);
            card.BackColor = Theme.Card;
            card.Controls.Add(MakeLabel(title, 20, 14, new Font("Segoe UI Semibold", 10f), Theme.Text));
            return card;
        }

        private Panel BuildSettingsPage()
        {
            Panel page = MakePage("Settings", "Configure your control panel");

            Panel general = MakeCard(20, 90, 770, 230, "General");
            general.Controls.Add(MakeSettingRow("Desktop notifications", "Show system and update alerts",
                out notificationsSwitch, out notificationsStatus, 42));
            general.Controls.Add(MakeSettingRow("Compact interface", "Reduce spacing across dashboard cards",
                out compactSwitch, out compactStatus, 126));

            Panel appearance = MakeCard(20, 340, 770, 230, "Appearance");
            appearance.Controls.Add(MakeLabel("Theme", 20, 52, Font, Theme.Text));
            themeSelector = new ComboBox();
            themeSelector.SetBounds(20, 82, 300, 28);
            themeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            themeSelector.Items.AddRange(new object[] { "Dark", "Midnight", "Forest", "Light" });
            themeSelector.SelectedIndex = 0;
            themeSelector.BackColor = Theme.Card;
            themeSelector.ForeColor = Theme.Text;
            themeSelector.SelectedIndexChanged += (s, e) =>
            {
                Theme.ApplyPreset(themeSelector.SelectedItem.ToString());
                ApplyTheme();
                SaveSettings();
                LogEvent("Theme changed to " + themeSelector.SelectedItem);
            };
            appearance.Controls.Add(themeSelector);

            appearance.Controls.Add(MakeLabel("Interface density", 20, 142, Font, Theme.Text));
            ComboBox density = new ComboBox();
            density.SetBounds(20, 168, 300, 28);
            density.DropDownStyle = ComboBoxStyle.DropDownList;
            density.Items.AddRange(new object[] { "Comfortable", "Compact", "Dense" });
            density.SelectedIndex = 0;
            density.BackColor = Theme.Card;
            density.ForeColor = Theme.Text;
            appearance.Controls.Add(density);

            page.Controls.Add(general);
            page.Controls.Add(appearance);
            return page;
        }

        private Panel MakeSettingRow(string title, string subtitle, out ToggleSwitch toggle,
            out Label status, int y)
        {
            Panel row = new Panel();
            row.SetBounds(20, y, 730, 70);
            row.BackColor = Theme.Card;
            row.Controls.Add(MakeLabel(title, 0, 10, new Font("Segoe UI Semibold", 10f), Theme.Text));
            row.Controls.Add(MakeLabel(subtitle, 0, 34, Font, Theme.TextMuted));
            toggle = MakeToggle(676, 10);
            status = MakeLabel("Disabled", 588, 14, Font, Theme.TextMuted);
            row.Controls.Add(status);
            row.Controls.Add(toggle);
            return row;
        }

        private Panel BuildActivityPage()
        {
            Panel page = MakePage("Activity", "Recent control-panel events");
            Panel logCard = MakeCard(20, 90, 770, 480, "Event Log");

            activityLog = new TextBox();
            activityLog.SetBounds(20, 44, 730, 410);
            activityLog.Multiline = true;
            activityLog.ReadOnly = true;
            activityLog.BorderStyle = BorderStyle.None;
            activityLog.BackColor = Theme.Card;
            activityLog.ForeColor = Theme.TextMuted;
            activityLog.Font = new Font("Consolas", 9.5f);
            activityLog.ScrollBars = ScrollBars.Vertical;
            activityLog.Text = DateStamp() + "  Panel initialized" + Environment.NewLine
                + DateStamp() + "  System metrics loaded" + Environment.NewLine
                + DateStamp() + "  Overview workspace ready";
            logCard.Controls.Add(activityLog);
            page.Controls.Add(logCard);
            return page;
        }

        private Panel BuildPhonePage()
        {
            Panel page = MakePage("Phone", "Dialer and recent calls");

            Panel dialer = MakeCard(20, 90, 360, 480, "Dial Pad");
            phoneNumber = new TextBox();
            phoneNumber.SetBounds(20, 44, 320, 36);
            phoneNumber.Font = new Font("Segoe UI Semibold", 16f);
            phoneNumber.TextAlign = HorizontalAlignment.Center;
            phoneNumber.BackColor = Theme.Card;
            phoneNumber.ForeColor = Theme.Text;
            phoneNumber.BorderStyle = BorderStyle.FixedSingle;
            dialer.Controls.Add(phoneNumber);

            string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "*", "0", "#" };
            for (int i = 0; i < keys.Length; i++)
            {
                Button key = new Button();
                key.Text = keys[i];
                key.SetBounds(38 + (i % 3) * 96, 94 + (i / 3) * 58, 78, 46);
                key.FlatStyle = FlatStyle.Flat;
                key.FlatAppearance.BorderColor = Theme.Border;
                key.BackColor = Theme.Card;
                key.ForeColor = Theme.Text;
                key.Font = new Font("Segoe UI Semibold", 12f);
                string digit = keys[i];
                key.Click += (s, e) => phoneNumber.AppendText(digit);
                dialer.Controls.Add(key);
            }

            Button call = new Button();
            call.Text = "Call";
            call.SetBounds(38, 430, 112, 36);
            call.FlatStyle = FlatStyle.Flat;
            call.BackColor = Theme.Accent;
            call.ForeColor = Color.White;
            call.Click += (s, e) => MakeCall();
            dialer.Controls.Add(call);

            Button clear = new Button();
            clear.Text = "Clear";
            clear.SetBounds(210, 430, 112, 36);
            clear.FlatStyle = FlatStyle.Flat;
            clear.BackColor = Theme.Card;
            clear.ForeColor = Theme.TextMuted;
            clear.Click += (s, e) => phoneNumber.Clear();
            dialer.Controls.Add(clear);

            Panel recent = MakeCard(400, 90, 390, 480, "Recent Calls");
            phoneLog = new TextBox();
            phoneLog.SetBounds(20, 44, 350, 410);
            phoneLog.Multiline = true;
            phoneLog.ReadOnly = true;
            phoneLog.BorderStyle = BorderStyle.None;
            phoneLog.BackColor = Theme.Card;
            phoneLog.ForeColor = Theme.TextMuted;
            phoneLog.Font = new Font("Consolas", 9.5f);
            phoneLog.ScrollBars = ScrollBars.Vertical;
            phoneLog.Text = "No recent calls";
            recent.Controls.Add(phoneLog);

            page.Controls.Add(dialer);
            page.Controls.Add(recent);
            return page;
        }

        private void MakeCall()
        {
            string number = phoneNumber.Text.Trim();
            if (number.Length == 0)
            {
                phoneLog.Text = "Enter a phone number." + Environment.NewLine + phoneLog.Text;
                return;
            }
            if (phoneLog.Text == "No recent calls")
                phoneLog.Clear();
            phoneLog.Text = DateStamp() + "  Outgoing call: " + number + Environment.NewLine + phoneLog.Text;
            LogEvent("Dialed " + number);
            phoneNumber.Clear();
        }

        private Panel MakePage(string title, string subtitle)
        {
            Panel page = new Panel();
            page.SetBounds(SidebarWidth, 0, 804, 680);
            page.BackColor = Theme.Background;
            page.Visible = false;
            page.Controls.Add(MakeLabel(title, 20, 24, new Font("Segoe UI Semibold", 20f), Theme.Text));
            page.Controls.Add(MakeLabel(subtitle, 22, 58, Font, Theme.TextMuted));
            return page;
        }

        private ToggleSwitch MakeToggle(int x, int y)
        {
            ToggleSwitch toggle = new ToggleSwitch();
            toggle.Location = new Point(x, y);
            toggle.BackColor = Theme.Card;
            return toggle;
        }

        private Label MakeLabel(string text, int x, int y, Font font, Color colour)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = colour;
            label.BackColor = Color.Transparent;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            return label;
        }

        private static string AboutText()
        {
            string nl = Environment.NewLine;
            return "Live system summary" + nl + nl
                + "This dashboard uses custom GDI+ controls, accessible keyboard controls, "
                + "and lightweight timers to keep the interface responsive." + nl + nl
                + "Available controls" + nl
                + "- Focus Mode highlights the reading monitor." + nl
                + "- Smooth Animations controls switch, scroll and window effects." + nl
                + "- Desktop notifications and compact interface settings are available." + nl
                + "- The scroll bar supports dragging, wheel, keyboard and track clicks." + nl + nl
                + "How to use it" + nl
                + "Open Settings to adjust interface behavior. Use Activity to review recent "
                + "panel events. Switches are saved automatically between sessions." + nl + nl
                + "Status" + nl
                + "The overview cards provide an at-a-glance view of CPU, memory, disk and uptime.";
        }

        private void WireUpEvents()
        {
            focusSwitch.CheckedChanged += (s, e) =>
            {
                RunFocusAnimation();
                UpdateStatus();
                SaveSettings();
                LogEvent("Focus Mode " + (focusSwitch.Checked ? "enabled" : "disabled"));
            };
            animationSwitch.CheckedChanged += (s, e) =>
            {
                focusSwitch.Animate = animationSwitch.Checked;
                animationSwitch.Animate = animationSwitch.Checked;
                notificationsSwitch.Animate = animationSwitch.Checked;
                compactSwitch.Animate = animationSwitch.Checked;
                if (!animationSwitch.Checked)
                {
                    scrollTimer.Stop();
                    currentOffset = targetOffset;
                    MoveContent();
                    focusTimer.Stop();
                    focusAmount = focusSwitch.Checked ? 1f : 0f;
                    ApplyFocusLook();
                }
                UpdateStatus();
                SaveSettings();
                LogEvent("Smooth Animations " + (animationSwitch.Checked ? "enabled" : "disabled"));
            };
            notificationsSwitch.CheckedChanged += (s, e) =>
            {
                notificationsStatus.Text = notificationsSwitch.Checked ? "Enabled" : "Disabled";
                SaveSettings();
                LogEvent("Desktop notifications " + (notificationsSwitch.Checked ? "enabled" : "disabled"));
            };
            compactSwitch.CheckedChanged += (s, e) =>
            {
                compactStatus.Text = compactSwitch.Checked ? "Enabled" : "Disabled";
                SaveSettings();
                LogEvent("Compact interface " + (compactSwitch.Checked ? "enabled" : "disabled"));
            };
            scrollBar.ValueChanged += OnScrollChanged;

            scrollTimer.Interval = 15;
            scrollTimer.Tick += OnScrollTick;
            focusTimer.Interval = 15;
            focusTimer.Tick += OnFocusTick;
            fadeTimer.Interval = 20;
            fadeTimer.Tick += OnFadeTick;
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => clockLabel.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateScrollRange();
            Opacity = 0;
            fadeTimer.Start();
            clockTimer.Start();
            clockLabel.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void ShowPage(Panel page)
        {
            overviewPage.Visible = page == overviewPage;
            settingsPage.Visible = page == settingsPage;
            activityPage.Visible = page == activityPage;
            phonePage.Visible = page == phonePage;
        }

        private void RunFocusAnimation()
        {
            if (animationSwitch.Checked) focusTimer.Start();
            else
            {
                focusAmount = focusSwitch.Checked ? 1f : 0f;
                ApplyFocusLook();
            }
        }

        private void OnFocusTick(object sender, EventArgs e)
        {
            float target = focusSwitch.Checked ? 1f : 0f;
            focusAmount += (target - focusAmount) * 0.2f;
            if (Math.Abs(target - focusAmount) < 0.02f)
            {
                focusAmount = target;
                focusTimer.Stop();
            }
            ApplyFocusLook();
        }

        private void ApplyFocusLook()
        {
            borderPanel.BackColor = Theme.Blend(Theme.Border, Theme.Accent, focusAmount);
            content.ForeColor = Theme.Blend(Theme.Text, Color.White, focusAmount);
        }

        private int MaxOffset()
        {
            return Math.Max(0, content.Height + 2 * ContentPadding - viewport.Height);
        }

        private void UpdateScrollRange()
        {
            float total = content.Height + 2 * ContentPadding;
            scrollBar.ThumbRatio = viewport.Height / total;
        }

        private void OnScrollChanged(object sender, EventArgs e)
        {
            targetOffset = MaxOffset() * scrollBar.Value / 100f;
            if (animationSwitch.Checked) scrollTimer.Start();
            else
            {
                currentOffset = targetOffset;
                MoveContent();
            }
        }

        private void OnScrollTick(object sender, EventArgs e)
        {
            currentOffset += (targetOffset - currentOffset) * 0.2f;
            if (Math.Abs(targetOffset - currentOffset) < 0.5f)
            {
                currentOffset = targetOffset;
                scrollTimer.Stop();
            }
            MoveContent();
        }

        private void MoveContent()
        {
            content.Top = ContentPadding - (int)Math.Round(currentOffset);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int max = MaxOffset();
            if (max <= 0) return;
            float pixels = e.Delta / 120f * 48f;
            int step = (int)Math.Round(pixels * 100f / max);
            if (step == 0) step = Math.Sign(pixels);
            scrollBar.Value -= step;
        }

        private void OnFadeTick(object sender, EventArgs e)
        {
            Opacity += 0.08;
            if (Opacity >= 1.0)
            {
                Opacity = 1.0;
                fadeTimer.Stop();
            }
        }

        private void UpdateStatus()
        {
            focusStatus.Text = focusSwitch.Checked ? "Enabled" : "Disabled";
            animationStatus.Text = animationSwitch.Checked ? "Enabled" : "Disabled";
        }

        private void ApplyTheme()
        {
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            sidebar.BackColor = Theme.Card;

            foreach (Panel page in new[] { overviewPage, settingsPage, activityPage, phonePage })
                page.BackColor = Theme.Background;

            ApplyThemeToControls(Controls);
            if (borderPanel != null)
                borderPanel.BackColor = Theme.Border;
            if (viewport != null)
                viewport.BackColor = Theme.Card;
            if (scrollBar != null)
                scrollBar.BackColor = Theme.Card;
            Invalidate(true);
        }

        private void ApplyThemeToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Panel panel)
                {
                    if (panel == sidebar || panel == borderPanel || panel == viewport
                        || panel == overviewPage || panel == settingsPage
                        || panel == activityPage || panel == phonePage)
                    {
                        if (panel == overviewPage || panel == settingsPage
                            || panel == activityPage || panel == phonePage)
                            panel.BackColor = Theme.Background;
                    }
                    else
                    {
                        panel.BackColor = Theme.Card;
                    }
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = Theme.Card;
                    textBox.ForeColor = Theme.Text;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = Theme.Card;
                    comboBox.ForeColor = Theme.Text;
                }
                else if (control is Button button)
                {
                    button.BackColor = Theme.Card;
                    button.ForeColor = Theme.Text;
                    button.FlatAppearance.BorderColor = Theme.Border;
                }
                else if (control is Label label)
                {
                    label.ForeColor = Theme.Text;
                }

                if (control.Controls.Count > 0)
                    ApplyThemeToControls(control.Controls);
            }
        }

        private string SettingsPath()
        {
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DarkControlPanel");
            Directory.CreateDirectory(directory);
            return Path.Combine(directory, "settings.ini");
        }

        private void SaveSettings()
        {
            if (focusSwitch == null || animationSwitch == null || notificationsSwitch == null || compactSwitch == null)
                return;
            File.WriteAllLines(SettingsPath(), new[]
            {
                "Focus=" + focusSwitch.Checked,
                "Animations=" + animationSwitch.Checked,
                "Notifications=" + notificationsSwitch.Checked,
                "Compact=" + compactSwitch.Checked,
                "Theme=" + (themeSelector == null ? "Dark" : themeSelector.SelectedItem.ToString())
            });
        }

        private void LoadSettings()
        {
            if (!File.Exists(SettingsPath())) return;
            foreach (string line in File.ReadAllLines(SettingsPath()))
            {
                string[] parts = line.Split(new[] { '=' }, 2);
                if (parts.Length != 2) continue;
                bool value;
                if (!bool.TryParse(parts[1], out value)) continue;
                switch (parts[0])
                {
                    case "Focus": focusSwitch.Animate = false; focusSwitch.Checked = value; focusSwitch.Animate = animationSwitch.Checked; break;
                    case "Animations": animationSwitch.Animate = false; animationSwitch.Checked = value; animationSwitch.Animate = value; break;
                    case "Notifications": notificationsSwitch.Animate = false; notificationsSwitch.Checked = value; notificationsSwitch.Animate = animationSwitch.Checked; break;
                    case "Compact": compactSwitch.Animate = false; compactSwitch.Checked = value; compactSwitch.Animate = animationSwitch.Checked; break;
                }
            }

            foreach (string line in File.ReadAllLines(SettingsPath()))
            {
                if (line.StartsWith("Theme=", StringComparison.Ordinal))
                {
                    string preset = line.Substring("Theme=".Length);
                    Theme.ApplyPreset(preset);
                    if (themeSelector.Items.Contains(preset))
                        themeSelector.SelectedItem = preset;
                    ApplyTheme();
                    break;
                }
            }
            ApplyFocusLook();
        }

        private void LogEvent(string message)
        {
            if (activityLog != null)
                activityLog.AppendText(Environment.NewLine + DateStamp() + "  " + message);
        }

        private static string DateStamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                scrollTimer.Dispose();
                focusTimer.Dispose();
                fadeTimer.Dispose();
                clockTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
