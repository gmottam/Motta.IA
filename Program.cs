using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.HuggingFace;

#pragma warning disable SKEXP0070

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var kernel = Kernel.CreateBuilder()
            .AddHuggingFaceChatCompletion(
                model: "deepseek-ai/DeepSeek-R1-0528:nebius",
                endpoint: new Uri("https://router.huggingface.co"),
                apiKey: "YOUR_HUGGINGFACE_API_KEY_HERE"
            )
            .Build();

        var chatService = kernel.GetRequiredService<IChatCompletionService>();

        var history = new ChatHistory(systemMessage:
            "You are a helpful and polite assistant. Respond clearly and objectively."
        );

        Console.WriteLine("=== Chat with Hugging Face + Semantic Kernel ===");
        Console.WriteLine("Available commands:");
        Console.WriteLine("  💬 Type any text to chat");
        Console.WriteLine("  📘 'summarize <text>' to summarize");
        Console.WriteLine("  ❌ 'exit' to quit\n");

        var summarizeFunc = kernel.CreateFunctionFromPrompt(
            "Summarize the following text clearly and concisely:\n\n{{$input}}",
            functionName: "SummarizeText"
        );

        var chatSettings = new HuggingFacePromptExecutionSettings
        {
            Temperature = 0.7f,
            MaxNewTokens = 1000
        };

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("You: ");
            Console.ResetColor();

            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            try
            {
                if (input.StartsWith("summarize ", StringComparison.OrdinalIgnoreCase))
                {
                    var text = input.Substring(10).Trim();

                    var summary = await kernel.InvokeAsync<string>(
                        summarizeFunc,
                        new() { ["input"] = text }
                    );

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n📘 Summary:\n{summary}\n");
                    Console.ResetColor();
                    continue;
                }

                history.AddUserMessage(input);

                var response = await chatService.GetChatMessageContentAsync(history, chatSettings);

                history.AddAssistantMessage(response.Content);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nAI: {response.Content}\n");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR]: {ex.Message}\n");
                Console.ResetColor();
            }
        }

        Console.WriteLine("Goodbye! 👋");
    }
}
