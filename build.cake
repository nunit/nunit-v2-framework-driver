// Load the recipe
#load nuget:?package=NUnit.Cake.Recipe&version=2.0.0-beta.8
// Comment out above line and uncomment below for local tests of recipe changes
//#load ../NUnit.Cake.Recipe/recipe/*.cake

// This version of the driver is only for the NUnit 4 engine, so builds are at least 4.0.
// MinVer reads this setting. Without it, builds after the 3.9.0 tag would be 3.9.1-alpha.
System.Environment.SetEnvironmentVariable("MinVerMinimumMajorMinor", "4.0");

// Initialize BuildSettings
BuildSettings.Initialize(
	Context,
	"NUnit V2 Framework Driver",
	"nunit-v2-framework-driver",
	standardHeader: [
		"// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt" ],
	solutionFile: "nunit-v2-framework-driver.slnx",
	unitTestRunner: new NUnitLiteRunner(),
	unitTests: "**/nunit.v2.driver.tests.exe");

//////////////////////////////////////////////////////////////////////
// PACKAGE TESTS
//////////////////////////////////////////////////////////////////////

// Framework drivers are loaded by agents, so the tests are run directly by the
// .NET Framework agent, which must be installed beside the driver.
var Net462Agent = new ExtensionSpecifier(
	"NUnit.Extension.Net462PluggableAgent", "nunit-extension-net462-pluggable-agent", "4.2.0-beta.1");

const string AGENT_EXE = "/tools/agent/nunit-agent-net462.exe";

var PackageTests = new PackageTest[] {
	new PackageTest(1, "V2TestAssemblyTest")
	{
		Description = "Run v2-test-assembly.dll, which uses NUnit 2.6.4, in the .NET Framework agent",
		Arguments = "net462/v2-tests/v2-test-assembly.dll",
		ExpectedResult = new ExpectedResult("Passed")
		{
			Total = 76, Passed = 76, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
			Assemblies = new [] { new ExpectedAssemblyResult("v2-test-assembly.dll") }
		},
		ExtensionsNeeded = new [] { Net462Agent }
	}
};

//////////////////////////////////////////////////////////////////////
// NUGET PACKAGE
//////////////////////////////////////////////////////////////////////

BuildSettings.Packages.Add(
	new NuGetPackage(
		"NUnit.Extension.NUnitV2Driver",
		source: "nuget/nunit-v2-driver.nuspec",
		checks: new PackageCheck[] {
			HasFiles("LICENSE.txt", "CHANGES.txt", "nunit_256.png"),
			HasDirectory("tools").WithFiles(
				"nunit.v2.driver.addins", "nunit.v2.driver.dll", "nunit.core.dll", "nunit.core.interfaces.dll") },
		testRunner: new AgentRunner(
			BuildSettings.NuGetTestDirectory + Net462Agent.NuGetPackage.Id + "." + Net462Agent.NuGetPackage.Version + AGENT_EXE),
		tests: PackageTests
	));

//////////////////////////////////////////////////////////////////////
// CHOCOLATEY PACKAGE
//////////////////////////////////////////////////////////////////////

BuildSettings.Packages.Add(
	new ChocolateyPackage(
		"nunit-extension-nunit-v2-driver",
		source: "choco/nunit-v2-driver.nuspec",
		checks: new PackageCheck[] {
			HasDirectory("tools").WithFiles(
				"LICENSE.txt", "CHANGES.txt", "VERIFICATION.txt", "nunit_256.png", "nunit.v2.driver.addins",
				"nunit.v2.driver.dll", "nunit.core.dll", "nunit.core.interfaces.dll") },
		testRunner: new AgentRunner(
			BuildSettings.ChocolateyTestDirectory + Net462Agent.ChocoPackage.Id + "." + Net462Agent.ChocoPackage.Version + AGENT_EXE),
		tests: PackageTests
	));

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

Build.Run();
