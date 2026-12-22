using System.Runtime.CompilerServices;

namespace MegaCrit.Sts2.Core.Modding
{
    public sealed class ModInitializerAttribute(string method) : Attribute { public string Method => method; }
}
namespace MegaCrit.Sts2.Core.Logging
{
    public static class Log
    {
        public static readonly List<string> Lines = [];
        public static void Info(string s) => Lines.Add("INFO " + s);
        public static void Warn(string s) => Lines.Add("WARN " + s);
        public static void Error(string s) => Lines.Add("ERROR " + s);
    }
}
namespace MegaCrit.Sts2.Core.Runs
{
    public class NetService { public ulong LobbyId; public bool Disconnected; public bool IsConnected => !Disconnected; public string? GetRawLobbyIdentifier() => LobbyId == 0 ? null : LobbyId.ToString(); }
    public class RunManager
    {
        public static readonly RunManager Instance = new();
        public readonly NetService NetService = new();
        public readonly RunState State = new();
        public RunState DebugOnlyGetState() => State;
    }
    // A run of two players, with only what the relic fix reads of them.
    public class RunState
    {
        public int TotalFloor { get; set; } = 1;
        public List<SimulatedPlayer> Players { get; } = [];
        public RunState() { Players.Add(new(this, 1)); Players.Add(new(this, 2)); }
    }
    public class SimulatedPlayer(RunState run, ulong id)
    {
        public ulong NetId => id;
        public RunState RunState => run;
        public RngSet PlayerRng { get; } = new();
    }
    public class RngSet { public Rng Rewards { get; } = new(); }
    public class Rng
    {
        private int _counter;
        public int Counter => _counter;
        public int NextInt(int maxExclusive) { _counter++; return 0; }
    }
}
namespace MegaCrit.Sts2.Core.Rooms
{
    public enum RoomType { Monster, Elite }
    public class CombatRoom
    {
        public RoomType RoomType = RoomType.Elite;
        public object? ParentEventId;
        public int Offered;
        [MethodImpl(MethodImplOptions.NoInlining)]
        private Task OfferRoomEndRewards() { Offered++; return Task.CompletedTask; }
        public Task Offer() => (Task)typeof(CombatRoom)
            .GetMethod("OfferRoomEndRewards", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .Invoke(this, null)!;
    }
}
namespace MegaCrit.Sts2.Core.Multiplayer.Game
{
    public class TreasureRoomRelicSynchronizer { [MethodImpl(MethodImplOptions.NoInlining)] public void BeginRelicPicking() { } }
}
namespace MegaCrit.Sts2.Core.Nodes.CommonUi
{
    public class NProceedButton : Godot.Node;
    public class NHotkeyManager
    {
        // v0.115.0 has no (string, Action) overload any more, which is why the fix exists.
        public void RemoveHotkeyReleasedBinding(string hotkey, Godot.Node owner, Action action) { }
    }
}
