using System.Runtime.CompilerServices;

namespace Godot
{
    public static class GD
    {
        public static readonly List<string> Warnings = [];
        public static void Print(string message) { }
        public static void PushWarning(string message) => Warnings.Add(message);
    }
    public static class OS { public static string UserDir = ""; public static string GetUserDataDir() => UserDir; }
    public class GodotObject { public static bool IsInstanceValid(GodotObject? o) => o is Node { Freed: false }; }
    public class Node : GodotObject
    {
        public static class MethodName { public const string AddChild = "add_child"; }
        public string Name = "";
        public bool Freed;
        private Node? parent;
        public readonly List<Node> Children = [];
        public Node? GetParent() => parent;
        public void AddChild(Node child) { child.parent = this; Children.Add(child); }
        public void CallDeferred(string method, Node argument) => AddChild(argument);
        public void QueueFree() => Freed = true;
    }
    public class Control : Node;
    public class Tween : GodotObject { public bool Killed; public void Kill() => Killed = true; }
    public class Timer : Node
    {
        public double WaitTime;
        public bool Autostart, Stopped;
        public event Action? Timeout;
        public void Stop() => Stopped = true;
        public void Fire() { if (!Stopped) Timeout?.Invoke(); }
    }
    public class SceneTreeTimer : GodotObject { public static class SignalName { public const string Timeout = "timeout"; } }
    public class SceneTree
    {
        public readonly Node Root = new();
        // What happens in the game while something waits for a timer.
        public static Action? WhileWaiting;
        public SceneTreeTimer CreateTimer(double seconds) => new();
        public async Task ToSignal(SceneTreeTimer timer, string signal) { await Task.Delay(10); WhileWaiting?.Invoke(); }
    }
    public static class Engine { private static readonly SceneTree Tree = new(); public static object GetMainLoop() => Tree; }
}
