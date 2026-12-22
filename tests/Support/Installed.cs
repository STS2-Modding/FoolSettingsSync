// The game and MOD DLLs installed on this PC, for compatibility checks. Reflection only: nothing in them is run.
using System.Reflection;
using System.Runtime.Loader;

static class Installed
{
    private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static readonly string Game = Env("STS2_GAME", Env("STS2_PATH", @"C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2"));
    private static readonly string Workshop = Env("STS2_WORKSHOP", Path.GetFullPath(Path.Combine(Game, "..", "..", "workshop", "content", "2868840")));
    public static readonly Dictionary<string, string> Files = [];
    private static readonly AssemblyLoadContext context = CreateContext();

    private static string Env(string name, string fallback) => Environment.GetEnvironmentVariable(name) ?? fallback;

    private static AssemblyLoadContext CreateContext()
    {
        var created = new AssemblyLoadContext("compat");
        created.Resolving += (c, name) =>
        {
            string path = Path.Combine(Game, "data_sts2_windows_x86_64", name.Name + ".dll");
            return File.Exists(path) ? c.LoadFromAssemblyPath(path) : null;
        };
        return created;
    }

    public static Assembly Load(string name)
    {
        string path = name == "sts2"
            ? Path.Combine(Game, "data_sts2_windows_x86_64", "sts2.dll")
            : new[] { Path.Combine(Game, "mods"), Workshop }.Where(Directory.Exists)
                .SelectMany(root => Directory.EnumerateFiles(root, name + ".dll", SearchOption.AllDirectories)).FirstOrDefault()
              ?? throw new FileNotFoundException($"{name}.dll is not installed");
        Files[name] = path;
        var assembly = context.LoadFromAssemblyPath(path);
        return assembly;
    }

    public static Type Type(Assembly a, string name) => a.GetType(name) ?? throw new Exception($"type {name} is missing");
    public static MethodInfo Method(Type t, string name) =>
        t.GetMethods(Any).FirstOrDefault(m => m.Name == name) ?? throw new Exception($"{t.Name}.{name} is missing");
    public static void Member(Type t, string name)
    {
        if (t.GetMember(name, Any).Length == 0) throw new Exception($"{t.Name}.{name} is missing");
    }
}
