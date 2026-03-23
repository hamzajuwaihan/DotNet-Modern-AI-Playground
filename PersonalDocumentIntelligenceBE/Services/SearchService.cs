using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData; 
using System.Text;

namespace PersonalDocumentIntelligenceBE.Services;

public class SearchService(
    IEmbeddingGenerator<string, Embedding<float>> embeddingService,
    VectorStoreCollection<Guid, DocumentVector> collection)
{
    public async Task<string> GetContextAsync(string userQuery)
    {
        var result = await embeddingService.GenerateAsync(new[] { userQuery });
        var queryVector = result.First().Vector;


        var searchResultStream = collection.SearchAsync(queryVector, top: 3);

        var contextBuilder = new StringBuilder();
        
        await foreach (var hit in searchResultStream)
        {
            contextBuilder.AppendLine(hit.Record.Paragraph);
        }
        
        return contextBuilder.ToString();
    }
}