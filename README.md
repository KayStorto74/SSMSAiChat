# SSMS AI Chat Extension Starter

Target: SQL Server Management Studio 22.x

This is a minimal VSIX source project for an OpenAI-compatible AI chat tool window.

Supported endpoints:

- OpenAI: `https://api.openai.com/v1/chat/completions`
- Ollama: `http://localhost:11434/v1/chat/completions`
- LM Studio: `http://localhost:1234/v1/chat/completions`
- OpenRouter: `https://openrouter.ai/api/v1/chat/completions`

## Build

1. Install Visual Studio 2022 with **Visual Studio extension development** workload.
2. Open `SsmsAiChat.sln`.
3. Restore NuGet packages.
4. Build Release x64.
5. Install the generated `.vsix` into SSMS 22.

## Configure

In SSMS: `Tools > Options > SSMS AI Chat > Provider`.

Set:

- Endpoint URL
- API Key
- Model
- System Prompt

## Notes

This starter does not yet read the selected SQL text from the SSMS editor. That is the next integration step via DTE/IVsTextView.

How to Install (Powershell):
& "C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\VSIXInstaller.exe" "C:\<ProjectPath>\SsmsAiChat\bin\Release\net472\SsmsAiChat.vsix"

How to Uninstall (Powershell):
& "C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\VSIXInstaller.exe" /quiet /uninstall:SsmsAiChat.0a6c7c31-2d9f-4a41-9f0d-cc0d0efb7401
