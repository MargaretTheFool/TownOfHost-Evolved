using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
using VentLib;
using VentLib.Logging;
using VentLib.Version;
using Version = VentLib.Version.Version;

namespace TOHEvolved;
[BepInPlugin(Id, "TOHEvolved", VersionAsText)]
[BepInProcess("Among Us.exe")]
[BepInDependency(Vents.Id)]
public class TOHEvolved : BasePlugin, IVersionEmitter
{
    public readonly TOHEvolvedVersion CurrentVersion = new();

    public Version Version() => CurrentVersion;
    private static readonly StandardLogger log = LoggerFactory.GetLogger<StandardLogger>(typeof(TOHEvolved));
    private const string Id = "com.margaretthefool.TOHEvolved";

    public const string MajorVersion = "1";
    public const string MinorVersion = "0";
    public const string PatchVersion = "0";

    public const string VersionAsText = $"{MajorVersion}.{MinorVersion}.{PatchVersion}";

    private static Harmony _harmony = null!;
    public static TOHEvolved Instance = null!;

    public override void Load()
    {
        Instance = this;
        _harmony = new Harmony(Id);

        log.Info($" {Application.version}", "Among Us Version");

        // _harmony.PatchAll();

        log.Info("Welcome to TOH: Evolved!", "Plugin Load");
    }
}