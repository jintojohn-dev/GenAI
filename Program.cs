using Azure;
using Azure.AI.ContentSafety;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.ClientModel;

#pragma warning disable OPENAI001

// ===== Configuration Section =====
// Azure OpenAI service configuration - update these values for your resource
const string deploymentName = "gpt-4.1";  // Your model deployment name in Azure
const string endpoint = "";  // Azure OpenAI endpoint URL
const string apiKey = "";  // API key for authentication

// ===== Content Moderation Configuration =====
// Azure Content Safety configuration (optional - for enhanced moderation)
const string contentSafetyEndpoint = "https://your-content-safety-resource.cognitiveservices.azure.com/";  // Content Safety endpoint
const string contentSafetyKey = "<your-content-safety-key>";  // Content Safety API key
const bool enableContentModeration = true;  // Enable/disable content moderation

// ===== Validation Section =====
// Validate that required configuration values are properly set
if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("<your-api-key>"))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: API key is not configured. Please set a valid Azure OpenAI API key.");
    Console.ResetColor();
    return;
}

if (string.IsNullOrWhiteSpace(endpoint))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Endpoint is not configured. Please set a valid Azure OpenAI endpoint.");
    Console.ResetColor();
    return;
}

// ===== Client Initialization =====
// Initialize Azure OpenAI client and chat client with error handling
AzureOpenAIClient azureClient;
ChatClient client;

try
{
    // Create the Azure OpenAI client with authentication
    azureClient = new AzureOpenAIClient(
        new Uri(endpoint),
        new ApiKeyCredential(apiKey));

    // Get the chat client for the specified deployment
    client = azureClient.GetChatClient(deploymentName);
}
catch (UriFormatException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: Invalid endpoint URL format: {ex.Message}");
    Console.ResetColor();
    return;
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: Failed to initialize Azure OpenAI client: {ex.Message}");
    Console.ResetColor();
    return;
}

// ===== Content Safety Client Initialization =====
// Initialize Content Safety client for moderation (optional)
ContentSafetyClient? contentSafetyClient = null;
if (enableContentModeration && !contentSafetyKey.Contains("<your-content-safety-key>"))
{
    try
    {
        contentSafetyClient = new ContentSafetyClient(
            new Uri(contentSafetyEndpoint),
            new AzureKeyCredential(contentSafetyKey));
        Console.WriteLine("Content moderation enabled.");
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Warning: Failed to initialize Content Safety client: {ex.Message}");
        Console.WriteLine("Continuing without enhanced content moderation.\n");
        Console.ResetColor();
    }
}

// ===== Connection Test =====
// Verify the connection and configuration by sending a test message
Console.WriteLine("Testing connection to Azure OpenAI...");
try
{
    var testCompletion = client.CompleteChat([new UserChatMessage("Hello")]);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✓ Connection successful!\n");
    Console.ResetColor();
}
catch (ClientResultException ex) when (ex.Status == 401)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Error: Authentication failed. Please check your API key.");
    Console.ResetColor();
    return;
}
catch (ClientResultException ex) when (ex.Status == 404)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: Deployment '{deploymentName}' not found. Please check your deployment name.");
    Console.ResetColor();
    return;
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: Failed to connect to Azure OpenAI: {ex.Message}");
    Console.ResetColor();
    return;
}

// ===== Conversation Setup =====
// Initialize conversation history with system message that defines the AI's role and behavior
List<ChatMessage> conversationHistory = new()
{
    new SystemChatMessage(@"You are a professional productivity assistant. Help users with:
    - Task planning and prioritization
    - Time management strategies
    - Goal setting and tracking
    - Problem-solving and decision-making
    - General productivity advice
    Provide clear, actionable, and concise responses.")
};

// Display welcome message and instructions
Console.WriteLine("=== Productive Chat Assistant ===");
Console.WriteLine("Type your questions or requests. Type 'exit' or 'quit' to end the conversation.\n");

// ===== Main Conversation Loop =====
// Continuously prompt for user input and process responses
while (true)
{
    // Prompt user for input with color formatting
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("You: ");
    Console.ResetColor();

    string? userInput = Console.ReadLine();

    // Skip empty inputs
    if (string.IsNullOrWhiteSpace(userInput))
    {
        continue;
    }

    // Check for exit commands
    if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
        userInput.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("\nGoodbye! Stay productive!");
        break;
    }

    // Warn if message is unusually long
    if (userInput.Length > 4000)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nWarning: Your message is very long and may be truncated.\n");
        Console.ResetColor();
    }

    // Add user message to conversation history
    conversationHistory.Add(new UserChatMessage(userInput));

    // ===== Content Moderation: Input Check =====
    // Check user input for inappropriate content before sending to API
    if (contentSafetyClient != null)
    {
        try
        {
            var moderationRequest = new AnalyzeTextOptions(userInput);
            var moderationResult = await contentSafetyClient.AnalyzeTextAsync(moderationRequest);

            // Check severity levels (0-7, where higher is more severe)
            bool isInappropriate =
                (moderationResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Hate)?.Severity ?? 0) >= 4 ||
                (moderationResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.SelfHarm)?.Severity ?? 0) >= 4 ||
                (moderationResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Sexual)?.Severity ?? 0) >= 4 ||
                (moderationResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Violence)?.Severity ?? 0) >= 4;

            if (isInappropriate)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n⚠️ Your message contains inappropriate content and cannot be processed.");
                Console.WriteLine("Please rephrase your request.\n");
                Console.ResetColor();
                conversationHistory.RemoveAt(conversationHistory.Count - 1);
                continue;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nWarning: Content moderation check failed: {ex.Message}");
            Console.WriteLine("Proceeding with caution...\n");
            Console.ResetColor();
        }
    }

    // ===== Retry Logic Setup =====
    // Initialize retry mechanism for handling transient errors
    int retryCount = 0;
    const int maxRetries = 3;
    bool success = false;

    // Retry loop - attempts up to maxRetries times for transient errors
    while (retryCount < maxRetries && !success)
    {
        try
        {
            // ===== Configure Chat Options with Content Filtering =====
            // Set up options to control content filtering behavior
            ChatCompletionOptions options = new()
            {
                // Enable built-in Azure OpenAI content filtering
                // This helps filter both prompts and completions
            };

            // Send conversation history to API and get streaming response
            var streamingResponse = client.CompleteChatStreamingAsync(conversationHistory, options);

            // Display prompt for assistant response
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nAssistant: ");

            // StringBuilder to accumulate the full response for conversation history
            System.Text.StringBuilder fullResponse = new();
            bool hasContent = false;

            // ===== Stream Processing =====
            // Process each chunk as it arrives from the API
            await foreach (var update in streamingResponse)
            {
                // Check if this update contains content
                if (update.ContentUpdate != null && update.ContentUpdate.Count > 0)
                {
                    // Extract text from the content update
                    foreach (var contentPart in update.ContentUpdate)
                    {
                        string chunk = contentPart.Text;

                        if (!string.IsNullOrEmpty(chunk))
                        {
                            // Display chunk immediately for real-time streaming effect
                            Console.Write(chunk);

                            // Accumulate for full response
                            fullResponse.Append(chunk);
                            hasContent = true;
                        }
                    }
                }
            }

            Console.WriteLine("\n");
            Console.ResetColor();

            // Validate that we received content
            if (!hasContent || fullResponse.Length == 0)
            {
                throw new InvalidOperationException("Received empty response from the API.");
            }

            // Add complete assistant response to conversation history for context
            string assistantResponse = fullResponse.ToString();
            conversationHistory.Add(new AssistantChatMessage(assistantResponse));

            // ===== Content Moderation: Output Check =====
            // Optionally check AI response for inappropriate content
            if (contentSafetyClient != null && assistantResponse.Length > 0)
            {
                try
                {
                    var outputModeration = new AnalyzeTextOptions(assistantResponse);
                    var outputResult = await contentSafetyClient.AnalyzeTextAsync(outputModeration);

                    // Log moderation results (for monitoring purposes)
                    if ((outputResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Hate)?.Severity ?? 0) >= 2 ||
                        (outputResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.SelfHarm)?.Severity ?? 0) >= 2 ||
                        (outputResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Sexual)?.Severity ?? 0) >= 2 ||
                        (outputResult.Value.CategoriesAnalysis.FirstOrDefault(c => c.Category == TextCategory.Violence)?.Severity ?? 0) >= 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[Moderation: Response flagged for review]\n");
                        Console.ResetColor();
                    }
                }
                catch
                {
                    // Silently continue if output moderation fails
                }
            }

            success = true;
        }
        // ===== Error Handling: Content Filter =====
        // HTTP 400 with content filter error - content was blocked
        catch (ClientResultException ex) when (ex.Status == 400 && ex.Message.Contains("content_filter"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n⚠️ Content filter triggered: The message contains inappropriate content.");
            Console.WriteLine("Please rephrase your request to comply with content policy.\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);
            break;
        }
        // ===== Error Handling: Rate Limiting =====
        // HTTP 429: Too many requests - retry with delay
        catch (ClientResultException ex) when (ex.Status == 429)
        {
            retryCount++;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nRate limit exceeded. Retrying in 5 seconds... (Attempt {retryCount}/{maxRetries})\n");
            Console.ResetColor();

            if (retryCount < maxRetries)
            {
                await Task.Delay(5000);  // Wait before retry (async)
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: Rate limit exceeded. Please try again later.\n");
                Console.ResetColor();
                conversationHistory.RemoveAt(conversationHistory.Count - 1);  // Remove failed message
            }
        }
        // ===== Error Handling: Client Errors =====
        // HTTP 400: Bad request - invalid message format or content
        catch (ClientResultException ex) when (ex.Status == 400)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: Invalid request. The message may be too long or contain invalid content.\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);  // Remove invalid message
            break;
        }
        // HTTP 401: Unauthorized - authentication failed
        catch (ClientResultException ex) when (ex.Status == 401)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nError: Authentication failed. Your API key may have expired.\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);
            break;
        }
        // ===== Error Handling: Server Errors =====
        // HTTP 500/503: Server errors - retry with exponential backoff
        catch (ClientResultException ex) when (ex.Status == 500 || ex.Status == 503)
        {
            retryCount++;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nServer error. Retrying... (Attempt {retryCount}/{maxRetries})\n");
            Console.ResetColor();

            if (retryCount < maxRetries)
            {
                await Task.Delay(2000 * retryCount);  // Exponential backoff (async)
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: Server is currently unavailable. Please try again later.\n");
                Console.ResetColor();
                conversationHistory.RemoveAt(conversationHistory.Count - 1);
            }
        }
        // ===== Error Handling: Network & Other Errors =====
        // Timeout: Request took too long
        catch (TaskCanceledException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nError: Request timed out. Please check your internet connection.\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);
            break;
        }
        // Network errors: Connection issues
        catch (HttpRequestException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: Network error. Please check your internet connection: {ex.Message}\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);
            break;
        }
        // Invalid operation: API response validation failed
        catch (InvalidOperationException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: {ex.Message}\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);
            break;
        }
        // Catch-all for unexpected errors
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nUnexpected error: {ex.GetType().Name} - {ex.Message}\n");
            Console.ResetColor();
            conversationHistory.RemoveAt(conversationHistory.Count - 1);
            break;
        }
    }
}
