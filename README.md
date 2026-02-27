# Productive Chat Assistant 🤖💼

A professional, enterprise-grade AI-powered productivity assistant built with Azure OpenAI and .NET 8. Features real-time streaming responses, content moderation, comprehensive error handling, and robust retry logic.

## ✨ Features

### Core Functionality
- **Interactive AI Chat** - Engage with GPT-4 for productivity assistance
- **Real-Time Streaming** - See responses appear character-by-character
- **Conversation History** - Context-aware responses throughout the session
- **Productivity Focus** - Specialized in task management, planning, and time optimization

### Enterprise Features
- **Content Moderation** - Dual-layer protection with Azure Content Safety API
- **Comprehensive Error Handling** - 12+ error scenarios handled gracefully
- **Automatic Retry Logic** - Exponential backoff for transient failures
- **Connection Validation** - Pre-flight checks before starting chat
- **Input Validation** - Long message warnings and format checking

### User Experience
- **Color-Coded Output** - Easy-to-read console formatting
- **Graceful Degradation** - Continues working even if optional features fail
- **Clear Error Messages** - Actionable feedback for all issues
- **Simple Commands** - Type exit or quit to end conversation

## 🚀 Getting Started

### Prerequisites
- **.NET 8.0 SDK** or later
- **Azure OpenAI Resource** with an active deployment
- **Visual Studio 2022** or **VS Code** (optional)
- **Azure Subscription**

### Installation
1. Clone or download the repository
2. Run: dotnet restore
3. Run: dotnet build

## ⚙️ Configuration

Update these values in Program.cs:
- deploymentName: Your model deployment name
- endpoint: Your Azure OpenAI endpoint
- apiKey: Your Azure OpenAI API key

## 🎯 Usage

Run: dotnet run

Ask productivity questions like:
- How can I prioritize my tasks today?
- What's the best way to manage my time?
- Help me break down this project into steps

Type 'exit' or 'quit' to end the conversation.

## 🛡️ Security Features

- Azure OpenAI built-in content filtering
- Optional Azure Content Safety integration
- Input validation and sanitization
- Secure credential handling

## 📊 Error Handling

Handles:
- Rate limiting (429) - Auto-retry with backoff
- Authentication failures (401)
- Server errors (500/503) - Exponential backoff
- Network timeouts
- Invalid requests (400)
- Content filter violations

## 🏗️ Architecture

Built with:
- **.NET 8** - Modern C# with top-level statements
- **Azure.AI.OpenAI** - Azure OpenAI SDK
- **Azure.AI.ContentSafety** - Content moderation
- **Async/Await** - Asynchronous operations
- **Streaming API** - Real-time response display

## 📝 Code Structure

- **Configuration** - API credentials and settings
- **Validation** - Pre-flight checks
- **Client Initialization** - Azure OpenAI setup
- **Connection Test** - Verify configuration
- **Main Loop** - Interactive conversation
- **Content Moderation** - Input/output checking
- **Error Handling** - Comprehensive exception management
- **Retry Logic** - Transient failure recovery

## 🔧 Troubleshooting

**Connection Fails:**
- Verify API key and endpoint are correct
- Check deployment name matches Azure resource
- Ensure internet connectivity

**Rate Limit Errors:**
- App automatically retries up to 3 times
- Consider upgrading Azure OpenAI quota

**Empty Responses:**
- Check deployment is active and has quota
- Verify model deployment name

## 📚 Additional Documentation

- [MODERATION_SETUP.md](MODERATION_SETUP.md) - Content moderation setup
- [Azure OpenAI Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [.NET 8 Documentation](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-8)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

## 📄 License

This project is provided as-is for educational and commercial use.

## 🙏 Acknowledgments

- Built with Azure OpenAI Service
- Powered by GPT-4
- .NET 8 runtime and SDK

---

**Made with ❤️ for productivity enthusiasts**

For questions or support, please open an issue.