using System;
using NUnit.Framework;
using RPGFramework.Localisation.Tests.Files;

namespace RPGFramework.Localisation.Tests
{
    internal sealed class WhenALoadedSheetIsLoadedAgain
    {
        [Test]
        public void ThenItThrowsNamingTheSheet()
        {
            FakeStreamingAssetLoader assets  = StreamingAssets.Generated(StreamingAssets.FILE_PER_LANGUAGE, Sheets.Three());
            ILocalisationService     service = StreamingAssets.Service(assets, Sheets.ENGLISH);

            StreamingAssets.Run(service.LoadNewLocalisationDataAsync("Generic"));

            InvalidOperationException refused = Assert.Throws<InvalidOperationException>(() => StreamingAssets.Run(service.LoadNewLocalisationDataAsync("Generic")));

            StringAssert.Contains("[Generic]", refused.Message);
        }
    }
}
