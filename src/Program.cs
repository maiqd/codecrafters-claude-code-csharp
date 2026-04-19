using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

const bool usingLocal = false;

if (args.Length < 2 || args[0] != "-p")
{
    throw new Exception("Usage: program -p <prompt>");
}

var prompt = args[1];

if (string.IsNullOrEmpty(prompt))
{
    throw new Exception("Prompt must not be empty");
}

var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY") ?? "ollamakey";
var baseUrl = Environment.GetEnvironmentVariable("OPENROUTER_BASE_URL") ??
              (usingLocal ? "http://localhost:11434/v1" : "https://openrouter.ai/api/v1");

if (string.IsNullOrEmpty(apiKey))
{
    throw new Exception("OPENROUTER_API_KEY is not set");
}

var model = usingLocal ? "llama3.2" : "anthropic/claude-haiku-4.5";
var client = new ChatClient(
    model: model,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
);

ChatCompletion response = client.CompleteChat(
    [new UserChatMessage(prompt)]
);

if (response.Content == null || response.Content.Count == 0)
{
    throw new Exception("No choices in response");
}

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.Error.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the line below to pass the first stage
Console.Write(response.Content[0].Text);