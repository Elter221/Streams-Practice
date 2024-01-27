namespace Streams
{
    public static class WritingToString
    {
        public static void WriteString(StringWriter stringWriter, string contentToWrite)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.Write(contentToWrite);
        }

        public static void WriteChar(StringWriter stringWriter, char charToWrite)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.Write(charToWrite);
        }

        public static void WriteInteger(StringWriter stringWriter, int integerToWrite)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.Write(integerToWrite);
        }

        public static void WriteIntegerWithNewLine(StringWriter stringWriter, int integerToWrite)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.WriteLine(integerToWrite);
        }

        public static void WriteFloat(StringWriter stringWriter, float floatToWrite)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.Write(floatToWrite);
        }

        public static void WriteFloatWithNewLine(StringWriter stringWriter, float floatToWrite)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.WriteLine(floatToWrite);
        }

        public static void WriteBooleansWithNewLines(StringWriter stringWriter, bool firstBoolean, bool secondBoolean, bool thirdBoolean)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            stringWriter.WriteLine(firstBoolean);
            stringWriter.WriteLine(secondBoolean);
            stringWriter.Write(thirdBoolean);
        }

        public static void WriteCharBuffer(StringWriter stringWriter, char[] buffer)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            _ = buffer ?? throw new ArgumentNullException(nameof(buffer));
            stringWriter.Write(buffer[2..5]);
        }

        public static void WriteCharBufferWithNewLines(StringWriter stringWriter, char[] buffer)
        {
            _ = stringWriter ?? throw new ArgumentNullException(nameof(stringWriter));
            _ = buffer ?? throw new ArgumentNullException(nameof(buffer));
            int border = buffer.Length - 1;
            stringWriter.WriteLine(buffer[1..border]);
        }
    }
}
