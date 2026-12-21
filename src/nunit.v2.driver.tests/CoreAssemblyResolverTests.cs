// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt

using System.IO;
using NUnit.Framework;

namespace NUnit.Engine.Drivers.Tests
{
    /// <summary>
    /// The agent loads the driver from its own directory, by path. The V2 runner
    /// assemblies, which the driver carries beside it, must then be resolved by
    /// name when objects created in the test domain come back to the agent.
    /// </summary>
    public class CoreAssemblyResolverTests
    {
        private static readonly string DRIVER_DIRECTORY =
            Path.GetDirectoryName(typeof(NUnit2DriverFactory).Assembly.Location);

        [TestCase("nunit.core, Version=2.6.4.14350, Culture=neutral, PublicKeyToken=96d09a1eb7f44a77", "nunit.core")]
        [TestCase("nunit.core.interfaces, Version=2.6.4.14350, Culture=neutral, PublicKeyToken=96d09a1eb7f44a77", "nunit.core.interfaces")]
        [TestCase("NUnit.Core", "nunit.core")]
        public void V2RunnerAssembliesAreResolvedFromDriverDirectory(string requestedName, string expectedName)
        {
            var assembly = CoreAssemblyResolver.Resolve(requestedName);

            Assert.That(assembly, Is.Not.Null);
            Assert.That(assembly.GetName().Name, Is.EqualTo(expectedName).IgnoreCase);
            Assert.That(Path.GetDirectoryName(assembly.Location), Is.SamePath(DRIVER_DIRECTORY));
        }

        [TestCase("nunit.framework, Version=2.6.4.14350, Culture=neutral, PublicKeyToken=96d09a1eb7f44a77")]
        [TestCase("nunit.core.extensions")]
        [TestCase("nunit.v2.driver")]
        [TestCase("System.Xml")]
        public void OtherAssembliesAreNotResolved(string requestedName)
        {
            Assert.That(CoreAssemblyResolver.Resolve(requestedName), Is.Null);
        }

        [Test]
        public void CreatingTheFactoryInstallsTheResolver()
        {
            _ = new NUnit2DriverFactory();

            Assert.That(CoreAssemblyResolver.IsInstalled, Is.True);
        }
    }
}
