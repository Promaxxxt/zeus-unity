using System.Collections.Generic;

namespace Game1
{
    internal static class NatsText
    {
        private static Dictionary<string, string> data = new Dictionary<string, string>();
        internal static string Get(string key, string fallback = "...")
        {
            string value;
            return data.TryGetValue(key, out value) ? value : fallback;
        }
        internal static void Request() { ZeusHonHoanScr.sendAction(19, 0); }
        internal static void Load(Message msg)
        {
            if (msg.reader().readByte() != 1) return;
            int n = msg.reader().readShort();
            if (n < 1 || n > 600) return;
            var next = new Dictionary<string, string>(n);
            for (int i = 0; i < n; i++)
            {
                string k = msg.reader().readUTF();
                next[k] = msg.reader().readUTF();
            }
            if (!next.ContainsKey("cd.3")) return;
            data = next;
        }
    }
}
