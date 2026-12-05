using System;
using System.Collections.Generic;
using System.Text.Json;
using SemanticSearch.Application.ExternalSources;
using Xunit;

namespace SemanticSearch.Tests
{
    public class ScholarlyWorkTests
    {
        private static ScholarlyWork CreateArxivWork() => new ScholarlyWork
        {
            Source = "arxiv",
            ExternalId = "http://arxiv.org/abs/2109.12178v1",
            Title = "Test title",
            Abstract = "Test abstract",
            Authors = new List<string> { "Author One", "Author Two" },
            PublicationDate = new DateTime(2021, 9, 24),
            SourceUrl = "http://arxiv.org/abs/2109.12178v1",
            CitationCount = null
        };

        [Fact]
        public void BuildMetadata_ContainsSourceAndNormalizedId()
        {
            var json = CreateArxivWork().BuildMetadata();
            using var doc = JsonDocument.Parse(json);

            Assert.Equal("arxiv", doc.RootElement.GetProperty("source").GetString());
            Assert.Equal("arxiv:2109.12178", doc.RootElement.GetProperty("nid").GetString());
            Assert.Equal("http://arxiv.org/abs/2109.12178v1",
                doc.RootElement.GetProperty("external_id").GetString());
        }

        [Fact]
        public void BuildMetadata_NullCitationCount_SerializedAsJsonNull()
        {
            var json = CreateArxivWork().BuildMetadata();
            using var doc = JsonDocument.Parse(json);

            Assert.Equal(JsonValueKind.Null,
                doc.RootElement.GetProperty("citation_count").ValueKind);
        }

        [Fact]
        public void BuildMetadata_AuthorsSerializedAsArray()
        {
            var json = CreateArxivWork().BuildMetadata();
            using var doc = JsonDocument.Parse(json);

            var authors = doc.RootElement.GetProperty("authors");
            Assert.Equal(JsonValueKind.Array, authors.ValueKind);
            Assert.Equal(2, authors.GetArrayLength());
            Assert.Equal("Author One", authors[0].GetString());
        }

        [Fact]
        public void BuildMetadata_PublicationDate_InIsoFormat()
        {
            var json = CreateArxivWork().BuildMetadata();
            using var doc = JsonDocument.Parse(json);

            Assert.Equal("2021-09-24",
                doc.RootElement.GetProperty("publication_date").GetString());
        }

        [Fact]
        public void BuildMetadata_WithCitationCount_NumberPreserved()
        {
            var json = (CreateArxivWork() with { CitationCount = 42 }).BuildMetadata();
            using var doc = JsonDocument.Parse(json);

            Assert.Equal(42, doc.RootElement.GetProperty("citation_count").GetInt32());
        }
    }
}