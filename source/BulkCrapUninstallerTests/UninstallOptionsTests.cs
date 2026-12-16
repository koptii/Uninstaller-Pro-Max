using System;
using BCU_console;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UninstallTools.Junk.Confidence;

namespace BulkCrapUninstallerTests
{
    [TestClass]
    public class UninstallOptionsTests
    {
        [TestMethod]
        [DataRow("--dryrun")]
        [DataRow("--dry-run=false")]
        [DataRow("/N=1")]
        [DataRow("/J=-1")]
        [DataRow("/J=0")]
        [DataRow("/J=")]
        [DataRow("/J=Good,Bad")]
        [DataRow("--max=0")]
        [DataRow("--max=-1")]
        [DataRow("--max=2147483648")]
        [DataRow("--max")]
        public void InvalidSwitchStopsUnattendedRun(string argument)
        {
            Assert.ThrowsExactly<ArgumentException>(() => UninstallOptions.Parse(new[] { "/U", argument }));
        }

        [TestMethod]
        public void ConflictingLimitsAreRejected()
        {
            Assert.ThrowsExactly<ArgumentException>(() => UninstallOptions.Parse(new[] { "--max=1", "--MAX=2" }));
            Assert.ThrowsExactly<ArgumentException>(() => UninstallOptions.Parse(new[] { "/J", "/J=Bad" }));
        }

        [TestMethod]
        [DataRow("/n")]
        [DataRow("--DRY-RUN")]
        public void PreviewSupportsCombinedOptions(string preview)
        {
            var options = UninstallOptions.Parse(new[] { "/u", "/Q", "/v", preview, "--Max=3", "/j=good" });
            Assert.IsTrue(options.DryRun && options.Quiet && options.Verbose && options.Unattended);
            Assert.AreEqual(3, options.Maximum);
            Assert.AreEqual(ConfidenceLevel.Good, options.Cleanup);
        }

        [TestMethod]
        public void CleanupRequiresExplicitOptIn()
        {
            Assert.IsNull(UninstallOptions.Parse(Array.Empty<string>()).Cleanup);
            Assert.AreEqual(ConfidenceLevel.VeryGood, UninstallOptions.Parse(new[] { "/J" }).Cleanup);
        }
    }
}
