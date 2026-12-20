using System;
using System.IO;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>The files on disk, read at once, as a build callback runs on the editor's main thread.</summary>
    internal sealed class LocalisationFileReader : ILocalisationFileReader
    {
        byte[] ILocalisationFileReader.Read(string path, int maxBytes)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);

            byte[] bytes = new byte[(int)Math.Min(maxBytes, stream.Length)];
            int    read  = 0;

            while (read < bytes.Length)
            {
                int count = stream.Read(bytes, read, bytes.Length - read);

                if (count == 0)
                {
                    break;
                }

                read += count;
            }

            return bytes;
        }
    }
}
