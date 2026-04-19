[![progress-banner](https://backend.codecrafters.io/progress/claude-code/d6ad4a3d-fff3-4216-b727-e51e480fe0dd)](https://app.codecrafters.io/users/codecrafters-bot?r=2qF)

This is a starting point for C# solutions to the
["Build Your own Claude Code" Challenge](https://codecrafters.io/challenges/claude-code).

Claude Code is an AI coding assistant that uses Large Language Models (LLMs) to
understand code and perform actions through tool calls. In this challenge,
you'll build your own Claude Code from scratch by implementing an LLM-powered
coding assistant.

Along the way you'll learn about HTTP RESTful APIs, OpenAI-compatible tool
calling, agent loop, and how to integrate multiple tools into an AI assistant.

**Note**: If you're viewing this repo on GitHub, head over to
[codecrafters.io](https://codecrafters.io) to try the challenge.

# Passing the first stage

The entry point for your `claude-code` implementation is in `src/Program.cs`.
Study and uncomment the relevant code, and submit to pass the first stage:

```sh
codecrafters submit
```

# Stage 2 & beyond

Note: This section is for stages 2 and beyond.

1. Ensure you have `dotnet (10.0)` installed locally.
2. Run `./your_program.sh` to run your program, which is implemented in
   `src/Program.cs`.
3. Run `codecrafters submit` to submit your solution to CodeCrafters. Test
   output will be streamed to your terminal.

# Local Development

This project uses `Microsoft.Extensions.Configuration.UserSecrets` to manage sensitive data and local configuration during development.

### Setup User Secrets

To avoid setting environment variables every time, you can store your config locally:

```sh
# Set your API Key (Use "ollama" or any string for local LLMs)
dotnet user-secrets set "OPENROUTER_API_KEY" "your_actual_key_here"

# Set a custom Base URL (Optional - defaults to OpenRouter)
dotnet user-secrets set "OPENROUTER_BASE_URL" "https://openrouter.ai/api/v1"

# Set a custom Model (Optional - defaults to Claude Haiku)
dotnet user-secrets set "OPENROUTER_MODEL" "anthropic/claude-haiku-4.5"
```

### Using Local LLMs (e.g. Ollama)

If you want to use a local model like Llama 3 with Ollama, set the following secrets:

```sh
dotnet user-secrets set "OPENROUTER_BASE_URL" "http://localhost:11434/v1"
dotnet user-secrets set "OPENROUTER_MODEL" "llama3.2"
dotnet user-secrets set "OPENROUTER_API_KEY" "ollama"
```
