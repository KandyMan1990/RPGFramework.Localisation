using System;
using RPGFramework.Localisation.Editor.LocalisationBinGenerator;
using UnityEngine;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>The project's localisation files.</summary>
    public sealed class LocalisationFiles : ILocalisationFiles
    {
        private readonly GeneratedTexts m_Texts;

        public LocalisationFiles()
        {
            m_Texts = new GeneratedTexts(new LocalisationFileReader());
        }

        Type ILocalisationFiles.MasterType => typeof(LocalisationMaster);

        string[] ILocalisationFiles.GenerateProblems(ScriptableObject master)
        {
            LocalisationMaster localisation = (LocalisationMaster)master;

            if (!Enum.IsDefined(typeof(LocalisationVersion), localisation.Version))
            {
                return new[] { $"{master.name} has no format version: choose one in its inspector" };
            }

            if (!LocalisationWriter.HasPull(localisation))
            {
                return new[] { $"Nothing has been pulled for {master.name} on this machine: Pull it first" };
            }

            return Array.Empty<string>();
        }

        bool ILocalisationFiles.IsGenerated(ScriptableObject master)
        {
            return LocalisationWriter.IsGenerated((LocalisationMaster)master);
        }

        bool ILocalisationFiles.Generate(ScriptableObject master)
        {
            return LocalisationWriter.Generate((LocalisationMaster)master);
        }

        string[] ILocalisationFiles.GenerateForBuild(ScriptableObject master)
        {
            return LocalisationWriter.GenerateForBuild((LocalisationMaster)master);
        }

        string[] ILocalisationFiles.Languages => m_Texts.Languages;

        bool ILocalisationFiles.TryGetText(string key, string language, out string text)
        {
            return m_Texts.TryGet(key, language, out text);
        }
    }
}
