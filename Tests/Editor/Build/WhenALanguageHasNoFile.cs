using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Localisation.Editor;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests.Build
{
    internal sealed class WhenALanguageHasNoFile
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            FakeStreamingAssetLoader files = StreamingAssets.Generated(StreamingAssets.FILE_PER_LANGUAGE, Sheets.Three());

            files.Remove(StreamingAssets.LanguageFile(Sheets.FRENCH));

            m_Problems = new List<string>();

            LocalisationFilesCheck.Check(files, m_Problems);
        }

        [Test]
        public void ThenTheLanguageIsNamed()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains($"[{Sheets.FRENCH}]", m_Problems[0]);
        }
    }
}
