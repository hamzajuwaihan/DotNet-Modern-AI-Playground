# Modern .NET AI Intelligence (Local RAG Reference)

This project demonstrates a professional-grade RAG (Retrieval-Augmented Generation) backend built with the latest **Unified .NET AI Abstractions**.

The architecture is designed to be **decoupled and database-agnostic**, using the `Microsoft.Extensions` ecosystem for orchestration while utilizing **Semantic Kernel strictly as a high-performance connector (driver)** for the vector database.

## 🚀 Key Architectural Pillars

*   **Clean Abstractions:** Uses `Microsoft.Extensions.VectorData` interfaces. The business logic (`IngestionService` and `SearchService`) is entirely decoupled from the underlying database implementation.
*   **Decoupled Orchestration:** Employs the new `Microsoft.Extensions.AI` (MEAI) for chat and embedding logic.
*   **Agentic Design:** Utilizes `Microsoft.Agents.AI` to define the "Assistant" identity and instructions, separating the AI's persona from the data retrieval logic.
*   **Token-Aware Ingestion:** Uses `Microsoft.Extensions.DataIngestion` with a `Tiktoken` tokenizer to ensure optimal semantic chunking.
*   **Connector Pattern:** Demonstrates the use of the **Semantic Kernel Qdrant Connector** as a specialized driver, mapped to generic .NET interfaces in `Program.cs`.
*   **Local-First / Private:** Fully operational using **Ollama** (Llama 3.1) and **Qdrant** running in Docker.

## 🛠️ Prerequisites

1.  **Docker Desktop** (to run the Qdrant database)
2.  **.NET 10 SDK** (or latest preview)
3.  **Ollama** (for local LLM execution)

### Setup Ollama

1.  **Download & Install:** [ollama.com](https://ollama.com/)
2.  **Pull the LLM (The Brain):**
    ```bash
    ollama pull llama3.1
    ```
3.  **Pull the Embedding Model (The Ears):**
    ```bash
    ollama pull mxbai-embed-large
    ```

## 🏃 Running the Project

1.  **Start the Database:**
    ```bash
    docker-compose up -d
    ```
2.  **Start the API:**
    ```bash
    dotnet run --project PersonalDocumentIntelligenceBE
    ```

## 🧪 Testing the Flow

### 1. Ingest Data
```bash
curl -X POST http://localhost:5000/ingest \
     -H "Content-Type: application/json" \
     -d '{"text": "The secret code for the vault is 8822. This information is highly confidential."}'
```

### 2. Ask the Agent
```bash
curl -X POST http://localhost:5000/ask \
     -H "Content-Type: application/json" \
     -d '{"question": "What is the secret vault code?"}'
```

---

### Why this project is different
Unlike standard tutorials that bake the database client directly into the services, this project shows how to **map a specific client (Qdrant) to a generic interface** in the Startup/Composition Root (`Program.cs`). This allows the rest of the application to remain 100% database-ignostic.
