using NUnit.Framework;
using RPGFramework.Localisation.Editor;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests
{
    [TestFixture(StreamingAssets.FILE_PER_SHEET)]
    [TestFixture(StreamingAssets.FILE_PER_LANGUAGE)]
    internal sealed class WhenGeneratedTextIsReadInTheEditor
    {
        private readonly byte m_Version;

        private GeneratedTexts m_Texts;

        public WhenGeneratedTextIsReadInTheEditor(byte version)
        {
            m_Version = version;
        }

        [SetUp]
        public void SetUp()
        {
            m_Texts = new GeneratedTexts(StreamingAssets.Generated(m_Version, Sheets.Three()));
        }

        [Test]
        public void ThenItsLanguagesAreTheFiles()
        {
            CollectionAssert.AreEqual(new[] { Sheets.ENGLISH, Sheets.FRENCH }, m_Texts.Languages);
        }

        [TestCase("TestField/Greeting", Sheets.ENGLISH, "日本語のテキスト")]
        [TestCase("TestField/Greeting", Sheets.FRENCH,  "Salut")]
        [TestCase("Locations/Harbour",  Sheets.ENGLISH, "Harbour Town")]
        public void ThenEachKeyReadsInEachLanguage(string key, string language, string text)
        {
            m_Texts.TryGet(key, language, out string read);

            Assert.AreEqual(text, read);
        }

        [TestCase("Generic/Unknown", Sheets.ENGLISH)]
        [TestCase("Unknown/OK",      Sheets.ENGLISH)]
        [TestCase("Generic",         Sheets.ENGLISH)]
        [TestCase("Generic/OK",      "de-DE")]
        public void ThenWhatTheFilesLackIsNotFound(string key, string language)
        {
            Assert.IsFalse(m_Texts.TryGet(key, language, out string _));
        }
    }
}
