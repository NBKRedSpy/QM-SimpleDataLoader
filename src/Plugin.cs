using HarmonyLib;
using MGSC;
using SimpleDataLoader_Bootstrap;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace QM_SimpleDataLoader
{
    public class Plugin : BootstrapMod
    {
        public static ConfigDirectories ConfigDirectories = new ConfigDirectories();

        public static string ModAssemblyName => Assembly.GetExecutingAssembly().GetName().Name;

        /// <summary>
        /// The directory that the files will be imported from
        /// </summary>
        public static string ImportDir => Path.Combine(ConfigDirectories.ModPersistenceFolder, "Import");

        /// <summary>
        /// The directory that the game's config data exported to
        /// </summary>
        public static string ExportDir => Path.Combine(ConfigDirectories.ModPersistenceFolder, "Export");

        public static ModConfig Config { get; private set; }


        public Plugin(HookEvents hookEvents, bool isBeta) : base(hookEvents, isBeta)
        {
            hookEvents.BeforeBootstrap += BeforeBootstrap;
            hookEvents.ResourcesLoad += ResourcesLoad;
        }


        /// <summary>
        /// Loads any files from the import directory using the game's built in hook.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private UnityEngine.Object ResourcesLoad(string path)
        {
            string importFileName = Path.Combine(Plugin.ImportDir, path + ".tsv");

            string resourceText;

            if (File.Exists(importFileName))
            {
                Plugin.Log($"Importing config file: {importFileName}");
                resourceText = File.ReadAllText(importFileName);
                return new TextAsset(resourceText);
            }

            return null;
        }

        public void BeforeBootstrap(IModContext context)
        {
            Directory.CreateDirectory(ConfigDirectories.AllModsConfigFolder);
            ConfigDirectories.UpgradeModDirectory();
            Directory.CreateDirectory(ConfigDirectories.ModPersistenceFolder);


            Directory.CreateDirectory(ImportDir);
            Directory.CreateDirectory(ExportDir);

            Config = ModConfig.LoadConfig(ConfigDirectories.ConfigPath);

            new Harmony("NBKRedSpy_" + ModAssemblyName).PatchAll();
        }

        public static void LogWarning(string message)
        {
            Debug.LogWarning($"[{ModAssemblyName}] {message} ");
        }

        public static void Log(string message)
        {
            Debug.Log($"[{ModAssemblyName}] {message} ");
        }

        public static void LogError(string message)
        {
            Debug.LogError($"[{ModAssemblyName}] {message} ");
        }

        public static void LogError(Exception exception, string message = "")
        {
            Debug.LogError($"[{ModAssemblyName}] Error: {message}");
            Debug.LogException(exception);
        }

        /// <summary>
        /// The list of the config files that are supported.
        /// </summary>
        public static List<string> ConfigFileNames { get; set; } = new List<string>()
            {
                "config_difficulty",
                "config_globals",
                "config_items",
                "config_items_properties",
                "config_items_drops",
                "config_units",
                "config_units_drops",
                "config_wounds",
                "config_mercenaries",
                "config_spacesandbox",
                "config_barter",
                "config_magnum",
            };
    }
}
