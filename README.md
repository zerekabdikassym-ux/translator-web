# Translator Application

Web application for text translation built with .NET 8, Blazor WebAssembly, and ASP.NET Core Web API.

## Requirements

- .NET 8 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))

## Quick Start

**1. Start the Server (Terminal 1):**
```bash
cd Translator.Server
dotnet run
```
Server runs on: `http://localhost:5000`

**2. Start the Client (Terminal 2):**
```bash
cd Translator.Client
dotnet run
```
Client runs on: `http://localhost:5152` (or another port shown in console)

**3. Open in browser:**
```
http://localhost:5152
```

## Alternative: One-Click Launch

- Double-click `start-server.bat` (keep window open)
- Double-click `start-client.bat`
- Open the URL from client console in your browser

## Features

- Text translation between multiple languages
- Translation history (stored in browser)
- Auto language detection
- Clean and responsive UI

## Supported Languages

English, Russian, Kazakh, Spanish, French, German

## Architecture

```
├── Translator.Server/    → REST API (port 5000)
├── Translator.Client/    → Blazor WebAssembly (port ~5152)
└── Translator.Shared/    → Common DTOs
```

## API

Uses **MyMemory Translation API** (free, no registration required)

## Troubleshooting

- **Port in use**: Close other apps on ports 5000/5152
- **Can't connect**: Ensure server is running first
- **Translation fails**: Check internet connection

