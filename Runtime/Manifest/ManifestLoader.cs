using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RPGFramework.Localisation.Helpers;

namespace RPGFramework.Localisation.Manifest
{
    internal static class ManifestLoader
    {
        internal static string ManifestPath => HelperFunctions.CombinePath(Constants.BasePath, Constants.MANIFEST_FILE);

        /// <summary>The manifest; a missing one throws in the editor, and a player build refuses a project without one.</summary>
        internal static async Task<ManifestData> GetManifestAsync(IStreamingAssetLoader assetLoader)
        {
            string path  = ManifestPath;
            byte[] bytes = await assetLoader.LoadAsync(path);

#if UNITY_EDITOR
            if (bytes == null || bytes.Length == 0)
            {
                throw new FileNotFoundException($"{nameof(ManifestLoader)}::{nameof(GetManifestAsync)} Manifest not found at [{path}]");
            }
#endif

            return Read(bytes);
        }

        /// <summary>The manifest held in <paramref name="bytes" />; a damaged one throws.</summary>
        internal static ManifestData Read(byte[] bytes)
        {
            using MemoryStream stream = new MemoryStream(bytes);
            using BinaryReader reader = new BinaryReader(stream);

            byte localisationVersion = ReadManifestHeader(reader);

            return ReadManifestBody(reader, localisationVersion);
        }

        private static byte ReadManifestHeader(BinaryReader reader)
        {
            byte[] magic = reader.ReadBytes(Constants.LocManMagic.Length);
            if (!magic.SequenceEqual(Constants.LocManMagic))
            {
                throw new InvalidDataException($"{nameof(ManifestLoader)}::{nameof(ReadManifestHeader)} Invalid locman magic");
            }

            byte version = reader.ReadByte();

            return version;
        }

        private static ManifestData ReadManifestBody(BinaryReader reader, byte localisationVersion)
        {
            int    remaining = (int)(reader.BaseStream.Length - reader.BaseStream.Position);
            byte[] data      = reader.ReadBytes(remaining);

            List<string> results = new List<string>();
            int          start   = 0;

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] != 0)
                {
                    continue;
                }

                int length = i - start;

                if (length > 0)
                {
                    string str = Encoding.UTF8.GetString(data, start, length);
                    results.Add(str);
                }

                start = i + 1;
            }

            if (results.Count == 0)
            {
                throw new InvalidDataException($"{nameof(ManifestLoader)}::{nameof(ReadManifestBody)} Manifest declares no languages");
            }

            string[] languages = results.ToArray();

            return new ManifestData(localisationVersion, languages);
        }
    }
}