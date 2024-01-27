using System.Text;

namespace Streams
{
    public static class ReadingFromStream
    {
        public static string ReadAllStreamContent(StreamReader streamReader)
        {
            _ = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
            return streamReader.ReadToEnd();
        }

        public static string[] ReadLineByLine(StreamReader streamReader)
        {
            _ = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
            List<string> lines = new List<string>();
            string? line;
            while ((line = streamReader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        public static StringBuilder ReadOnlyLettersAndNumbers(StreamReader streamReader)
        {
            _ = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
            StringBuilder str = new StringBuilder();
            while (true)
            {
                int character = streamReader.Peek();
                if (character == -1 || !char.IsLetterOrDigit(Convert.ToChar(character)))
                {
                    break;
                }

                _ = str.Append(Convert.ToChar(character));
                _ = streamReader.Read();
            }

            return str;
        }

        public static char[][] ReadAsCharArrays(StreamReader streamReader, int arraySize)
        {
            _ = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
            char[] array = new char[arraySize];
            List<char[]> chars = new List<char[]>();
            int num;
            do
            {
                num = streamReader.Read(array, 0, arraySize);
                if (num == 0)
                {
                    break;
                }

                if (num != arraySize)
                {
                    Array.Resize(ref array, num);
                    num = 0;
                }

                chars.Add(array.ToArray());
            }
            while (num != 0);

            return chars.ToArray();
        }
    }
}
