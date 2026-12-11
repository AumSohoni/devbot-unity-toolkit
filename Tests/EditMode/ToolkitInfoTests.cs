using DevToolkit;
using NUnit.Framework;

namespace DevToolkit.Tests
{
    public class ToolkitInfoTests
    {
        [Test]
        public void Version_IsReported()
        {
            Assert.That(ToolkitInfo.Version, Is.Not.Empty);
            StringAssert.IsMatch(@"^\d+\.\d+\.\d+$", ToolkitInfo.Version);
        }

        [Test]
        public void AssemblyName_MatchesAsmdef()
        {
            Assert.That(ToolkitInfo.AssemblyName, Is.EqualTo("DevToolkit.Runtime"));
        }
    }
}
