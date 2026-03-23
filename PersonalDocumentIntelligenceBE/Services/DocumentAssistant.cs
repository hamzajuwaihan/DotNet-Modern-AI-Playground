using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace PersonalDocumentIntelligenceBE.Services;

public class DocumentAssistant(IChatClient chatClient, SearchService searchService)
{
    private readonly AIAgent _agent = chatClient.AsAIAgent(
        name: "DocAssistant",
        instructions: "You are a professional document intelligence assistant. Answer the user's questions strictly using the provided context. If the answer is missing, state that you do not have enough information."
    );

    public async Task<string> AskQuestionAsync(string userQuestion)
    {
        string context = await searchService.GetContextAsync(userQuestion);

        string prompt = $"""
                         Context: 
                         {context}

                         User Question: {userQuestion}
                         """;

        var response = await _agent.RunAsync(prompt);
        
        return response.ToString();
    }
}