using Microsoft.Extensions.AI;
using OllamaSharp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.Qdrant;
using PersonalDocumentIntelligenceBE;
using PersonalDocumentIntelligenceBE.Services;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);

var ollamaEndpoint = builder.Configuration["AI_ENDPOINT"] ?? "http://localhost:11434";

var chatClient = new OllamaApiClient(new Uri(ollamaEndpoint), "llama3.1");
var embeddingClient = new OllamaApiClient(new Uri(ollamaEndpoint), "mxbai-embed-large");

builder.Services.AddChatClient(chatClient);

builder.Services.AddEmbeddingGenerator(embeddingClient);

builder.Services.AddQdrantVectorStore(host: "vectordb", port: 6334,
    false);

var qdrantClient = new QdrantClient("vectordb", 6334, false);
var vectorStore = new QdrantVectorStore(qdrantClient, false);

builder.Services.AddSingleton<VectorStoreCollection<Guid, DocumentVector>>(sp => vectorStore.GetCollection<Guid, DocumentVector>("my_documents"));


builder.Services.AddScoped<SearchService>();
builder.Services.AddScoped<IngestionService>();
builder.Services.AddScoped<DocumentAssistant>();

var app = builder.Build();

app.MapPost("/ask", async (AskRequest request, [FromServices] DocumentAssistant assistant) =>
{
    var answer = await assistant.AskQuestionAsync(request.Question);
    return Results.Ok(new { Answer = answer });
});

app.MapGet("/test-ai", async ([FromServices] IEmbeddingGenerator<string, Embedding<float>> embeddingService) =>
{
    var testText = "Hello world";
    var result = await embeddingService.GenerateAsync(new[] { testText });
    var vector = result.First().Vector;
    
    return Results.Ok(new { 
        VectorSize = vector.Length,
        Values = vector.Span.Slice(0, 3).ToArray() 
    });
});

app.MapPost("/ingest", async (IngestRequest request, [FromServices] IngestionService ingestionService) =>
{
    await ingestionService.IngestTextAsync(request.Text);
    return Results.Ok(new { Message = "Ingested successfully!" });
});

app.Run();

record AskRequest(string Question);
record IngestRequest(string Text);