using NUnit.Framework;

namespace GoF2Remake.Tests
{
    public class HdrOutputTests
    {
        [Test]
        public void OutputChangesAfterStartupAreReappliedOnce()
        {
            var output = new Bootstrap.HdrOutputTracker();

            Assert.IsTrue(output.Changed(false, false, false), "display is not ready at startup");
            Assert.IsFalse(output.Changed(true, true, true), "wait for the mode change to finish");
            Assert.IsTrue(output.Changed(true, true, false), "apply the saved setting when HDR becomes available");
            Assert.IsFalse(output.Changed(true, true, false), "do not repeatedly request a failed switch");
            Assert.IsTrue(output.Changed(true, false, false), "notice that HDR was turned off");
            Assert.IsTrue(output.Changed(true, true, false), "reapply the setting if the system turns HDR back on");
        }

        [Test]
        public void PendingModeChangesDoNotHideTheSettledOutput()
        {
            var output = new Bootstrap.HdrOutputTracker();

            Assert.IsTrue(output.Changed(true, false, false));
            Assert.IsFalse(output.Changed(true, true, true));
            Assert.IsTrue(output.Changed(true, true, false));
            Assert.IsFalse(output.Changed(true, true, false));
            Assert.IsTrue(output.Changed(false, false, false));
            Assert.IsTrue(output.Changed(true, true, false));
        }
    }
}
