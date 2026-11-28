using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Modding;
using ModTerminal;
using ModTerminal.Commands;

namespace HelloHallownest
{
    // In-game commands through ModTerminal (a DebugMod add-on; open it with DebugMod's
    // "Toggle Terminal" bind): `hh <command>` runs the same commands as the dev bridge,
    // e.g. `hh pos`, `hh find here`, `hh clone _Scenery/rocks_FG_114 here`, `hh keep`, `hh help`.
    // Only touched when ModTerminal is loaded, so this mod still works without it.
    internal static class TerminalCommands
    {
        private static bool registered;

        public static void TryRegister(Loggable log)
        {
            if (registered || ModHooks.GetMod("ModTerminal") == null) return;
            try
            {
                Register();
                registered = true;
                log.Log("Terminal: 'hh' command registered in ModTerminal");
            }
            catch (Exception e)
            {
                log.LogWarn("Terminal: could not register with ModTerminal: " + e.Message);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]   // keeps ModTerminal's types out of callers
        private static void Register() =>
            ModTerminalMod.Instance.PrimaryCommandTable.RegisterCommand(new Command("hh", new Func<string[], string>(Hh)));

        [HelpDocumentation("Hello Hallownest dev commands - 'hh help' lists them. 'here' means the Knight's position.")]
        private static string Hh(params string[] args) =>
            args.Length == 0 ? DevCommands.Help
                             : DevCommands.RunText(string.Join(" ", args.Select(x => x.Contains(" ") ? $"\"{x}\"" : x)));
    }
}
