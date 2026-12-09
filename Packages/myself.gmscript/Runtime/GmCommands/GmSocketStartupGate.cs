using System;

namespace GmCommands
{
    // Single process-level switch for the GM MCP socket client.
    // Enabled by the "-gm_mcp" startup argument, or by the gm command "gm_mcp_connect".
    // The editor channel and the runtime channel share this one switch on purpose.
    public static class GmSocketStartupGate
    {
        public const string c_StartupArg = "-gm_mcp";
        private static bool s_Enabled = HasStartupArg();
        public static bool Enabled
        {
            get { return s_Enabled; }
        }
        private static bool HasStartupArg()
        {
            var args = Environment.GetCommandLineArgs();
            if (null == args) {
                return false;
            }
            for (int i = 0; i < args.Length; ++i) {
                if (string.Equals(args[i], c_StartupArg, StringComparison.OrdinalIgnoreCase)) {
                    return true;
                }
            }
            return false;
        }
        public static void Enable()
        {
            s_Enabled = true;
        }
    }
}
