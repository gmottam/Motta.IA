# 🤖 AI Chat with Semantic Kernel + Hugging Face

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![Semantic Kernel](https://img.shields.io/badge/Semantic%20Kernel-Latest-green.svg)](https://github.com/microsoft/semantic-kernel)

An intelligent chatbot developed in C# using Microsoft Semantic Kernel and Hugging Face API.

## ✨ Features

- 💬 Interactive AI chat using DeepSeek-R1
- 📝 In-memory conversation history
- 📘 Automatic text summarization
- 🎨 Colorful console interface
- ⚙️ Customizable settings (temperature, tokens)

## 🚀 Available Commands

- 💬 **Normal chat**: Type any text to chat
- 📘 **`summarize <text>`** - Summarizes the provided text
- ❌ **`exit`** - Exits the program

## ⚙️ Configuration

The project is configured to use:

- **Model**: `deepseek-ai/DeepSeek-R1-0528:nebius`
- **Endpoint**: `https://router.huggingface.co`
- **Temperature**: 0.7 (moderate creativity)
- **Max Tokens**: 1000 (medium responses)
- **System**: Helpful and polite assistant

> 💡 To customize, edit the settings directly in the `Program.cs` code

## 🛠️ How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/gmottam/Motta.IA.git
   cd Motta.IA
   ```

2. Copy the example configuration file:
   ```bash
   copy appsettings.example.json appsettings.json
   ```

3. Replace `YOUR_HUGGINGFACE_API_KEY_HERE` in `Program.cs` with your actual Hugging Face API key

4. Run the application:
   ```bash
   dotnet run
   ```

5. Use the available commands to interact

## 📦 Dependencies

- Microsoft.SemanticKernel
- Microsoft.SemanticKernel.Connectors.HuggingFace

## 🔐 Security

⚠️ **Important**: Never commit your real API key in the code. Use environment variables in production.

## 💡 Usage Examples

```
💬 Normal chat:
You: How's the weather today?
AI: I don't have access to real-time data...

📘 Summarize text:
You: summarize This is a very long text that needs to be summarized...
AI: 📘 Summary: Text about...
```

## 📈 Future Improvements

- [ ] JSON file configuration
- [ ] Conversation saving
- [ ] Persistent history
- [ ] More semantic functions
- [ ] Graphical interface

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.