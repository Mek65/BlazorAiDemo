using OpenAI.Chat;

namespace BlazorAiDemo.Services;

public class OpenAiService : IAiService
{
    private readonly ChatClient _chatClient;

    public OpenAiService(IConfiguration configuration)
    {
        var apiKey = configuration["OpenAI:ApiKey"];
        var model = configuration["OpenAI:Model"] ?? "gpt-4.1-mini";

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new Exception("OpenAI:ApiKey non configurata.");

        _chatClient = new ChatClient(model, apiKey);
    }

    public async Task<string> AskAsync(string question)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage("""
            Sei un assistente AI integrato in una webapp gestionale Blazor.
            Rispondi in italiano, in modo pratico e sintetico.
            """),
            new UserChatMessage(question)
        };

        var response = await _chatClient.CompleteChatAsync(messages);

        return response.Value.Content[0].Text;
    }
}