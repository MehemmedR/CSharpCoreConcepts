namespace Task6
{
    public static class Helper
    {
        public static bool IsOdd(this int value) => (value & 1) == 1;

        public static bool IsEven(this int value) => (value & 1) == 0;

        public static bool HasDigit(this string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            foreach (char c in value)
                if (c >= '0' && c <= '9')
                    return true;
            return false;
        }

        public static bool CheckPassword(this string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 8)
                return false;

            bool hasUpper = false, hasLower = false, hasDigit = false;

            foreach (char c in value)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;

                if (hasUpper && hasLower && hasDigit)
                    return true;
            }
            return false;
        }

        public static string Capitalize(this string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            if (value.Length == 1) return char.ToUpper(value[0]).ToString();
            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }

        public static string Substring(this string value, int startIndex)
        {
            if (value == null || startIndex < 0 || startIndex > value.Length)
                throw new ArgumentOutOfRangeException();
            int length = value.Length - startIndex;
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
                result[i] = value[startIndex + i];
            return new string(result);
        }

        public static string Substring(this string value, int startIndex, int length)
        {
            if (value == null || startIndex < 0 || length < 0 || startIndex + length > value.Length)
                throw new ArgumentOutOfRangeException();
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
                result[i] = value[startIndex + i];
            return new string(result);
        }

        public static bool Contains(this string source, string value)
        {
            if (source == null || value == null)
                throw new ArgumentNullException();
            if (value.Length == 0) return true;
            if (value.Length > source.Length) return false;

            for (int i = 0; i <= source.Length - value.Length; i++)
            {
                int j;
                for (j = 0; j < value.Length; j++)
                    if (source[i + j] != value[j])
                        break;
                if (j == value.Length)
                    return true;
            }
            return false;
        }

        public static bool Contains(this string source, char value)
        {
            if (source == null)
                throw new ArgumentNullException();
            foreach (char c in source)
                if (c == value)
                    return true;
            return false;
        }
    }
}
