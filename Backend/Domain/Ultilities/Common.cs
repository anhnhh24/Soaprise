namespace Application.Ultilities
{
    public static class Common
    {
        public static string FormatPrice(decimal price)
        {
            var intValue = (int)price;
            var str = intValue.ToString();
            if (str.Length <= 3) return str;
            return str.Insert(str.Length - 3, ".");
        }
        public static string ComputeChecksum(string input)
        {
            int sum = 0;
            foreach (var ch in input)
                sum = (sum + ch) % 10000;

            int mod = sum % 97;
            return ToBase36(mod, 2);
        }
        public static string ToBase36(int value, int width)
        {
            const string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var chars = new char[width];
            for (int i = width - 1; i >= 0; i--)
            {
                chars[i] = digits[value % 36];
                value /= 36;
            }
            return new string(chars);
        }

        public static string RandomAlphaNum(int length)
        {
            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var rnd = Random.Shared;
            char[] buff = new char[length];
            for (int i = 0; i < length; i++)
                buff[i] = chars[rnd.Next(chars.Length)];
            return new string(buff);
        }

        public static string GenerateOrderNumber(DateTime utcNow)
        {
            var suffix = (utcNow.Ticks % 100000).ToString("D5");
            return $"ORD-{utcNow:yyyyMMdd}-{suffix}";
        }

    }
}
