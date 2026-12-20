using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Localisation.Editor;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests.Build
{
    internal sealed class WhenTheLocalisationFilesAreComplete
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            FakeStreamingAssetLoader files = StreamingAssets.Generated(StreamingAssets.FILE_PER_LANGUAGE, Sheets.Three());

            m_Problems = new List<string>();

            LocalisationFilesCheck.Check(files, m_Problems);
        }

        [Test]
        public void ThenNothingIsReported()
        {
            CollectionAssert.IsEmpty(m_Problems);
        }
    }
}
