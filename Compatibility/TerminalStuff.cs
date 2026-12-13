using System;
using System.Runtime.CompilerServices;
using TerminalStuff.SpecialStuff;

namespace ghostCodes.Compatibility
{
    internal class TerminalStuff
    {
        internal static void StopShortCuts(bool stop)
        {
            if (!Plugin.instance.TerminalStuff)
                return;

            // darmuhsTerminalStuff 3.10.x has ShortcutBindings in TerminalStuff.SpecialStuff; older versions fail to
            // resolve it, which only disables the shortcut blocking instead of breaking the death note menu.
            try
            {
                SetStopForAnyReason(stop);
            }
            catch (Exception e)
            {
                Plugin.WARNING($"darmuhsTerminalStuff shortcut blocking unavailable (update darmuhsTerminalStuff): {e.GetType().Name}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void SetStopForAnyReason(bool stop)
        {
            ShortcutBindings.stopForAnyReason = stop;
        }
    }
}
