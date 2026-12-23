using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>
    /// The files read at once, each a single time, so a task over them is done when it is returned and the editor's main
    /// thread never waits on one.
    /// </summary>
    internal sealed class ReadyAssetLoader : IStreamingAssetLoader
    {
        private readonly ILocalisationFileReader    m_Files;
        private readonly Dictionary<string, byte[]> m_Read;

        internal ReadyAssetLoader(ILocalisationFileReader files)
        {
            m_Files = files;
            m_Read  = new Dictionary<string, byte[]>();
        }

        Task<byte[]> IStreamingAssetLoader.LoadAsync(string path)
        {
            return Task.FromResult(Read(path));
        }

        Task<byte[]> IStreamingAssetLoader.LoadRangeAsync(string path, long offset, int length)
        {
            byte[] bytes = Read(path);

            if (bytes == null)
            {
                return Task.FromResult<byte[]>(null);
            }

            int    start = (int)Math.Min(offset, bytes.Length);
            byte[] range = new byte[Math.Min(length, bytes.Length - start)];

            Array.Copy(bytes, start, range, 0, range.Length);

            return Task.FromResult(range);
        }

        private byte[] Read(string path)
        {
            if (!m_Read.TryGetValue(path, out byte[] bytes))
            {
                bytes = m_Files.Read(path, int.MaxValue);
                m_Read.Add(path, bytes);
            }

            return bytes;
        }
    }
}
