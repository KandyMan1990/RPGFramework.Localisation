using System;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>
    /// The project's localisation files, for another package's tooling that shows them beside the rest of a game's
    /// data.
    /// </summary>
    public interface ILocalisationFiles
    {
        /// <summary>
        /// The type of the master asset, which holds the spreadsheet's address and its sheets: a tool finds the
        /// project's master, creates one and draws its inspector by this type.
        /// </summary>
        Type MasterType { get; }
    }
}
