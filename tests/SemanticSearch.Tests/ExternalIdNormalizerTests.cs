using SemanticSearch.Application.ExternalSources;
using Xunit;

namespace SemanticSearch.Tests
{
    public class ExternalIdNormalizerTests
    {
        [Theory]
        [InlineData("https://doi.org/10.1145/3695053.3731032", "10.1145/3695053.3731032")]
        [InlineData("http://doi.org/10.1145/3695053.3731032", "10.1145/3695053.3731032")]
        [InlineData("doi:10.1038/s41586-020-2649-2", "10.1038/s41586-020-2649-2")]
        [InlineData("10.32604/cmc.2026.088937", "10.32604/cmc.2026.088937")]
        [InlineData("https://openalex.org/W2407024328", "openalex:w2407024328")]
        [InlineData("https://arxiv.org/abs/2109.12178v1", "arxiv:2109.12178")]
        [InlineData("http://arxiv.org/abs/2309.15217v2", "arxiv:2309.15217")]
        [InlineData("https://arxiv.org/pdf/2404.08189v1", "arxiv:2404.08189")]
        [InlineData("PMC1234567", "pmc:1234567")]
        [InlineData("https://www.ncbi.nlm.nih.gov/pmc/articles/PMC1234567", "pmc:1234567")]
        public void Normalize_RemovesPrefixesAndVersion_SetsLowercase(string input, string expected)
        {
            Assert.Equal(expected, ExternalIdNormalizer.Normalize(input));
        }

        [Fact]
        public void Normalize_NullOrWhitespace_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, ExternalIdNormalizer.Normalize(null));
            Assert.Equal(string.Empty, ExternalIdNormalizer.Normalize("   "));
        }

        [Theory]
        [InlineData("arxiv:2109.12178", "2109.12178")]
        [InlineData("10.1145/3695053.3731032", "10.1145/3695053.3731032")]
        public void RawTail_RemovesSourcePrefix(string normalized, string expected)
        {
            Assert.Equal(expected, ExternalIdNormalizer.RawTail(normalized));
        }
    }
}