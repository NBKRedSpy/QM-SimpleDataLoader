using MGSC;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace QM_SimpleDataLoader
{
    internal class DataExportProcessor
    {
        public void Export(string exportDirectory, bool archiveData)
        {
            Directory.CreateDirectory(exportDirectory);

            LocalizationExport(exportDirectory, archiveData);
            ConfigDataExport(exportDirectory, archiveData);
        }

        private void LocalizationExport(string exportDirectory, bool archiveData)
        {
            TextAsset textAsset = Resources.Load("localization") as TextAsset;
            string exportFilePath = Path.Combine(exportDirectory, "localization.tsv");

            WriteIfDifferent(exportFilePath, textAsset.text, archiveData);
        }

        private void ConfigDataExport(string exportDirectory, bool archiveData)
        {
            List<string> configFileNames = new List<string>()
            {
                "config_globals",
                "config_difficulty",
                "config_items",
                "config_items_properties",
                "config_crafting",
                "config_items_drops",
                "config_faction_drops",
                "config_units",
                "config_units_drops",
                "config_wounds",
                "config_mercenaries",
                "config_pacts",
                "config_spacesandbox",
                "config_questlines",
                "config_barter",
                "config_magnum",
                "config_events",
                "config_keybinding",
            };

            foreach (string assetName in configFileNames)
            {
                try
                {
                    TextAsset obj = Resources.Load(assetName) as TextAsset;

                    if (obj == null)
                    {
                        throw new NotImplementedException("Failed open " + assetName + " in Resources folder.");
                    }

                    string exportFilePath = Path.Combine(exportDirectory, assetName + ".tsv");
                    string output = obj.text;

                    WriteIfDifferent(exportFilePath, output, archiveData);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"Error processing asset '{assetName}'. {ex.Message}");
                    UnityEngine.Debug.LogException(ex);
                }
            }
        }

        /// <summary>
        /// Writes the file if the data is different from what is already on disk.
        /// If the file exists and has changed, archives the existing file before overwriting it.
        /// </summary>
        private void WriteIfDifferent(string exportFilePath, string output, bool archiveData)
        {
            if (!File.Exists(exportFilePath))
            {
                File.WriteAllText(exportFilePath, output);
                return;
            }

            string existingContent = File.ReadAllText(exportFilePath);
            if (existingContent == output)
            {
                return;
            }

            Plugin.LogWarning($"File '{exportFilePath}' has changed.");

            if (archiveData)
            {
                ArchiveFile(exportFilePath);
            }

            File.WriteAllText(exportFilePath, output);
        }

        private void ArchiveFile(string sourceFilePath)
        {
            string sourceDirectory = Path.GetDirectoryName(sourceFilePath);
            string archiveDirectory = Path.Combine(sourceDirectory, "Archive");
            Directory.CreateDirectory(archiveDirectory);

            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourceFilePath);
            string extension = Path.GetExtension(sourceFilePath);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");

            string archiveFilePath = Path.Combine(
                archiveDirectory,
                fileNameWithoutExtension + "_" + timestamp + extension);

            File.Copy(sourceFilePath, archiveFilePath, false);
        }
    }
}
