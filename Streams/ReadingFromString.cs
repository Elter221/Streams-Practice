namespace Streams
{
    public static class ReadingFromString
    {
        public static string ReadAllStreamContent(StringReader stringReader)
        {
            _ = stringReader ?? throw new ArgumentNullException(nameof(stringReader));
            return stringReader.ReadToEnd();
        }

        public static string ReadCurrentLine(StringReader stringReader)
        {
            _ = stringReader ?? throw new ArgumentNullException(nameof(stringReader));
            string? a = stringReader.ReadLine();
            return a is null ? string.Empty : a;
        }

        public static bool ReadNextCharacter(StringReader stringReader, out char currentChar)
        {
            _ = stringReader ?? throw new ArgumentNullException(nameof(stringReader));
            int nextChar = stringReader.Read();
            currentChar = nextChar == -1 ? ' ' : Convert.ToChar(nextChar);
            return nextChar != -1;
        }

        public static bool PeekNextCharacter(StringReader stringReader, out char currentChar)
        {
            _ = stringReader ?? throw new ArgumentNullException(nameof(stringReader));
            int nextChar = stringReader.Peek();
            currentChar = nextChar == -1 ? ' ' : Convert.ToChar(nextChar);
            return nextChar != -1;
        }

        public static char[] ReadCharactersToBuffer(StringReader stringReader, int count)
        {
            _ = stringReader ?? throw new ArgumentNullException(nameof(stringReader));
            char[] buffer = new char[count];
            _ = stringReader.ReadBlock(buffer, 0, count);
            return buffer;
        }
    }
}
