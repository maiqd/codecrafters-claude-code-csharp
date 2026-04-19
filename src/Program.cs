using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using Microsoft.Extensions.Configuration;

if (args.Length < 2 || args[0] != "-p")
{
    throw new Exception("Usage: program -p <prompt>");
}

var prompt = args[1];

if (string.IsNullOrEmpty(prompt))
{
    throw new Exception("Prompt must not be empty");
}

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

var apiKey = config["OPENROUTER_API_KEY"] ?? "ollamakey";
var baseUrl = config["OPENROUTER_BASE_URL"] ?? "https://openrouter.ai/api/v1";
var model = config["OPENROUTER_MODEL"] ?? "anthropic/claude-haiku-4.5";

if (string.IsNullOrEmpty(apiKey))
{
    throw new Exception("OPENROUTER_API_KEY is not set");
}

ChatTool chatTool = ChatTool.CreateFunctionTool("read_file", "Read a file and return its contents",
    BinaryData.FromObjectAsJson(new
    {
        Type = "object",
        Properties = new
        {
            path = new
            {
                Type = "string",
                Description = "The path to the file to read",
            }
        }
    }));
ChatCompletionOptions chatCompletionOption = new ChatCompletionOptions
{
    Tools = { chatTool },
};
var client = new ChatClient(
    model: model,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
);

ChatCompletion response = client.CompleteChat(
    [new UserChatMessage(prompt)], options: chatCompletionOption
);

if (response.Content == null || response.Content.Count == 0)
{
    throw new Exception("No choices in response");
}

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.Error.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the line below to pass the first stage
Console.Write(response.Content[0].Text);