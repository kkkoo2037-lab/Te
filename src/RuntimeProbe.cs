using System;
using System.IO;
using GTA;
using GTA.UI;

// Minimal, non-invasive test: verifies that the installed V3 API can
// instantiate a script and receive Tick callbacks. It does not bypass
// server restrictions or modify game/network state.
public sealed class RuntimeProbe : Script
{
    private bool _reported;

    public RuntimeProbe()
    {
        Tick += OnTick;
        WriteLog("RuntimeProbe constructed; API reference: ScriptHookVDotNet3");
    }

    private void OnTick(object sender, EventArgs e)
    {
        if (_reported) return;
        _reported = true;
        Screen.ShowSubtitle("V3 Runtime Probe: script started", 5000);
        WriteLog("Tick callback received; script started successfully");
    }

    private static void WriteLog(string message)
    {
        try
        {
            string folder = Path.Combine("scripts", "ThaiMovesProbe");
            Directory.CreateDirectory(folder);
            File.AppendAllText(
                Path.Combine(folder, "runtime-probe.log"),
                DateTime.UtcNow.ToString("O") + " " + message + Environment.NewLine);
        }
        catch
        {
            // Logging is optional; the in-game subtitle is the visible test.
        }
    }
}
