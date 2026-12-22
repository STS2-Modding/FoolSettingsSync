using System.Text.Json;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Runs;
using Steamworks;

namespace FoolSettingsSync;

// How much the Fool skin MOD shows (its effect levels and kill movie) is the same for the whole lobby, and follows
// whoever changed it last. It starts from the host's settings with teammates' kill movies turned on. Each player's
// own settings are put back when they leave.
[ModInitializer(nameof(Start))]
public static class Main
{
    private const string Key = "fool_settings";
    private static readonly string[] Numbers = ["fx_tier", "anim_tier"];
    private static readonly string[] Switches = ["kill_show", "kill_tarot", "kill_coop"];

    internal sealed record Change(int V, long T);

    private static Type? settings;
    private static ulong lobby;
    private static long clock;
    private static readonly Dictionary<string, Change> mine = [];
    private static Dictionary<string, int> seen = [];

    private static string BackupFile => Path.Combine(OS.GetUserDataDir(), "claude_fool_share_before.json");

    public static void Start()
    {
        var timer = new Godot.Timer { Name = "FoolSettingsSync", WaitTime = 0.5, Autostart = true };
        timer.Timeout += () =>
        {
            try
            {
                settings ??= AccessTools.TypeByName("ClaudeFool.Settings");
                if (settings != null) Tick();
            }
            catch (Exception error) { GD.PushWarning($"[FoolSettingsSync] {error}"); timer.Stop(); }
        };
        ((SceneTree)Engine.GetMainLoop()).Root.CallDeferred(Node.MethodName.AddChild, timer);
    }

    private static int Get(string key) => Numbers.Contains(key)
        ? (int)AccessTools.Method(settings, "GetInt").Invoke(null, [key])!
        : (bool)AccessTools.Method(settings, "GetBool").Invoke(null, [key])! ? 1 : 0;

    private static void Set(string key, int value)
    {
        if (Numbers.Contains(key)) AccessTools.Method(settings, "SetInt").Invoke(null, [key, value]);
        else AccessTools.Method(settings, "SetBool").Invoke(null, [key, value != 0]);
    }

    private static Dictionary<string, int> All() => Numbers.Concat(Switches).ToDictionary(key => key, Get);

    private static void Tick()
    {
        // The game keeps its connection object after a session ends, so the lobby only counts while still connected:
        // otherwise a guest would keep the lobby's settings until the next start.
        ulong current = RunManager.Instance?.NetService is { IsConnected: true } net &&
                        ulong.TryParse(net.GetRawLobbyIdentifier(), out ulong raw) ? raw : 0;
        if (current != lobby)
        {
            lobby = 0;
            mine.Clear();
            clock = 0;
        }
        if (current == 0)
        {
            Restore(); // also after a crash or a quit inside a lobby
            return;
        }
        var id = new CSteamID(current);
        var me = SteamUser.GetSteamID();
        bool host = SteamMatchmaking.GetLobbyOwner(id) == me;
        if (lobby == 0)
        {
            lobby = current;
            if (!File.Exists(BackupFile))
            {
                File.WriteAllText(BackupFile, JsonSerializer.Serialize(All()));
            }
            if (host)
            {
                Set("kill_coop", 1);
                clock = 1;
                foreach (var (key, value) in All()) mine[key] = new Change(value, clock);
                Publish(id);
            }
            seen = All();
        }

        var changes = new List<(ulong Player, Dictionary<string, Change> Rows)>();
        for (int i = 0; i < SteamMatchmaking.GetNumLobbyMembers(id); i++)
        {
            var member = SteamMatchmaking.GetLobbyMemberByIndex(id, i);
            string data = member == me ? JsonSerializer.Serialize(mine) : SteamMatchmaking.GetLobbyMemberData(id, member, Key);
            if (data.Length is 0 or > 2000) continue;
            var rows = JsonSerializer.Deserialize<Dictionary<string, Change>>(data) ?? [];
            changes.Add((member.m_SteamID, rows));
            clock = Math.Max(clock, rows.Values.Select(change => change.T).DefaultIfEmpty().Max());
        }

        // What differs from the last look was changed here, by this player.
        var picked = All().Where(row => seen.GetValueOrDefault(row.Key, row.Value) != row.Value).ToArray();
        if (picked.Length > 0)
        {
            clock++;
            foreach (var (key, value) in picked) mine[key] = new Change(value, clock);
            Publish(id);
        }
        else
        {
            foreach (var group in changes.SelectMany(member => member.Rows.Select(row => (row.Key, row.Value, member.Player)))
                         .GroupBy(row => row.Key))
            {
                if (!Numbers.Contains(group.Key) && !Switches.Contains(group.Key)) continue;
                var newest = group.OrderByDescending(row => row.Value.T).ThenByDescending(row => row.Player).First();
                if (Get(group.Key) != newest.Value.V) Set(group.Key, newest.Value.V);
            }
        }
        seen = All();
    }

    private static void Publish(CSteamID id) => SteamMatchmaking.SetLobbyMemberData(id, Key, JsonSerializer.Serialize(mine));

    private static void Restore()
    {
        if (!File.Exists(BackupFile)) return;
        foreach (var (key, value) in JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(BackupFile)) ?? [])
            if ((Numbers.Contains(key) || Switches.Contains(key)) && Get(key) != value) Set(key, value);
        File.Delete(BackupFile);
    }
}
