using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Localisation.Manifest;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>
    /// The text of the generated files, read by the runtime's own service, a language and a sheet at a time as each is
    /// first asked for.
    /// </summary>
    internal sealed class GeneratedTexts
    {
        private const char KEY_SEPARATOR = '/';

        private readonly ILocalisationFileReader                  m_Files;
        private readonly Dictionary<string, ILocalisationService> m_Services;
        private readonly HashSet<string>                          m_AskedFor;

        private string[] m_Languages;

        internal GeneratedTexts(ILocalisationFileReader files)
        {
            m_Files     = files;
            m_Services  = new Dictionary<string, ILocalisationService>();
            m_AskedFor  = new HashSet<string>();
            m_Languages = null;
        }

        internal string[] Languages => m_Languages ??= ReadLanguages();

        internal bool TryGet(string key, string language, out string text)
        {
            text = null;

            int slash = key.IndexOf(KEY_SEPARATOR);

            if (slash <= 0 || Array.IndexOf(Languages, language) < 0)
            {
                return false;
            }

            if (!m_Services.TryGetValue(language, out ILocalisationService service))
            {
                service = new StreamingAssetLocalisation(new ReadyAssetLoader(m_Files), language);
                m_Services.Add(language, service);
            }

            string sheet = key.Substring(0, slash);

            if (m_AskedFor.Add($"{language}{KEY_SEPARATOR}{sheet}"))
            {
                Load(service, sheet);
            }

            return service.TryGet(key, out text);
        }

        private string[] ReadLanguages()
        {
            byte[] manifest = m_Files.Read(ManifestLoader.ManifestPath, int.MaxValue);

            return manifest == null ? Array.Empty<string>() : ManifestLoader.Read(manifest).Languages;
        }

        // A sheet pulled and never generated is in no file, so none of its keys are found.
        private static void Load(ILocalisationService service, string sheet)
        {
            try
            {
                // The loader's reads are done before it returns, so this has finished and waits for nothing.
                service.LoadNewLocalisationDataAsync(sheet).GetAwaiter().GetResult();
            }
            catch (KeyNotFoundException)
            {
            }
            catch (FileNotFoundException)
            {
            }
        }
    }
}
