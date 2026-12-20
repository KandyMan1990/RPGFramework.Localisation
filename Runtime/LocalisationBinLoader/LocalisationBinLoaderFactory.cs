#if UNITY_EDITOR
using System.Data;
#endif

namespace RPGFramework.Localisation.LocalisationBinLoader
{
    internal static class LocalisationBinLoaderFactory
    {
        /// <summary>The loader for the manifest's format version; a build checks the manifest names one of these.</summary>
        internal static ILocalisationBinLoader Create(byte version, IStreamingAssetLoader assetLoader)
        {
#if UNITY_EDITOR
            if (!IsRegistered(version))
            {
                throw new VersionNotFoundException($"{nameof(LocalisationBinLoaderFactory)}::{nameof(Create)} Version [{version}] not registered");
            }
#endif

            ILocalisationBinLoader loader = version switch
                                            {
                                                1 => new LocalisationBinLoader_Version01(assetLoader),
                                                _ => new LocalisationBinLoader_Version02(assetLoader)
                                            };

            return loader;
        }

#if UNITY_EDITOR
        internal static bool IsRegistered(byte version)
        {
            return version == 1 || version == 2;
        }
#endif
    }
}