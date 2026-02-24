using LPS.Core.Extensions;
using NUnit.Framework;
using System.Collections.Generic;

namespace LPS.Core.Tests.Extensions
{
    [TestFixture]
    public class StringExtensionsTests
    {
        [Test]
        public void ToTelemetryDataPropertyName_FormatsCorrectly()
        {
            Assert.That("My Key".ToTelemetryDataPropertyName(), Is.EqualTo("[My-Key]"));
        }

        [Test]
        public void ToTelemetryDataPropertyName_SpecialChars_Replaced()
        {
            Assert.That("a.b/c".ToTelemetryDataPropertyName(), Is.EqualTo("[a-b-c]"));
        }

        [Test]
        public void TryParseIntOrDefault_ValidInt_ReturnsValue()
        {
            Assert.That("42".TryParseIntOrDefault(0), Is.EqualTo(42));
        }

        [Test]
        public void TryParseIntOrDefault_Invalid_ReturnsDefault()
        {
            Assert.That("abc".TryParseIntOrDefault(99), Is.EqualTo(99));
        }

        [Test]
        public void TryParseIntOrDefault_NullOrWhitespace_ReturnsZero()
        {
            Assert.That("".TryParseIntOrDefault(99), Is.EqualTo(0));
            Assert.That("  ".TryParseIntOrDefault(99), Is.EqualTo(0));
        }

        [Test]
        public void EvalAsBool_True()
        {
            Assert.That("true".EvalAsBool(), Is.True);
            Assert.That("True".EvalAsBool(), Is.True);
        }

        [Test]
        public void EvalAsBool_False()
        {
            Assert.That("false".EvalAsBool(), Is.False);
            Assert.That("garbage".EvalAsBool(), Is.False);
        }

        [Test]
        public void EvalAsBool_WithDefault()
        {
            Assert.That("garbage".EvalAsBool(true), Is.True);
        }

        [Test]
        public void EvalAsInt_Valid()
        {
            Assert.That("123".EvalAsInt(), Is.EqualTo(123));
        }

        [Test]
        public void EvalAsInt_Invalid_ReturnsDefault()
        {
            Assert.That("abc".EvalAsInt(5), Is.EqualTo(5));
        }

        [Test]
        public void EvalAsEnum_Valid()
        {
            Assert.That("Basic".EvalAsEnum<LPS.Core.Options.StandardTelemetryModes>(), Is.EqualTo(LPS.Core.Options.StandardTelemetryModes.Basic));
        }

        [Test]
        public void EvalAsEnum_Invalid_ReturnsDefault()
        {
            Assert.That("InvalidValue".EvalAsEnum<LPS.Core.Options.StandardTelemetryModes>(), Is.EqualTo(LPS.Core.Options.StandardTelemetryModes.None));
        }

        [Test]
        public void DefaultIfEmpty_Empty_ReturnsDefault()
        {
            Assert.That("".DefaultIfEmpty("fallback"), Is.EqualTo("fallback"));
            Assert.That(((string)null).DefaultIfEmpty("fallback"), Is.EqualTo("fallback"));
            Assert.That("  ".DefaultIfEmpty("fallback"), Is.EqualTo("fallback"));
        }

        [Test]
        public void DefaultIfEmpty_NotEmpty_ReturnsSource()
        {
            Assert.That("value".DefaultIfEmpty("fallback"), Is.EqualTo("value"));
        }

        [Test]
        public void EvalAsCsvList_ReturnsListOfValues()
        {
            var result = "a, b, c".EvalAsCsvList();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result, Contains.Item("a"));
            Assert.That(result, Contains.Item("b"));
            Assert.That(result, Contains.Item("c"));
        }

        [Test]
        public void EvalAsCsvList_Empty_ReturnsDefault()
        {
            var result = "".EvalAsCsvList();

            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void EvalAsCsvHashSet_ReturnsHashSet()
        {
            var result = "x,y,z".EvalAsCsvHashSet();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result, Contains.Item("x"));
        }

        [Test]
        public void EvalAsRsvList_ReturnsListSplitOnNewline()
        {
            var result = "a\nb\nc".EvalAsRsvList();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result, Contains.Item("a"));
        }

        [Test]
        public void EqualsCaseInsensitive_Match()
        {
            Assert.That("Hello".EqualsCaseInsensitive("hello"), Is.True);
        }

        [Test]
        public void EqualsCaseInsensitive_NoMatch()
        {
            Assert.That("Hello".EqualsCaseInsensitive("world"), Is.False);
        }

        [Test]
        public void EqualsCaseInsensitive_Params_Match()
        {
            Assert.That("Hello".EqualsCaseInsensitive("world", "hello"), Is.True);
        }

        [Test]
        public void ContainsPattern_MatchesRegex()
        {
            Assert.That("Hello World".ContainsPattern(new[] { "World$" }), Is.True);
        }

        [Test]
        public void ContainsPattern_NoMatch()
        {
            Assert.That("Hello World".ContainsPattern(new[] { "^Foo" }), Is.False);
        }

        [Test]
        public void SplitMax_BasicSplit()
        {
            var result = "a,b,c,d".SplitMax(',', 2);

            Assert.That(result.Length, Is.EqualTo(2));
            Assert.That(result[0], Is.EqualTo("a"));
            Assert.That(result[1], Is.EqualTo("b,c,d"));
        }

        [Test]
        public void SplitLast_BasicSplit()
        {
            var result = "a.b.c.d".SplitLast('.', 2);

            Assert.That(result, Is.EqualTo("c.d"));
        }

        [Test]
        public void SplitOnCarriageReturn_Splits()
        {
            var result = "a\nb\nc".SplitOnCarriageReturn();

            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void Flatten_JoinsStrings()
        {
            var list = new List<string> { "a", "b", "c" };

            Assert.That(list.Flatten(), Is.EqualTo("abc"));
            Assert.That(list.Flatten(","), Is.EqualTo("a,b,c"));
        }

        [Test]
        public void StartsWithAny_Match()
        {
            Assert.That("HelloWorld".StartsWithAny(new List<string> { "Hello", "Foo" }), Is.True);
        }

        [Test]
        public void StartsWithAny_NoMatch()
        {
            Assert.That("HelloWorld".StartsWithAny(new List<string> { "Foo", "Bar" }), Is.False);
        }

        [Test]
        public void IsWellFormedUri_ValidAbsolute()
        {
            Assert.That("http://example.com".IsWellFormedUri(), Is.True);
        }

        [Test]
        public void IsWellFormedUri_ValidRelative()
        {
            Assert.That("/path/to/resource".IsWellFormedUri(), Is.True);
        }

        [Test]
        public void IsWellFormedUri_Null_ReturnsFalse()
        {
            Assert.That(((string)null).IsWellFormedUri(), Is.False);
        }

        [Test]
        public void LastChars_ReturnsEnd()
        {
            Assert.That("Hello".LastChars(3), Is.EqualTo("llo"));
        }

        [Test]
        public void LastChars_ShorterThanLength_ReturnsAll()
        {
            Assert.That("Hi".LastChars(5), Is.EqualTo("Hi"));
        }

        [Test]
        public void Tokenize_ProducesBase64()
        {
            var result = "test".Tokenize();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public void ToUrlSafe_ReplacesSpecialChars()
        {
            Assert.That("Hello World!".ToUrlSafe(), Is.EqualTo("hello-world-"));
        }

        [Test]
        public void TrimStart_String_RemovesPrefix()
        {
            Assert.That("HelloWorld".TrimStart("Hello"), Is.EqualTo("World"));
        }

        [Test]
        public void TrimStart_String_NoPrefixMatch_ReturnsSame()
        {
            Assert.That("HelloWorld".TrimStart("Foo"), Is.EqualTo("HelloWorld"));
        }

        [Test]
        public void TryGetSplitPiece_ValidPiece()
        {
            Assert.That("a-b-c".TryGetSplitPiece("-", 1, out var result), Is.True);
            Assert.That(result, Is.EqualTo("b"));
        }

        [Test]
        public void TryGetSplitPiece_OutOfRange()
        {
            Assert.That("a-b".TryGetSplitPiece("-", 5, out _), Is.False);
        }

        [Test]
        public void IsAnyNullOrWhiteSpace_OneEmpty()
        {
            Assert.That(StringExtensions.IsAnyNullOrWhiteSpace("a", "", "b"), Is.True);
        }

        [Test]
        public void IsAnyNullOrWhiteSpace_NoneEmpty()
        {
            Assert.That(StringExtensions.IsAnyNullOrWhiteSpace("a", "b"), Is.False);
        }
    }
}
