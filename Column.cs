using System.Drawing.Imaging;

namespace NotTheMatrix
{
    public class Column
    {
        private int speed = 0;
        private int column = 0;
        private int maxrows = 0;
        private int top = 0;
        private int height = 0;
        private int rows = 0;
        private int trail = 0;
        private Control canvas;
        private Settings settings;
        private Font font;
        private Size cell;
        private string characters;
        private Theme theme;
        // flipped white glyphs when mirroring is on, shared by all columns
        private Dictionary<char, Bitmap>? mirrored;
        // what's on screen, so we can fade, glitch and repaint it. '\0' is an empty cell
        private char[] cells;
        private Color[] colors;

        // top and height are in canvas coordinates, so a column stays on its own monitor
        public Column(Control canvas, Settings settings, Font font, Size cell, Dictionary<char, Bitmap>? mirrored, int column, int top, int height)
        {
            this.canvas = canvas;
            this.settings = settings;
            this.font = font;
            this.cell = cell;
            this.mirrored = mirrored;
            this.column = column;
            this.top = top;
            this.height = height;
            characters = settings.GetCharacters();
            theme = Theme.Get(settings.ThemeName);
            trail = Random.Shared.Next(6, 20);
            maxrows = height / cell.Height;
            cells = new char[maxrows];
            colors = new Color[maxrows];
            SetRandomSpeed();
        }

        async Task doTheThings()
        {
            // too small to fit even one character, e.g. a huge font in the preview box
            if (maxrows == 0)
                return;

            // delay the start randomly, this way we get a staggered effect
            await Task.Delay(Random.Shared.Next(100, Math.Max(0, settings.StartDelay) * 1000 + 101));

            while (!canvas.IsDisposed)
            {
                await Task.Delay(speed);

                // clear if column is full or random chance occurs
                if (rows >= maxrows || Random.Shared.NextDouble() * 1000 < 5 * Settings.Scale(settings.Density))
                    await Clear();

                await AddCharacter();

                if (settings.Glitches && Random.Shared.Next(0, 100) < 3)
                    Glitch();

                if (Random.Shared.Next(0, 1000) < 10)
                    SetRandomSpeed();
            }
        }

        private async Task AddCharacter()
        {
            int row = rows;
            cells[row] = GetRandomCharacter();
            colors[row] = theme.Head;
            Draw(row, row);
            await Task.Delay(25);

            colors[row] = theme.Fore;
            Draw(row, row);
            if (settings.FadingTrails)
                Fade(row);
            await Task.Delay(25);
            rows++;
        }

        private async Task Clear()
        {
            if (rows == 0)
                return;

            // the last character flashes white to finish the column off
            colors[rows - 1] = Color.White;
            Draw(rows - 1, rows - 1);
            await Task.Delay(25);

            if (settings.FadingTrails)
            {
                // keep moving an invisible head down so the trail fades out
                for (int head = rows; head <= rows + trail; head++)
                {
                    Fade(head);
                    await Task.Delay(speed);
                }
            }
            else
            {
                colors[rows - 1] = theme.Dim;
                Draw(rows - 1, rows - 1);
                await Task.Delay(25);
            }

            Array.Clear(cells);
            Draw(0, maxrows - 1);
            await Task.Delay((int)(Random.Shared.Next(2000, 100000) * Settings.Scale(settings.Density)));
            rows = 0;

            // rainbow gets a new color every run
            theme = Theme.Get(settings.ThemeName);
        }

        // darken the characters behind the head, the oldest one drops off
        private void Fade(int head)
        {
            int from = Math.Max(0, head - trail - 1);
            for (int row = from; row < Math.Min(head, maxrows); row++)
            {
                int distance = head - row;
                if (distance > trail)
                    cells[row] = '\0';
                else
                    colors[row] = Theme.Lerp(theme.Fore, theme.Back, (double)distance / (trail + 1));
            }
            Draw(from, head - 1);
        }

        // swap a random character that's already on screen, never the head
        private void Glitch()
        {
            if (rows < 2)
                return;

            int row = Random.Shared.Next(0, rows - 1);
            if (cells[row] == '\0')
                return;

            cells[row] = GetRandomCharacter();
            Draw(row, row);
        }

        private char GetRandomCharacter()
        {
            return characters[Random.Shared.Next(characters.Length)];
        }

        private void Draw(int from, int to)
        {
            if (canvas.IsDisposed)
                return;

            using (Graphics g = canvas.CreateGraphics())
            {
                for (int row = Math.Max(0, from); row <= Math.Min(to, maxrows - 1); row++)
                    DrawCell(g, row);
            }
        }

        // used when windows asks the form to repaint, the background is already cleared
        public void DrawAll(Graphics g)
        {
            for (int row = 0; row < maxrows; row++)
            {
                if (cells[row] != '\0')
                    DrawCell(g, row);
            }
        }

        private void DrawCell(Graphics g, int row)
        {
            var rect = new Rectangle(column * cell.Width, top + row * cell.Height, cell.Width, cell.Height);
            // glyphs hang a little below their cell, the next row's fill covers that but the last row
            // has nothing under it, so it owns the leftover strip down to the bottom of the column
            if (row == maxrows - 1)
                rect.Height = height - row * cell.Height;
            using (var brush = new SolidBrush(theme.Back))
                g.FillRectangle(brush, rect);

            if (cells[row] == '\0')
                return;

            if (mirrored != null)
                DrawMirrored(g, rect.Location, mirrored[cells[row]], colors[row]);
            else
                TextRenderer.DrawText(g, cells[row].ToString(), font, rect.Location, colors[row], Constants.TEXT_FLAGS);
        }

        // tint the white glyph with the cell color, its brightness becomes the alpha so any background shows through
        private static void DrawMirrored(Graphics g, Point location, Bitmap glyph, Color color)
        {
            var matrix = new ColorMatrix(new float[][]
            {
                new float[] { 0, 0, 0, 1 / 3f, 0 },
                new float[] { 0, 0, 0, 1 / 3f, 0 },
                new float[] { 0, 0, 0, 1 / 3f, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
            });

            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix);
                g.DrawImage(glyph, new Rectangle(location, glyph.Size), 0, 0, glyph.Width, glyph.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        private void SetRandomSpeed()
        {
            speed = (int)(Random.Shared.Next(25, 2000) * Settings.Scale(settings.Speed));
        }

        // must be called on the UI thread, the awaits then come back to it
        public async void Start()
        {
            await doTheThings();
        }
    }
}
