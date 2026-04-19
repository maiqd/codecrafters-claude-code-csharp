using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Linq;
using System.Text.Encodings.Web;
using System.IO;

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

ChatTool chatTool = ChatTool.CreateFunctionTool("Read", "Read a file and return its contents",
    BinaryData.FromObjectAsJson(new
    {
        type = "object",
        properties = new
        {
            file_path = new
            {
                type = "string",
                description = "The path to the file to read",
            },
        },
        required = new[] { "file_path" },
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

if (response.ToolCalls != null && response.ToolCalls.Count > 0)
{
    foreach (var toolCall in response.ToolCalls)
    {
        if (toolCall.FunctionName == "Read")
        {
            using var doc = JsonDocument.Parse(toolCall.FunctionArguments);
            if (doc.RootElement.TryGetProperty("file_path", out var pathProp))
            {
                var filePath = pathProp.GetString();
                if (!string.IsNullOrEmpty(filePath))
                {
                    Console.Write(File.ReadAllText(filePath));
                }
            }
        }
    }
}
else if (response.Content != null && response.Content.Count > 0)
{
    Console.Write(response.Content[0].Text);
}
else
{
    Console.WriteLine("No content or tool calls in response.");
}