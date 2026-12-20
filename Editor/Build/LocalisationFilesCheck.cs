using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Localisation.Helpers;
using RPGFramework.Localisation.LocalisationBinLoader;
using RPGFramework.Localisation.Manifest;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>
    /// Whether the text a player build ships can be read, which a player no longer checks: the manifest there, in a
    /// format version this package reads, and a file per language, or its neutral's, in that version.
    /// </summary>
    internal static class LocalisationFilesCheck
    {
        // A header is the magic, the version and the language: a byte of length and at most 255 of name.
        private const int HEADER_BYTES = 262;

        /// <summary>Adds a line to <paramref name="problems" /> for each file a player could not read.</summary>
        internal static void Check(ILocalisationFileReader files, List<string> problems)
        {
            string path  = ManifestLoader.ManifestPath;
            byte[] bytes = files.Read(path, int.MaxValue);

            if (bytes == null || bytes.Length == 0)
            {
                problems.Add($"There is no localisation manifest at [{path}]. Generate the files from the localisation master");

                return;
            }

            ManifestData manifest;

            try
            {
                manifest = ManifestLoader.Read(bytes);
            }
            catch (Exception exception)
            {
                problems.Add($"The localisation manifest at [{path}] cannot be read: {exception.Message}");

                return;
            }

            if (!LocalisationBinLoaderFactory.IsRegistered(manifest.Version))
            {
                problems.Add($"The localisation manifest names format version [{manifest.Version}], which this package cannot read. Generate the files again");

                return;
            }

            // A file per sheet is named by the sheets a game loads, which the manifest does not list.
            if (manifest.Version == 1)
            {
                return;
            }

            for (int i = 0; i < manifest.Languages.Length; i++)
            {
                CheckLanguage(files, manifest.Languages[i], manifest.Version, problems);
            }
        }

        private static void CheckLanguage(ILocalisationFileReader files, string language, byte version, List<string> problems)
        {
            string neutral = HelperFunctions.GetNeutralLanguage(language);
            string path    = LocalisationBinFileLoader.GetPath(language, null, version);
            byte[] header  = files.Read(path, HEADER_BYTES);

            if (header == null && neutral != language)
            {
                path   = LocalisationBinFileLoader.GetPath(neutral, null, version);
                header = files.Read(path, HEADER_BYTES);
            }

            if (header == null)
            {
                problems.Add($"Language [{language}] has no .locbin, nor has [{neutral}]. Generate the files from the localisation master");

                return;
            }

            try
            {
                using MemoryStream stream = new MemoryStream(header);
                using BinaryReader reader = new BinaryReader(stream);

                LocalisationBinReader.ValidateHeader(reader, language, neutral, version);
            }
            catch (Exception exception)
            {
                problems.Add($"[{path}] cannot be read as format version [{version}]: {exception.Message}");
            }
        }
    }
}
