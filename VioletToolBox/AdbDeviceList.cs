using System;
using System.Collections.Generic;

namespace WpfApp1
{
    internal static class AdbDeviceList
    {
        // adb devices 的状态列决定连接类型。离线、未授权和 sideload 均不提供常规 shell。
        public static Dictionary<string, string> Parse(string output)
        {
            var devices = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var line in output.Split('\n'))
            {
                int tab = line.IndexOf('\t');
                if (tab <= 0) continue;

                string serial = line.Substring(0, tab).Trim();
                string state = line.Substring(tab + 1).Trim();
                if (serial.Length > 0 && (state == "device" || state == "recovery"))
                {
                    devices[serial] = state;
                }
            }
            return devices;
        }
    }
}
