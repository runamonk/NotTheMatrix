using System.Text.Json;

namespace NotTheMatrix
{
    public class Settings
    {
        public static readonly string[] CharacterSets = { "Letters & digits", "Katakana", "Binary", "Hex", "Custom" };

        public string ThemeName { get; set; } = "Green";
        public string CharacterSet { get; set; } = "Letters & digits";
        public string CustomCharacters { get; set; } = "NOTTHEMATRIX";
        public string FontName { get; set; } = Constants.DEFAULT_FONT;
        public int FontSize { get; set; } = Constants.DEFAULT_SIZE;
        public bool FontBold { get; set; } = true;
        public int Speed { get; set; } = 5;         // 1 calm .. 10 frantic
        public int Density { get; set; } = 5;       // 1 sparse .. 10 packed
        public int StartDelay { get; set; } = 100;  // max seconds before a column starts
        public bool FadingTrails { get; set; }
        public bool Glitches { get; set; }
        public bool MirrorCharacters { get; set; }
        public bool ExitOnMouseMove { get; set; }   // off by default, the cats bump the desk
        public bool PrimaryMonitorOnly { get; set; }

        private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NotTheMatrix", "settings.json");

        public static Settings Load()
        {
            // a missing or broken file just means defaults, never a dead screensaver
            try
            {
                return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
            }
            catch
            {
                return new Settings();
            }
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }

        public string GetCharacters()
        {
            string characters = CharacterSet switch
            {
                "Katakana" => Constants.KATAKANA,
                "Binary" => Constants.BINARY,
                "Hex" => Constants.HEX,
                "Custom" => new string(CustomCharacters.Where(c => !char.IsWhiteSpace(c) && !char.IsSurrogate(c)).ToArray()),
                _ => Constants.LETTERS_AND_DIGITS
            };
            return characters.Length > 0 ? characters : Constants.LETTERS_AND_DIGITS;
        }

        public Font CreateFont()
        {
            int size = Math.Clamp(FontSize, 8, 96);
            try
            {
                return new Font(FontName, size, FontBold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
            }
            catch (ArgumentException)
            {
                // not every font has a bold
                return new Font(FontName, size, FontStyle.Regular, GraphicsUnit.Pixel);
            }
        }

        // turns a 1..10 slider into a timing multiplier, 5 is the original timing
        public static double Scale(int value)
        {
            return Math.Pow(2, (5 - Math.Clamp(value, 1, 10)) / 2.0);
        }
    }
}
