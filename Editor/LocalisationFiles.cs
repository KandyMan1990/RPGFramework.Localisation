using System;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>The project's localisation files.</summary>
    public sealed class LocalisationFiles : ILocalisationFiles
    {
        Type ILocalisationFiles.MasterType => typeof(LocalisationMaster);
    }
}
