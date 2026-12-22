using static Runner;

// ---------------- FoolSettingsSync ----------------
string[] keys = ["fx_tier", "anim_tier", "kill_show", "kill_tarot", "kill_coop"];
void Give(Player p, params int[] values) { for (int i = 0; i < keys.Length; i++) p.Call("Pick", keys[i], values[i]); }
int[] Of(Player p) => [.. keys.Select(k => p.Call<int>("Read", k))];
void Ticks(IEnumerable<Player> players, int rounds = 4)
{
    for (int i = 0; i < rounds; i++) foreach (var p in players) p.Call("TickFool");
}
Player[] FoolLobby(string tag, params int[] order)
{
    var p = Three(tag);
    Give(p[0], 2, 1, 1, 0, 0);
    Give(p[1], 0, 0, 0, 1, 0);
    Give(p[2], 1, 2, 1, 1, 0);
    foreach (var player in p) player.Call("StartFool");
    foreach (int i in order.Length > 0 ? order : [0, 1, 2]) { p[i].Call("EnterLobby"); p[i].Call("TickFool"); }
    Ticks(p);
    foreach (var player in p) Eq(player.Call<bool>("FoolStopped"), false, "the sync timer is still running");
    return p;
}

Test("fool: two guests take the host's settings, with teammates' kill movies on", () =>
{
    var p = FoolLobby("join");
    foreach (var player in p) Eq(Of(player), [2, 1, 1, 0, 1], $"settings of player {player.Id}");
});
Test("fool: a guest who is seen before the host has published still ends up with the host's settings", () =>
{
    var p = FoolLobby("guest-first", 1, 2, 0);
    foreach (var player in p) Eq(Of(player), [2, 1, 1, 0, 1], $"settings of player {player.Id}");
});
Test("fool: a change by one guest reaches both others", () =>
{
    var p = FoolLobby("change");
    p[2].Call("Pick", "fx_tier", 0);
    Ticks(p);
    foreach (var player in p) Eq(player.Call<int>("Read", "fx_tier"), 0, $"fx_tier of player {player.Id}");
});
Test("fool: two players changing the same setting at once converge on one value", () =>
{
    var p = FoolLobby("race");
    p[1].Call("Pick", "anim_tier", 0);
    p[2].Call("Pick", "anim_tier", 2);
    Ticks(p);
    int[] seen = [.. p.Select(player => player.Call<int>("Read", "anim_tier"))];
    Eq(seen.Distinct().Count(), 1, $"distinct values ({string.Join(",", seen)})");
});
Test("fool: two players changing different settings at once keeps both changes", () =>
{
    var p = FoolLobby("both");
    p[0].Call("Pick", "fx_tier", 0);
    p[2].Call("Pick", "kill_tarot", 1);
    Ticks(p);
    foreach (var player in p) Eq(Of(player), [0, 1, 1, 1, 1], $"settings of player {player.Id}");
});
Test("fool: the third player joining later gets the current values, not the starting ones", () =>
{
    var p = Three("late");
    Give(p[0], 2, 1, 1, 0, 0);
    Give(p[2], 0, 0, 0, 0, 0);
    foreach (var player in p) player.Call("StartFool");
    p[0].Call("EnterLobby"); p[1].Call("EnterLobby");
    Ticks(p[..2]);
    p[1].Call("Pick", "fx_tier", 1);
    Ticks(p[..2]);
    p[2].Call("EnterLobby");
    Ticks(p);
    foreach (var player in p) Eq(player.Call<int>("Read", "fx_tier"), 1, $"fx_tier of player {player.Id}");
});
Test("fool: leaving puts each player's own settings back, and the others keep sharing", () =>
{
    var p = FoolLobby("leave");
    p[2].Call("LeaveLobby");
    Ticks(p);
    Eq(Of(p[2]), [1, 2, 1, 1, 0], "guest 3's own settings");
    Eq(p[2].Call<bool>("HasFoolBackup"), false, "backup removed");
    p[1].Call("Pick", "fx_tier", 0);
    Ticks(p);
    Eq(p[0].Call<int>("Read", "fx_tier"), 0, "host still follows guest 2");
    Eq(p[2].Call<int>("Read", "fx_tier"), 1, "the player who left is not touched");
});
Test("fool: a backup left by a crash is restored outside a lobby", () =>
{
    string dir = Path.Combine(Work, "crash", "2");
    Directory.CreateDirectory(dir);
    File.WriteAllText(Path.Combine(dir, "claude_fool_share_before.json"), """{"fx_tier":1,"kill_show":0,"other":9}""");
    var p = new Player(2, dir);
    Give(p, 2, 2, 1, 1, 1);
    p.Call("StartFool");
    p.Call("TickFool");
    Eq(Of(p), [1, 2, 0, 1, 1], "restored values");
    Eq(p.Call<bool>("HasFoolBackup"), false, "backup removed");
});

// ---------------- the installed game and MODs ----------------
foreach (var (name, check) in CompatTests.Checks()) Test(name, check);

return Done();
