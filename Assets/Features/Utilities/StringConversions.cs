using System.Globalization;

namespace CustomExtension
{
    public static class StringConversions
    {
        public static double ToDouble(string val)
        {
            return val.Length == 0 || val == "-" ? 0.0f : double.Parse(val, CultureInfo.InvariantCulture);
        }

        public static float ToFloat(string val)
        {
            return val.Length == 0 || val == "-" ? 0f : float.Parse(val, CultureInfo.InvariantCulture);
        }

        public static int ToInt(string val)
        {
            return val.Length == 0 || val == "-" || string.IsNullOrEmpty(val) ? 0 : int.Parse(val.Split('.')[0], CultureInfo.InvariantCulture);
        }

        public static bool ToBool(string booleanString)
        {
            return booleanString switch
            {
                "TRUE" => true,
                "FALSE" => false,
                "true" => true,
                "false" => false,
                "True" => true,
                "False" => false,
                "1" => true,
                "0" => false,
                _ => false
            };
        }
    }
}