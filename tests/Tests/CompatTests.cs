using System.Reflection;
using System.Text;
using static Installed;

// Do the things this patch reaches for still exist in the game and MOD DLLs installed now? A failure here usually
// means a MOD or the game was updated.
internal static class CompatTests
{
    public static IEnumerable<(string, Action)> Checks()
    {
        yield return ("installed MOD: ClaudeFool settings", () =>
        {
            var settings = Type(Load("ClaudeFool"), "ClaudeFool.Settings");
            foreach (var name in new[] { "GetInt", "GetBool", "SetInt", "SetBool" }) Method(settings, name);
            byte[] bytes = File.ReadAllBytes(Files["ClaudeFool"]);
            foreach (var key in new[] { "fx_tier", "anim_tier", "kill_show", "kill_tarot", "kill_coop" })
                if (bytes.AsSpan().IndexOf(Encoding.Unicode.GetBytes(key)) < 0)
                    throw new Exception($"setting key '{key}' no longer appears in the DLL");
        });
    }
}
