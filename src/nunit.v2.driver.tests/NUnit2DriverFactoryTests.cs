// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt

using System;
using System.Reflection;
using NUnit.Engine.Extensibility;
using NUnit.Framework;

namespace NUnit.Engine.Drivers.Tests
{
    public class NUnit2DriverFactoryTests
    {
        private static readonly string V2_TEST_PATH =
            System.IO.Path.Combine(TestContext.CurrentContext.TestDirectory, "v2-tests");

        private NUnit2DriverFactory _factory;

        [SetUp]
        public void CreateFactory()
        {
            _factory = new NUnit2DriverFactory();
        }

        [Test]
        public void FactoryIsAnExtension()
        {
            Assert.That(typeof(NUnit2DriverFactory).GetCustomAttributes(typeof(NUnit.Extensibility.ExtensionAttribute), false),
                Has.Length.EqualTo(1));
        }

        [Test]
        public void DriverIsNotAnExtension()
        {
            Assert.That(typeof(NUnit2FrameworkDriver).GetCustomAttributes(typeof(NUnit.Extensibility.ExtensionAttribute), false),
                Is.Empty);
        }

        [Test]
        public void FactoryImplementsIDriverFactory()
        {
            Assert.That(_factory, Is.InstanceOf<IDriverFactory>());
        }

        [TestCase("nunit.framework", "2.0.0.0", ExpectedResult = true)]
        [TestCase("nunit.framework", "2.6.4.0", ExpectedResult = true)]
        [TestCase("nunit.framework", "3.0.0.0", ExpectedResult = false)]
        [TestCase("nunit.framework", "4.6.1.0", ExpectedResult = false)]
        [TestCase("NUnit.Framework", "2.6.4.0", ExpectedResult = true)]
        [TestCase("nunitlite", "1.0.0.0", ExpectedResult = true)]
        [TestCase("nunitlite", "3.0.0.0", ExpectedResult = false)]
        [TestCase("xunit.core", "2.0.0.0", ExpectedResult = false)]
        public bool IsSupportedTestFramework(string name, string version)
        {
            return _factory.IsSupportedTestFramework(new AssemblyName(name) { Version = new Version(version) });
        }

        [Test]
        public void GetDriverReturnsV2DriverWithGivenId()
        {
            var domain = AppDomain.CreateDomain("factory-test", null, V2_TEST_PATH, null, false);
            try
            {
                var driver = _factory.GetDriver(domain, "42", V2Framework);

                Assert.That(driver, Is.InstanceOf<NUnit2FrameworkDriver>());
                Assert.That(driver.ID, Is.EqualTo("42"));
            }
            finally
            {
                AppDomain.Unload(domain);
            }
        }

        [Test]
        public void GetDriverRejectsUnsupportedFramework()
        {
            var nunit3 = new AssemblyName("nunit.framework") { Version = new Version(3, 14, 0, 0) };

            Assert.That(() => _factory.GetDriver(AppDomain.CurrentDomain, "1", nunit3), Throws.ArgumentException);
        }

        [Test]
        public void GetDriverWithoutDomainIsNotSupported()
        {
            // V2 tests run only under .NET Framework, where the agent always passes a domain
            Assert.That(() => _factory.GetDriver("1", V2Framework), Throws.TypeOf<NotSupportedException>());
        }

        private static AssemblyName V2Framework =>
            new AssemblyName("nunit.framework") { Version = new Version(2, 6, 4, 0) };
    }
}
