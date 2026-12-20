using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace RPGFramework.Localisation.Editor
{
    /// <summary>
    /// Refuses a player build whose localisation files a player could not read, in a project with a localisation master:
    /// one without ships no text. In a project with RPGFramework.Core it runs after the files are generated for the build.
    /// </summary>
    internal sealed class LocalisationFilesBuildCheck : IPreprocessBuildWithReport
    {
        int IOrderedCallback.callbackOrder => 0;

        void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
        {
            if (AssetDatabase.FindAssets($"t:{nameof(LocalisationMaster)}").Length == 0)
            {
                return;
            }

            List<string> problems = new List<string>();

            LocalisationFilesCheck.Check(new LocalisationFileReader(), problems);

            if (problems.Count > 0)
            {
                throw new BuildFailedException($"A player could not read the localisation files ({problems.Count}):\n  {string.Join("\n  ", problems)}");
            }
        }
    }
}
