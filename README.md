# AI Doc Assist

A .NET console application that lets users ask questions about a PDF document using a RAG (Retrieval-Augmented Generation) pipeline built on Azure AI services.

## How it works

1. **Document extraction** — uploads a PDF to Azure Content Understanding, which converts it to markdown.
2. **Search indexing** — stores the extracted content in an Azure AI Search index.
3. **Query loop** — for each user question:
   - Runs the query through **Azure Content Safety** to block harmful input.
   - Retrieves relevant chunks from the search index.
   - Sends the chunks + question to an **Azure AI Foundry** agent via the Responses API (with conversation memory).
   - Runs the response through Content Safety before displaying it.

## Architecture

```
User input
    │
    ▼
Content Safety (input check)
    │
    ▼
Azure AI Search (retrieve relevant chunks)
    │
    ▼
Azure AI Foundry Agent / Responses API (generate answer)
    │
    ▼
Content Safety (output check)
    │
    ▼
Console output
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Azure subscription with the following services provisioned:
  - Azure AI Foundry project (with a deployed agent)
  - Azure AI Content Understanding
  - Azure AI Search
  - Azure AI Content Safety
- Azure CLI logged in (`az login`) or another credential supported by `DefaultAzureCredential`

## Configuration

Create a `.env` file in the project root (alongside the `.csproj`):

```env
OPENAI_ENDPOINT=https://<your-foundry-project>.openai.azure.com/
AGENT_NAME=<your-agent-name>
CONTENT_UNDERSTANDING_ENDPOINT=https://<your-content-understanding-resource>.cognitiveservices.azure.com/
SEARCH_ENDPOINT=https://<your-search-service>.search.windows.net
CONTENT_SAFETY_ENDPOINT=https://<your-content-safety-resource>.cognitiveservices.azure.com/
```

Place the PDF you want to query (e.g. `TheFakeCompanyCorp_QA.pdf`) in the working directory from which you run the app.

## Running the app

```bash
cd DocAssist.Console
dotnet run
```

The app will:
1. Create (or update) the `fakecorp-docs` search index.
2. Extract and index the PDF content.
3. Prompt you to ask questions in a loop. Type an empty line to exit.

## Key dependencies

| Package | Purpose |
|---|---|
| `Azure.AI.Projects` | Azure AI Foundry project client and Responses API |
| `Azure.AI.ContentUnderstanding` | PDF text extraction |
| `Azure.Search.Documents` | Azure AI Search index and query |
| `Azure.AI.ContentSafety` | Content moderation |
| `Azure.Identity` | `DefaultAzureCredential` authentication |
| `DotNetEnv` | `.env` file loading |
