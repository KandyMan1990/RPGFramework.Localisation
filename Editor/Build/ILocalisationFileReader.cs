namespace RPGFramework.Localisation.Editor
{
    /// <summary>The files the build checks, read by path, so a test can hold them in memory.</summary>
    internal interface ILocalisationFileReader
    {
        /// <returns>Up to <paramref name="maxBytes" /> of the file at <paramref name="path" />, or null where there is none.</returns>
        byte[] Read(string path, int maxBytes);
    }
}
