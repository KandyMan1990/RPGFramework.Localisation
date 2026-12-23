using System;
using UnityEngine;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>
    /// The project's localisation files, for another package's tooling that shows them beside the rest of a game's
    /// data. Each member taking a master takes an asset of <see cref="MasterType" />.
    /// </summary>
    public interface ILocalisationFiles
    {
        /// <summary>
        /// The type of the master asset, which holds the spreadsheet's address and its sheets: a tool finds the
        /// project's master, creates one and draws its inspector by this type.
        /// </summary>
        Type MasterType { get; }

        /// <summary>
        /// What stops <see cref="Generate" /> building from the master — nothing pulled on this machine, no format
        /// version; empty when nothing does. The sheets themselves are checked as it builds.
        /// </summary>
        string[] GenerateProblems(ScriptableObject master);

        /// <summary>
        /// Whether the files were generated after the master's last pull on this machine. A machine that has not pulled
        /// cannot tell, so says they were.
        /// </summary>
        bool IsGenerated(ScriptableObject master);

        /// <summary>
        /// Builds the .locbin files, the manifest and the keys classes from the master's last pull, as its Generate
        /// files does, throwing when a sheet is refused.
        /// </summary>
        /// <returns>Whether a keys class was written or deleted, so the editor has a script to compile.</returns>
        bool Generate(ScriptableObject master);

        /// <summary>
        /// For a player build: the .locbin files and the manifest rebuilt from the master's last pull, each written only
        /// where it would change, and the keys classes compared, as a build cannot compile one it writes; throwing when
        /// a sheet is refused. A machine that has not pulled has nothing to build from, and builds the files it has.
        /// </summary>
        /// <returns>What refuses the build: a keys class that would be written or deleted; empty when nothing does.</returns>
        string[] GenerateForBuild(ScriptableObject master);

        /// <summary>The languages the files were last generated in; none in a project that has generated none.</summary>
        string[] Languages { get; }

        /// <summary>
        /// A key's text in a language, as the files were last generated, for tooling that shows or checks it. Each file is
        /// read once, so one of these made afresh sees what has been generated since.
        /// </summary>
        /// <param name="key">The key, <c>Items/Potion</c>.</param>
        /// <param name="language">One of <see cref="Languages" />.</param>
        /// <returns>False where the files do not hold it.</returns>
        bool TryGetText(string key, string language, out string text);
    }
}
