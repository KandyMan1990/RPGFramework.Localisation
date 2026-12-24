using NUnit.Framework;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests
{
    internal sealed class WhenASheetIsLoaded
    {
        private ILocalisationService m_Service;

        [SetUp]
        public void SetUp()
        {
            m_Service = StreamingAssets.Service(StreamingAssets.Generated(StreamingAssets.FILE_PER_LANGUAGE, Sheets.Three()), Sheets.ENGLISH);

            StreamingAssets.Run(m_Service.LoadNewLocalisationDataAsync("Generic"));
        }

        [Test]
        public void ThenItIsSaidToBeLoaded()
        {
            Assert.IsTrue(m_Service.IsLoaded("Generic"));
        }

        [Test]
        public void ThenASheetNotLoadedIsNotSaidToBe()
        {
            Assert.IsFalse(m_Service.IsLoaded("Another"));
        }

        [Test]
        public void ThenItIsNotSaidToBeOnceUnloaded()
        {
            m_Service.UnloadLocalisationData("Generic");

            Assert.IsFalse(m_Service.IsLoaded("Generic"));
        }
    }
}
