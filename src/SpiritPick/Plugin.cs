using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SpiritPick;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.SpiritPick";
    public const string Name = "SpiritPick";
    public const string Version = "1.0.0";

    internal static ManualLogSource Log;
    internal static ConfigEntry<string> ModeEntry;

    private static readonly string[] Modes = { "Fill", "Random", "Bear", "Moose", "Wolf", "Boar" };

    private Harmony _harmony;
    private DateTime _configWrite;
    private float _nextPoll;
    private string _lastMode;

    /// <summary>Current mode; unknown values count as Fill.</summary>
    internal static string Mode => Normalize(ModeEntry?.Value, false);

    private static string Normalize(string value, bool warn)
    {
        foreach (string m in Modes)
            if (m == value)
                return m;
        if (warn)
            Log.LogWarning($"Unknown Mode '{value}', using Fill");
        return "Fill";
    }

    private void Awake()
    {
        Log = Logger;
        ModeEntry = Config.Bind("General", "Mode", "Fill",
            new ConfigDescription("Which animal the Spirit Caller staff summons.",
                new AcceptableValueList<string>(Modes)));
        Config.SaveOnConfigSet = false;
        _configWrite = WriteTime();
        _lastMode = Normalize(ModeEntry.Value, true);
        _harmony = new Harmony(Guid);
        _harmony.PatchAll();
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    private DateTime WriteTime()
    {
        string path = Config.ConfigFilePath;
        return File.Exists(path) ? File.GetLastWriteTimeUtc(path) : default;
    }

    private void Update()
    {
        if (Time.unscaledTime < _nextPoll)
            return;
        _nextPoll = Time.unscaledTime + 0.5f;

        DateTime write = WriteTime();
        if (write == _configWrite)
            return;
        _configWrite = write;
        Config.Reload();

        string mode = Normalize(ModeEntry.Value, true);
        if (mode == _lastMode)
            return;
        _lastMode = mode;
        Log.LogInfo($"Mode changed to {mode}");
        if (Player.m_localPlayer != null && MessageHud.instance != null)
            MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, "Espíritus: " + Label(mode));
    }

    private static string Label(string mode)
    {
        switch (mode)
        {
            case "Fill": return "Rellenar";
            case "Bear": return "Oso";
            case "Moose": return "Alce";
            case "Wolf": return "Lobo";
            case "Boar": return "Jabalí";
            default: return "Aleatorio";
        }
    }
}
