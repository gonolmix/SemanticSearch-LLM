using System.Collections.Generic;
using SemanticSearch.Application.ExternalSources;
using Xunit;

namespace SemanticSearch.Tests
{
    public class OpenAlexTextBuilderTests
    {
        [Fact]
        public void Reconstruct_SimpleIndex_ReturnsOrderedText()
        {
            var index = new Dictionary<string, int[]>
            {
                ["Scaling"] = new[] { 0 },
                ["laws"] = new[] { 1 },
                ["improve"] = new[] { 2 }
            };

            Assert.Equal("Scaling laws improve", OpenAlexTextBuilder.Reconstruct(index));
        }

        [Fact]
        public void Reconstruct_WordWithSeveralPositions_PlacedInEach()
        {
            var index = new Dictionary<string, int[]>
            {
                ["perceptron"] = new[] { 0, 3 },
                ["converges"] = new[] { 1 },
                ["fast"] = new[] { 2 }
            };

            Assert.Equal("perceptron converges fast perceptron", OpenAlexTextBuilder.Reconstruct(index));
        }

        [Fact]
        public void Reconstruct_InputDictionaryUnordered_ResultStillCorrect()
        {
            var index = new Dictionary<string, int[]>
            {
                ["third"] = new[] { 2 },
                ["first"] = new[] { 0 },
                ["second"] = new[] { 1 }
            };

            Assert.Equal("first second third", OpenAlexTextBuilder.Reconstruct(index));
        }

        [Fact]
        public void Reconstruct_GapsInPositions_SkipsMissingSlots()
        {
            var index = new Dictionary<string, int[]>
            {
                ["begin"] = new[] { 0 },
                ["end"] = new[] { 3 }
            };

            Assert.Equal("begin end", OpenAlexTextBuilder.Reconstruct(index));
        }

        [Fact]
        public void Reconstruct_NullIndex_ReturnsNull()
        {
            Assert.Null(OpenAlexTextBuilder.Reconstruct(null));
        }

        [Fact]
        public void Reconstruct_EmptyIndex_ReturnsNull()
        {
            Assert.Null(OpenAlexTextBuilder.Reconstruct(new Dictionary<string, int[]>()));
        }
    }
}