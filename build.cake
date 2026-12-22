// Load the recipe
#load nuget:?package=NUnit.Cake.Recipe&version=2.0.0-beta.7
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

// No package tests yet. They need agents that load driver extensions, and none
// have been released (nunit/nunit-console#1978).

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
				"nunit.v2.driver.addins", "nunit.v2.driver.dll", "nunit.core.dll", "nunit.core.interfaces.dll") }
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
				"nunit.v2.driver.dll", "nunit.core.dll", "nunit.core.interfaces.dll") }
	));

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

Build.Run();
