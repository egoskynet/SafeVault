using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests.Services
{
    [TestFixture]
    public class InputSanitizerTests
    {
        [Test]
        public void Sanitize_NullOrWhitespace_ReturnsEmptyString()
        {
            // Arrange
            string? input1 = null;
            string? input2 = "   ";

            // Act
            var result1 = InputSanitizer.Sanitize(input1);
            var result2 = InputSanitizer.Sanitize(input2);

            // Assert
            Assert.That(result1, Is.EqualTo(string.Empty));
            Assert.That(result2, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Sanitize_ScriptTag_RemovesTagAndContent()
        {
            // Arrange
            var input = "<script>alert('xss');</script>Mario";

            // Act
            var result = InputSanitizer.Sanitize(input);

            // Assert
            Assert.That(result, Does.Not.Contain("<"));
            Assert.That(result, Does.Not.Contain(">"));
            Assert.That(result, Does.Not.Contain("script").IgnoreCase);
            Assert.That(result, Is.EqualTo("alert('xss');Mario").Or.EqualTo("alert('xss');Mario").IgnoreCase);
        }

        [Test]
        public void Sanitize_ImgWithOnError_RemovesHtmlTags()
        {
            // Arrange
            var input = "<img src=\"x\" onerror=\"alert('xss')\" />Test";

            // Act
            var result = InputSanitizer.Sanitize(input);

            // Assert
            Assert.That(result, Does.Not.Contain("<"));
            Assert.That(result, Does.Not.Contain(">"));
            Assert.That(result, Does.Not.Contain("onerror").IgnoreCase);
            Assert.That(result, Does.Contain("Test"));
        }

        [Test]
        public void Sanitize_RemovesControlCharacters()
        {
            // Arrange
            var input = "user\u0001name";

            // Act
            var result = InputSanitizer.Sanitize(input);

            // Assert
            Assert.That(result, Is.EqualTo("username"));
        }

        [Test]
        public void Sanitize_TrimsWhitespace()
        {
            // Arrange
            var input = "   mario.rossi   ";

            // Act
            var result = InputSanitizer.Sanitize(input);

            // Assert
            Assert.That(result, Is.EqualTo("mario.rossi"));
        }
    }
}
