using Godot;

public static partial class Seat
{
    // Fool settings
    public static void StartFool() => FoolSettingsSync.Main.Start();
    public static void TickFool() => Root.Children.OfType<Godot.Timer>().Single(t => t.Name == "FoolSettingsSync").Fire();
    public static bool FoolStopped() => Root.Children.OfType<Godot.Timer>().Single(t => t.Name == "FoolSettingsSync").Stopped;
    public static void Pick(string key, int value) => ClaudeFool.Settings.Values[key] = value;
    public static int Read(string key) => ClaudeFool.Settings.Values.GetValueOrDefault(key);
    public static bool HasFoolBackup() => File.Exists(Path.Combine(OS.UserDir, "claude_fool_share_before.json"));
}
