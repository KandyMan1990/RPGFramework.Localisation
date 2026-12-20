using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Localisation.Editor;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests.Build
{
    internal sealed class WhenAManifestNamesAnotherFormat
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            FakeStreamingAssetLoader files = StreamingAssets.Generated(StreamingAssets.FILE_PER_LANGUAGE, Sheets.Three());

            StreamingAssets.SetVersion(files, StreamingAssets.ManifestFile, 9);

            m_Problems = new List<string>();

            LocalisationFilesCheck.Check(files, m_Problems);
        }

        [Test]
        public void ThenTheVersionIsNamed()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains("format version [9]", m_Problems[0]);
        }
    }
}
