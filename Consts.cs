namespace NotTheMatrix
{
    public static class Constants
    {
        public const int DEFAULT_SIZE = 23;
        public const string DEFAULT_FONT = "Cascadia Mono";
        public const string LETTERS_AND_DIGITS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        public const string BINARY = "01";
        public const string HEX = "0123456789ABCDEF";
        // half width katakana U+FF66..U+FF9D plus digits, the movie look
        public static readonly string KATAKANA = new string(Enumerable.Range(0xFF66, 0xFF9D - 0xFF66 + 1).Select(c => (char)c).ToArray()) + "0123456789";
        // TextRenderer instead of DrawString, GDI falls back to another font for katakana and GDI+ doesn't
        public const TextFormatFlags TEXT_FLAGS = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
    }
}
