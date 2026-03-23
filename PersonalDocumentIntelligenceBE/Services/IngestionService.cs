using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.ML.Tokenizers;
using Microsoft.Extensions.VectorData; 

namespace PersonalDocumentIntelligenceBE.Services;

public class IngestionService(
    IEmbeddingGenerator<string, Embedding<float>> embeddingService,
    VectorStoreCollection<Guid, DocumentVector> collection)
{
    public async Task IngestTextAsync(string text)
    {
        var tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o"); 
        var options = new IngestionChunkerOptions(tokenizer) { MaxTokensPerChunk = 500, OverlapTokens = 50 };
        var chunker = new DocumentTokenChunker(options);
        
        var document = new IngestionDocument(Guid.NewGuid().ToString());
        var section = new IngestionDocumentSection();
        section.Elements.Add(new IngestionDocumentParagraph(text));
        document.Sections.Add(section);

        await collection.EnsureCollectionExistsAsync();

        await foreach (var chunk in chunker.ProcessAsync(document))
        {
            var result = await embeddingService.GenerateAsync(new[] { chunk.Content });
            
            var doc = new DocumentVector
            {
                Key = Guid.NewGuid(),
                Paragraph = chunk.Content,
                Vector = result.First().Vector
            };

            await collection.UpsertAsync(doc); 
        }
    }
}