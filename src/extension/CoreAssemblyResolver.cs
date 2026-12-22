// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt

using System;
using System.IO;
using System.Reflection;

namespace NUnit.Engine.Drivers
{
    /// <summary>
    /// Resolves the assemblies of the legacy NUnit V2 runner, which the driver
    /// carries in its own directory. The agent loads the driver by path, so these
    /// assemblies are loaded by path as well. Objects the runner creates in the
    /// test domain come back to the agent's domain naming their assembly, which
    /// the agent's domain cannot match to the copy loaded by path unless we
    /// resolve it here.
    /// </summary>
    internal static class CoreAssemblyResolver
    {
        private static readonly string[] V2_RUNNER_ASSEMBLIES = { "nunit.core", "nunit.core.interfaces" };

        private static readonly string DRIVER_DIRECTORY =
            Path.GetDirectoryName(typeof(CoreAssemblyResolver).Assembly.Location);

        private static readonly object _lock = new object();

        /// <summary>
        /// Gets a value indicating whether the resolver is installed in the current domain.
        /// </summary>
        public static bool IsInstalled { get; private set; }

        /// <summary>
        /// Install the resolver in the current domain, if not already installed.
        /// </summary>
        public static void Install()
        {
            lock (_lock)
            {
                if (!IsInstalled)
                {
                    AppDomain.CurrentDomain.AssemblyResolve += (sender, args) => Resolve(args.Name);
                    IsInstalled = true;
                }
            }
        }

        /// <summary>
        /// Resolve an assembly of the V2 runner from the driver's directory.
        /// </summary>
        /// <param name="assemblyName">The full or simple name of the assembly requested</param>
        /// <returns>The assembly, or null if it is not one of the V2 runner's assemblies</returns>
        public static Assembly Resolve(string assemblyName)
        {
            string name = new AssemblyName(assemblyName).Name;

            foreach (string runnerAssembly in V2_RUNNER_ASSEMBLIES)
            {
                if (runnerAssembly.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    string path = Path.Combine(DRIVER_DIRECTORY, runnerAssembly + ".dll");
                    return File.Exists(path) ? Assembly.LoadFrom(path) : null;
                }
            }

            return null;
        }
    }
}
