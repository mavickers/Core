using LPS.Core.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace LPS.Core.Tests.Extensions
{
    [TestFixture]
    public class ObjectExtensionsTests
    {
        [Test]
        public void Get_ReturnsAllMatchingType()
        {
            var args = new object[] { "hello", 42, "world", 99 };

            var strings = args.Get<string>();

            Assert.That(strings.Count, Is.EqualTo(2));
            Assert.That(strings, Contains.Item("hello"));
            Assert.That(strings, Contains.Item("world"));
        }

        [Test]
        public void Get_NoMatches_ReturnsEmpty()
        {
            var args = new object[] { 42, 99 };

            var strings = args.Get<string>();

            Assert.That(strings.Count, Is.EqualTo(0));
        }

        [Test]
        public void GetFirst_ReturnsFirstMatch()
        {
            var args = new object[] { 42, "hello", "world" };

            var result = args.GetFirst<string>();

            Assert.That(result, Is.EqualTo("hello"));
        }

        [Test]
        public void GetFirst_NoMatch_ReturnsDefault()
        {
            var args = new object[] { 42, 99 };

            var result = args.GetFirst<string>();

            Assert.That(result, Is.Null);
        }

        [Test]
        public void Has_WhenPresent_ReturnsTrue()
        {
            var args = new object[] { "hello", 42 };

            Assert.That(args.Has<string>(), Is.True);
        }

        [Test]
        public void Has_WhenAbsent_ReturnsFalse()
        {
            var args = new object[] { 42 };

            Assert.That(args.Has<string>(), Is.False);
        }

        [Test]
        public void TryGetFirst_WhenPresent_ReturnsTrueAndValue()
        {
            var args = new object[] { "hello", 42 };

            Assert.That(args.TryGetFirst<string>(out var value), Is.True);
            Assert.That(value, Is.EqualTo("hello"));
        }

        [Test]
        public void TryGetFirst_WhenAbsent_ReturnsFalse()
        {
            var args = new object[] { 42 };

            Assert.That(args.TryGetFirst<string>(out _), Is.False);
        }

        [Test]
        public void With_AppendsValues()
        {
            var args = new object[] { "a" };

            var result = args.With("b", "c");

            Assert.That(result.Length, Is.EqualTo(3));
        }

        [Test]
        public void TypeKey_ReturnsFullyQualifiedKey()
        {
            var key = ObjectExtensions.TypeKey(typeof(string));

            Assert.That(key, Does.Contain("System.String"));
        }

        [Test]
        public void TypeKey_NullType_ReturnsNull()
        {
            Assert.That(ObjectExtensions.TypeKey(null), Is.Null);
        }

        [Test]
        public void GetImplementations_ReturnsTypesImplementingInterface()
        {
            var args = new object[] { typeof(List<string>), typeof(string) };

            var result = args.GetImplementations<System.Collections.IEnumerable>();

            Assert.That(result, Contains.Item(typeof(List<string>)));
            Assert.That(result, Contains.Item(typeof(string)));
        }
    }
}
