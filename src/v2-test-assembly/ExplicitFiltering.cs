// Copyright (c) Charlie Poole and Contributors. MIT License - see LICENSE.txt

using System;
using System.Collections.Generic;
using System.Text;

using NUnit.Framework;

namespace NUnit.Core.Tests
{
    [TestFixture]
    public class ExplicitFiltering
    {
        [Test, Explicit]
        [Category("ExplicitCategory")]
        public void ExplicitTest() { }

        [Test]
        [Category("AnotherCategory")]
        public void AnotherTest() { }

        [Test]
        [Category("AnotherCategory")]
        public void YetAnotherTest() { }
    }
}
