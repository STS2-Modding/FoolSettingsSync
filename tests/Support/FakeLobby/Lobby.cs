namespace FakeLobby;

// The one thing all simulated players share: what a Steam lobby stores. Loaded once, in the default context.
public static class Lobby
{
    public const ulong Id = 100;
    public static ulong Owner;
    public static readonly List<ulong> Members = [];
    private static readonly Dictionary<(ulong Member, string Key), string> Data = [];
    public static int LongestValue;

    public static void Reset(ulong owner)
    {
        Members.Clear();
        Data.Clear();
        LongestValue = 0;
        Owner = owner;
        Members.Add(owner);
    }

    public static void Join(ulong member) { if (!Members.Contains(member)) Members.Add(member); }

    public static void Leave(ulong member)
    {
        Members.Remove(member);
        foreach (var key in Data.Keys.Where(k => k.Member == member).ToArray()) Data.Remove(key);
    }

    public static void Set(ulong member, string key, string value)
    {
        LongestValue = Math.Max(LongestValue, value.Length);
        Data[(member, key)] = value;
    }

    public static string Get(ulong member, string key) => Data.GetValueOrDefault((member, key), "");
}
