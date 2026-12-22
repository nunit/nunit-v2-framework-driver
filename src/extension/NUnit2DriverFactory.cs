// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt

using System;
using System.Reflection;
using NUnit.Engine.Extensibility;
using NUnit.Extensibility;

namespace NUnit.Engine.Drivers
{
    /// <summary>
    /// Provides drivers for test assemblies built against the NUnit V2 framework
    /// (nunit.framework 2.x) or NUnitLite 1.x. V2 tests run only under .NET Framework.
    /// </summary>
    [Extension(Description = "Driver factory for tests using the NUnit V2 framework.")]
    public class NUnit2DriverFactory : IDriverFactory
    {
        private const string NUNIT_FRAMEWORK = "nunit.framework";
        private const string NUNITLITE_FRAMEWORK = "nunitlite";

        static NUnit2DriverFactory()
        {
            // The V2 runner's assemblies must be resolvable before any driver is created
            CoreAssemblyResolver.Install();
        }

        /// <summary>
        /// Gets a flag indicating whether a given assembly name and version
        /// represent a test framework supported by this factory.
        /// </summary>
        /// <param name="reference">An AssemblyName referring to the possible test framework.</param>
        public bool IsSupportedTestFramework(AssemblyName reference)
        {
            return NUNIT_FRAMEWORK.Equals(reference.Name, StringComparison.OrdinalIgnoreCase) && reference.Version?.Major == 2
                || NUNITLITE_FRAMEWORK.Equals(reference.Name, StringComparison.OrdinalIgnoreCase) && reference.Version?.Major == 1;
        }

        /// <summary>
        /// Gets a driver for a given test assembly and a framework
        /// which the assembly is already known to reference.
        /// </summary>
        /// <param name="domain">The domain in which the assembly will be loaded</param>
        /// <param name="id">The driver id</param>
        /// <param name="reference">The name of the test framework reference</param>
        public IFrameworkDriver GetDriver(AppDomain domain, string id, AssemblyName reference)
        {
            if (!IsSupportedTestFramework(reference))
                throw new ArgumentException("Invalid framework", nameof(reference));

            return new NUnit2FrameworkDriver(domain, id);
        }

        /// <summary>
        /// Not supported: V2 tests run only under .NET Framework, where an AppDomain is always provided.
        /// </summary>
        public IFrameworkDriver GetDriver(string id, AssemblyName reference)
        {
            throw new NotSupportedException("The NUnit V2 driver requires .NET Framework.");
        }
    }
}
