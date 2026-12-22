namespace ClaudeFool
{
    public static class Settings
    {
        public static readonly Dictionary<string, int> Values = [];
        public static int GetInt(string key) => Values.GetValueOrDefault(key);
        public static bool GetBool(string key) => Values.GetValueOrDefault(key) != 0;
        public static void SetInt(string key, int value) => Values[key] = value;
        public static void SetBool(string key, bool value) => Values[key] = value ? 1 : 0;
    }
}
