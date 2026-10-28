using System.Runtime.InteropServices;

namespace NotTheMatrix
{
    public partial class NotTheMatrix : Form
    {
        private const int GWL_STYLE = -16;
        private const int WS_CHILD = 0x40000000;

        private int maxcols;
        private bool fullscreen;
        private bool preview;
        private List<Column> Columns;
        private Settings settings;
        private Font font;
        private Size cell;
        private Dictionary<char, Bitmap>? mirrored;
        private Point? mouseStart;

        [DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr child, IntPtr parent);
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int value);
        [DllImport("user32.dll")]
        private static extern bool GetClientRect(IntPtr hwnd, out Rectangle rect);

        public NotTheMatrix(string runType, Settings settings, IntPtr previewHandle = default)
        {
            this.settings = settings;
            font = settings.CreateFont();
            Columns = new List<Column>();
            FormBorderStyle = FormBorderStyle.None;

            ShowInTaskbar = false;
            ControlBox = false;
            StartPosition = FormStartPosition.Manual;

            if (runType == "fullscreen")
            {
                fullscreen = true;
                Cursor.Hide();
                TopMost = true;
                // covers every monitor, including ones left of or above the primary
                Bounds = SystemInformation.VirtualScreen;
            }
            else if (previewHandle != IntPtr.Zero)
            {
                // live in the little preview box in the screen saver settings dialog
                preview = true;
                SetParent(Handle, previewHandle);
                SetWindowLong(Handle, GWL_STYLE, GetWindowLong(Handle, GWL_STYLE) | WS_CHILD);
                GetClientRect(previewHandle, out Rectangle rect); // RECT and Rectangle line up since left/top are 0
                Location = new Point(0, 0);
                Size = new Size(rect.Width, rect.Height);
            }
            else
            {
                Cursor.Hide();
                TopMost = true;
                Location = new Point(0, 0);
                Size = new Size(500, 500);
            }

            var theme = Theme.Get(settings.ThemeName);
            BackColor = theme.Back;
            ForeColor = theme.Fore;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            cell = MeasureCell();
            maxcols = ClientSize.Width / cell.Width;
            if (settings.MirrorCharacters)
                mirrored = BuildMirrored();

            StartColumns();
        }

        // as wide as the widest character, but never narrower than the font size so the columns don't crowd
        private Size MeasureCell()
        {
            int size = (int)Math.Ceiling(font.Size);
            int widest = 0;
            foreach (char c in settings.GetCharacters().Distinct())
                widest = Math.Max(widest, TextRenderer.MeasureText(c.ToString(), font, Size.Empty, Constants.TEXT_FLAGS).Width);

            return new Size(Math.Max(widest, size), size);
        }

        // TextRenderer can't draw flipped, so draw each character once in white, centered, and flip the bitmap
        private Dictionary<char, Bitmap> BuildMirrored()
        {
            var glyphs = new Dictionary<char, Bitmap>();
            foreach (char c in settings.GetCharacters().Distinct())
            {
                // full line height, not just the cell, so nothing gets clipped
                var size = TextRenderer.MeasureText(c.ToString(), font, Size.Empty, Constants.TEXT_FLAGS);
                var bitmap = new Bitmap(cell.Width, Math.Max(size.Height, cell.Height));
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.Black);
                    TextRenderer.DrawText(g, c.ToString(), font, new Point((cell.Width - size.Width) / 2, 0), Color.White, Color.Black, Constants.TEXT_FLAGS);
                }
                bitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
                glyphs[c] = bitmap;
            }
            return glyphs;
        }

        private void StartColumns()
        {
            for (int i = 0; i < maxcols; i++)
            {
                int top = 0;
                int height = ClientSize.Height;

                if (fullscreen)
                {
                    // fit the column to the monitors it's on, stacked ones included
                    int x = Left + i * cell.Width + cell.Width / 2;
                    int screenTop = int.MaxValue;
                    int screenBottom = int.MinValue;
                    foreach (var s in Screen.AllScreens)
                    {
                        if (settings.PrimaryMonitorOnly && !s.Primary)
                            continue;

                        if (x >= s.Bounds.Left && x < s.Bounds.Right)
                        {
                            screenTop = Math.Min(screenTop, s.Bounds.Top);
                            screenBottom = Math.Max(screenBottom, s.Bounds.Bottom);
                        }
                    }

                    // no monitor under this column
                    if (screenTop == int.MaxValue)
                        continue;

                    top = screenTop - Top;
                    height = screenBottom - screenTop;
                }

                var column = new Column(this, settings, font, cell, mirrored, i, top, height);
                Columns.Add(column);
                column.Start();
            }
        }

        // redraw what's on screen when windows asks, e.g. something got dragged over the preview
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (var column in Columns)
                column.DrawAll(e.Graphics);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            font.Dispose();
            if (mirrored != null)
            {
                foreach (var glyph in mirrored.Values)
                    glyph.Dispose();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            Stop();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Stop();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!settings.ExitOnMouseMove)
                return;

            // windows sends a move when the window shows up, so only a real nudge counts
            if (mouseStart == null)
                mouseStart = e.Location;
            else if (Math.Abs(e.X - mouseStart.Value.X) > 10 || Math.Abs(e.Y - mouseStart.Value.Y) > 10)
                Stop();
        }

        private void Stop()
        {
            // the settings dialog owns the preview, it closes us
            if (preview)
                return;

            Cursor.Show();
            Close();
        }
    }
}
