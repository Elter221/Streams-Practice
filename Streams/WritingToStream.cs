using System.Text;

namespace Streams
{
    public static class WritingToStream
    {
        public static void ReadAndWriteIntegers(StreamReader streamReader, StreamWriter outputWriter)
        {
            _ = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
            _ = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));

            while (true)
            {
                int read = streamReader.Read();
                if (read == -1)
                {
                    break;
                }

                outputWriter.Write(read);
            }
        }

        public static void ReadAndWriteChars(StreamReader streamReader, StreamWriter outputWriter)
        {
            _ = streamReader ?? throw new ArgumentNullException(nameof(streamReader));
            _ = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));

            while (true)
            {
                int read = streamReader.Read();
                if (read == -1)
                {
                    break;
                }

                outputWriter.Write(Convert.ToChar(read));
                outputWriter.Flush();
            }
        }

        public static void TransformBytesToHex(StreamReader contentReader, StreamWriter outputWriter)
        {
            _ = contentReader ?? throw new ArgumentNullException(nameof(contentReader));
            _ = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));

            while (true)
            {
                int read = contentReader.Read();
                if (read == -1)
                {
                    break;
                }

                outputWriter.Write("{0:X2}", read);
            }
        }

        public static void WriteLinesWithNumbers(StreamReader contentReader, StreamWriter outputWriter)
        {
            _ = contentReader ?? throw new ArgumentNullException(nameof(contentReader));
            _ = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));
            int count = 0;
            while (true)
            {
                string? read = contentReader.ReadLine();
                if (read is null)
                {
                    break;
                }

                count++;
                outputWriter.WriteLine($"{count:D3} {read}");
                outputWriter.Flush();
            }
        }

        public static void RemoveWordsFromContentAndWrite(StreamReader contentReader, StreamReader wordsReader, StreamWriter outputWriter)
        {
            _ = contentReader ?? throw new ArgumentNullException(nameof(contentReader));
            _ = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));
            _ = wordsReader ?? throw new ArgumentNullException(nameof(wordsReader));
            StringBuilder content = new StringBuilder();
            _ = content.Append(contentReader.ReadToEnd());
            while (true)
            {
                string? word = wordsReader.ReadLine();
                if (word is null)
                {
                    break;
                }

                _ = content.Replace(word, string.Empty);
            }

            outputWriter.Write(content.ToString());
        }
    }
}
