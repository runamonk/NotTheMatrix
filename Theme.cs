namespace NotTheMatrix
{
    // Head is a brand new character, Fore is once it settles, Dim is the last one before a clear
    public record Theme(Color Back, Color Head, Color Fore, Color Dim)
    {
        public static readonly string[] Names = { "Green", "Amber", "Red", "Blue Screen", "Rainbow" };

        public static Theme Get(string name)
        {
            return name switch
            {
                "Amber" => new Theme(Color.Black, Color.FromArgb(255, 230, 170), Color.FromArgb(255, 176, 0), Color.FromArgb(110, 70, 0)),
                "Red" => new Theme(Color.Black, Color.FromArgb(255, 200, 200), Color.Red, Color.DarkRed),
                "Blue Screen" => new Theme(Color.FromArgb(0, 0, 170), Color.White, Color.FromArgb(190, 190, 255), Color.FromArgb(70, 70, 220)),
                "Rainbow" => Rainbow(),
                _ => new Theme(Color.Black, Color.PaleGreen, Color.Lime, Color.DarkGreen)
            };
        }

        // a new random hue every call, so each column run gets its own color
        private static Theme Rainbow()
        {
            int hue = Random.Shared.Next(360);
            return new Theme(Color.Black, FromHsv(hue, 0.3, 1), FromHsv(hue, 1, 1), FromHsv(hue, 1, 0.4));
        }

        public static Color Lerp(Color from, Color to, double amount)
        {
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        private static Color FromHsv(double hue, double saturation, double value)
        {
            double c = value * saturation;
            double x = c * (1 - Math.Abs(hue / 60 % 2 - 1));
            double m = value - c;
            (double r, double g, double b) = (hue / 60) switch
            {
                < 1 => (c, x, 0.0),
                < 2 => (x, c, 0.0),
                < 3 => (0.0, c, x),
                < 4 => (0.0, x, c),
                < 5 => (x, 0.0, c),
                _ => (c, 0.0, x)
            };
            return Color.FromArgb((int)((r + m) * 255), (int)((g + m) * 255), (int)((b + m) * 255));
        }
    }
}
