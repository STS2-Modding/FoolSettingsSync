// The shared part of a patch's host test: the runner and a handle on one simulated player.
using System.Reflection;
using System.Runtime.Loader;
using FakeLobby;

static class Runner
{
    private static int failed, passed;
    public static readonly string Work = Path.Combine(Path.GetTempPath(), "PatchTests-" + Guid.NewGuid().ToString("N"));

    // The game's Harmony, copied beside the test; all players share the one copy.
    static Runner() => AssemblyLoadContext.Default.Resolving += (context, name) =>
    {
        string path = Path.Combine(AppContext.BaseDirectory, name.Name + ".dll");
        return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
    };

    public static void Test(string name, Action body)
    {
        try { body(); passed++; Console.WriteLine($"PASS  {name}"); }
        catch (Exception e)
        {
            failed++;
            var cause = e is TargetInvocationException { InnerException: { } inner } ? inner : e;
            Console.WriteLine($"FAIL  {name}\n      {cause.GetType().Name}: {cause.Message}");
        }
    }

    public static void Eq<T>(T actual, T expected, string what)
    {
        string a = Show(actual), b = Show(expected);
        if (a != b) throw new Exception($"{what}: expected {b}, got {a}");
        static string Show(object? o) => o is System.Collections.IEnumerable list and not string
            ? "[" + string.Join(",", list.Cast<object>()) + "]" : o?.ToString() ?? "null";
    }

    // A lobby of three: the host (1) and two guests (2, 3), each with their own copy of the patches.
    public static Player[] Three(string tag)
    {
        Lobby.Reset(1);
        return [.. new ulong[] { 1, 2, 3 }.Select(id => new Player(id, Path.Combine(Work, tag, id.ToString())))];
    }

    public static int Done()
    {
        try { Directory.Delete(Work, true); } catch (IOException) { }
        Console.WriteLine($"\n{passed} passed, {failed} failed");
        return failed == 0 ? 0 : 1;
    }
}

sealed class Player
{
    private readonly Type seat;
    public ulong Id { get; }

    public Player(ulong id, string userDir)
    {
        Id = id;
        var context = new PlayerContext();
        seat = context.LoadFromAssemblyPath(Path.Combine(AppContext.BaseDirectory, "Player.dll")).GetType("Seat", true)!;
        Call("Setup", id, userDir);
    }

    public void Call(string method, params object[] args) => seat.GetMethod(method)!.Invoke(null, args);
    public T Call<T>(string method, params object[] args) => (T)seat.GetMethod(method)!.Invoke(null, args)!;

    // Player.dll is private to each context; FakeLobby and Harmony are shared.
    private sealed class PlayerContext : AssemblyLoadContext
    {
        protected override Assembly? Load(AssemblyName name) => null;
    }
}
