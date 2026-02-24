using LPS.Core.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LPS.Core.Tests.Extensions
{
    [TestFixture]
    public class CollectionsExtensionsTests
    {
        [Test]
        public void ContainsAny_WithMatch_ReturnsTrue()
        {
            var source = new List<string> { "a", "b", "c" };

            Assert.That(source.ContainsAny("b", "z"), Is.True);
        }

        [Test]
        public void ContainsAny_NoMatch_ReturnsFalse()
        {
            var source = new List<string> { "a", "b", "c" };

            Assert.That(source.ContainsAny("x", "y"), Is.False);
        }

        [Test]
        public void ClearWith_ReplacesContent()
        {
            var source = new List<string> { "old1", "old2" };

            source.ClearWith(new List<string> { "new1", "new2", "new3" });

            Assert.That(source.Count, Is.EqualTo(3));
            Assert.That(source[0], Is.EqualTo("new1"));
        }

        [Test]
        public void DistinctOn_RemovesDuplicateKeys()
        {
            var source = new List<(int Id, string Name)>
            {
                (1, "Alice"),
                (2, "Bob"),
                (1, "Charlie")
            };

            var result = source.DistinctOn(x => x.Id).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].Name, Is.EqualTo("Alice"));
            Assert.That(result[1].Name, Is.EqualTo("Bob"));
        }

        [Test]
        public void SoleOrDefault_SingleMatch_ReturnsItem()
        {
            var source = new List<int> { 1, 2, 3 };

            var result = source.SoleOrDefault(x => x == 2);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void SoleOrDefault_NoMatch_ReturnsDefault()
        {
            var source = new List<int> { 1, 2, 3 };

            var result = source.SoleOrDefault(x => x == 99);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void SoleOrDefault_MultipleMatches_ReturnsDefault()
        {
            var source = new List<int> { 1, 2, 2, 3 };

            var result = source.SoleOrDefault(x => x == 2);

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void TakeLast_ReturnsLastN()
        {
            var source = new List<int> { 1, 2, 3, 4, 5 };

            var result = source.TakeLast(2).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0], Is.EqualTo(4));
            Assert.That(result[1], Is.EqualTo(5));
        }

        [Test]
        public void TakeLast_MoreThanCount_ReturnsAll()
        {
            var source = new List<int> { 1, 2 };

            var result = source.TakeLast(5).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void ContainsAll_AllPresent_ReturnsTrue()
        {
            var source = new List<string> { "a", "b", "c" };

            Assert.That(source.ContainsAll("a", "b"), Is.True);
        }

        [Test]
        public void GetAll_ReturnsMatchingTypes()
        {
            var args = new object[] { "hello", 42, "world" };

            var result = args.GetAll<string>().ToList();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void TryGetFirstOrDefault_Match_ReturnsTrue()
        {
            var source = new List<string> { "abc", "def" };

            Assert.That(source.TryGetFirstOrDefault(s => s.StartsWith("d"), out var match), Is.True);
            Assert.That(match, Is.EqualTo("def"));
        }

        [Test]
        public void TryTakeLast_NonEmpty_ReturnsTrue()
        {
            var source = new List<string> { "a", "b" };

            Assert.That(source.TryTakeLast(out var val), Is.True);
            Assert.That(val, Is.EqualTo("b"));
        }

        [Test]
        public void TryTakeLast_Empty_ReturnsFalse()
        {
            var source = new List<string>();

            Assert.That(source.TryTakeLast(out _), Is.False);
        }

        [Test]
        public void WithRange_AppendsItems()
        {
            var source = new List<string> { "a" };

            var result = source.WithRange(new List<string> { "b", "c" });

            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void WithRange_NullItems_ReturnsSame()
        {
            var source = new List<string> { "a" };

            var result = source.WithRange(null);

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void Flatten_UsedViaToTagAttributesString()
        {
            var dict = new Dictionary<string, string>
            {
                { "class", "my-class" },
                { "id", "my-id" }
            };

            var result = dict.ToTagAttributesString();

            Assert.That(result, Does.Contain("class=\"my-class\""));
            Assert.That(result, Does.Contain("id=\"my-id\""));
        }

        [Test]
        public void ToTagAttributesString_Empty_ReturnsEmpty()
        {
            var dict = new Dictionary<string, string>();

            Assert.That(dict.ToTagAttributesString(), Is.EqualTo(string.Empty));
        }

        [Test]
        public void ToTagAttributesString_Null_ReturnsNull()
        {
            Assert.That(((Dictionary<string, string>)null).ToTagAttributesString(), Is.Null);
        }
    }
}
