namespace Steamworks
{
    using FakeLobby;
    public struct CSteamID(ulong id)
    {
        public ulong m_SteamID = id;
        public static bool operator ==(CSteamID a, CSteamID b) => a.m_SteamID == b.m_SteamID;
        public static bool operator !=(CSteamID a, CSteamID b) => a.m_SteamID != b.m_SteamID;
        public override readonly bool Equals(object? other) => other is CSteamID id2 && id2.m_SteamID == m_SteamID;
        public override readonly int GetHashCode() => m_SteamID.GetHashCode();
    }
    public static class SteamUser { public static ulong Me; public static CSteamID GetSteamID() => new(Me); }
    public static class SteamMatchmaking
    {
        public static CSteamID GetLobbyOwner(CSteamID lobby) => new(Lobby.Owner);
        public static int GetNumLobbyMembers(CSteamID lobby) => Lobby.Members.Count;
        public static CSteamID GetLobbyMemberByIndex(CSteamID lobby, int i) => new(Lobby.Members[i]);
        public static string GetLobbyMemberData(CSteamID lobby, CSteamID member, string key) => Lobby.Get(member.m_SteamID, key);
        public static void SetLobbyMemberData(CSteamID lobby, string key, string value) => Lobby.Set(SteamUser.Me, key, value);
    }
}
