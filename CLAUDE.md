# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

WebSocketApi is a .NET 8 C# web application that demonstrates REST API and WebSocket communication with Protocol Buffers (protobuf) message serialization. The solution includes a web API project and comprehensive unit tests using NUnit and Moq.

## Common Development Commands

### Building
```bash
# Build the entire solution
dotnet build

# Build in Release mode
dotnet build --configuration Release

# Restore NuGet packages
dotnet restore
```

### Running the Application
```bash
# Run the API (from solution root)
dotnet run --project src/WebSocketApi/WebSocketApi.csproj

# Run with hot reload
dotnet watch --project src/WebSocketApi/WebSocketApi.csproj
```

The API will be available at:
- HTTPS: https://localhost:5001
- HTTP: http://localhost:5000
- Swagger UI: https://localhost:5001/swagger

### Testing
```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test class
dotnet test --filter "FullyQualifiedName~MessagesControllerTests"

# Run a single test method
dotnet test --filter "FullyQualifiedName~MessagesControllerTests.GetAllMessages_ReturnsOkResult_WithListOfMessages"
```

## Architecture

### Project Structure
- `src/WebSocketApi/` - Main web API application
  - `Controllers/` - REST API controllers
  - `Services/` - Business logic and WebSocket handling
  - `Models/` - Data transfer objects
  - `Protos/` - Protocol Buffer definitions
- `tests/WebSocketApi.Tests/` - Unit tests with Moq

### Key Components

**MessageService (src/WebSocketApi/Services/MessageService.cs:9)**
- In-memory message storage using ConcurrentDictionary
- Thread-safe CRUD operations for messages
- Implements IMessageService interface

**MessagesController (src/WebSocketApi/Controllers/MessagesController.cs:9)**
- REST API endpoints: GET all messages, GET by id, POST create, DELETE
- Uses dependency injection for IMessageService
- Returns proper HTTP status codes (200, 201, 404)

**WebSocketHandler (src/WebSocketApi/Services/WebSocketHandler.cs:11)**
- Manages WebSocket connections in ConcurrentDictionary
- Broadcasts messages to all connected clients
- Supports protobuf message serialization
- Connection lifecycle management (connect, disconnect)

**Protocol Buffers (src/WebSocketApi/Protos/messages.proto)**
- ChatMessage: User chat messages with id, sender, content, timestamp
- StatusMessage: Connection status updates
- DataMessage: Generic data container with metadata

### REST API Endpoints
- `GET /api/messages` - Retrieve all messages
- `GET /api/messages/{id}` - Retrieve specific message
- `POST /api/messages` - Create new message
- `DELETE /api/messages/{id}` - Delete message

### WebSocket Endpoint
- `ws://localhost:5000/ws` or `wss://localhost:5001/ws`
- Accepts WebSocket connections at `/ws` path
- Broadcasts received messages to all connected clients
- Sends binary protobuf-encoded messages

### Testing Strategy
Tests are located in `tests/WebSocketApi.Tests/` and use:
- **NUnit** for test framework
- **Moq** for mocking dependencies (IMessageService, IWebSocketHandler, ILogger)
- **Arrange-Act-Assert** pattern for test structure

Key test files:
- `Controllers/MessagesControllerTests.cs` - Tests REST API controller with mocked service
- `Services/MessageServiceTests.cs` - Tests in-memory message storage
- `Services/WebSocketHandlerTests.cs` - Tests WebSocket connection management

### Dependency Injection
Services are registered in `Program.cs`:
- `IMessageService` → `MessageService` (Singleton)
- `IWebSocketHandler` → `WebSocketHandler` (Singleton)

Both use singleton lifetime as they maintain in-memory state.

## Protobuf Integration
- Protobuf definitions in `src/WebSocketApi/Protos/*.proto`
- Automatically compiled during build via Grpc.Tools package
- Generated C# classes in `obj/` directory
- Namespace: `WebSocketApi.Messages`

## Development Notes
- The application uses in-memory storage - data is lost on restart
- WebSocket connections are managed in a thread-safe ConcurrentDictionary
- Protobuf messages are sent as binary WebSocket messages
- All async operations use proper async/await patterns
- Logging is configured via appsettings.json (Development mode logs at Debug level)
