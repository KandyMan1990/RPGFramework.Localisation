using NUnit.Framework;
using RPGFramework.Localisation.Editor;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests
{
    internal sealed class WhenNoTextHasBeenGenerated
    {
        private GeneratedTexts m_Texts;

        [SetUp]
        public void SetUp()
        {
            m_Texts = new GeneratedTexts(new FakeStreamingAssetLoader());
        }

        [Test]
        public void ThenThereAreNoLanguages()
        {
            Assert.IsEmpty(m_Texts.Languages);
        }

        [Test]
        public void ThenNoKeyIsFound()
        {
            Assert.IsFalse(m_Texts.TryGet("Generic/OK", Sheets.ENGLISH, out string _));
        }
    }
}
