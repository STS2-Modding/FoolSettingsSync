// In the test the patches' "AccessTools" is this class (an alias wins over "using HarmonyLib"). Harmony searches
// every loaded assembly for a type name, which would hand one player another player's copy of a MOD.
global using AccessTools = ScopedAccess;

using System.Reflection;

public static class ScopedAccess
{
    public static Type? TypeByName(string name) => typeof(ScopedAccess).Assembly.GetType(name);

    public static MethodInfo? Method(Type type, string name, Type[]? parameters = null) =>
        HarmonyLib.AccessTools.Method(type, name, parameters);

    public static MethodInfo? Method(string typeColonName)
    {
        var parts = typeColonName.Split(':');
        return TypeByName(parts[0]) is { } type ? HarmonyLib.AccessTools.Method(type, parts[1]) : null;
    }

    public static PropertyInfo? Property(Type type, string name) => HarmonyLib.AccessTools.Property(type, name);

    public static MethodInfo? PropertyGetter(Type type, string name) => HarmonyLib.AccessTools.PropertyGetter(type, name);
}
