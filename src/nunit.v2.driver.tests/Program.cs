// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt

using NUnitLite;

namespace NUnit.Engine.Drivers.Tests
{
    class Program
    {
        static int Main(string[] args)
        {
            return new TextRunner(typeof(Program).Assembly).Execute(args);
        }
    }
}
