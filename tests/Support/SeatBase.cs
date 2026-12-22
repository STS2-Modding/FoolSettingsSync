// What every patch's tests can ask one simulated player to do. Only plain types cross the context boundary.
using FakeLobby;
using Godot;
using MegaCrit.Sts2.Core.Runs;

public static partial class Seat
{
    private static Node Root => ((SceneTree)Godot.Engine.GetMainLoop()).Root;

    public static void Setup(ulong me, string userDir)
    {
        Steamworks.SteamUser.Me = me;
        Directory.CreateDirectory(userDir);
        OS.UserDir = userDir;
    }
    public static void EnterLobby() { Lobby.Join(Steamworks.SteamUser.Me); RunManager.Instance.NetService.LobbyId = Lobby.Id; }
    public static void LeaveLobby() { Lobby.Leave(Steamworks.SteamUser.Me); RunManager.Instance.NetService.LobbyId = 0; }

    public static void Disconnect() => RunManager.Instance.NetService.Disconnected = true;
    public static void Floor(int floor) => RunManager.Instance.State.TotalFloor = floor;
    public static string[] Log() => [.. MegaCrit.Sts2.Core.Logging.Log.Lines];
}
