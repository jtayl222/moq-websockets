# Testing WebSockets in C#: A Guide for Node.js Developers

> A practical demonstration of unit testing WebSocket applications in C# using Moq and NUnit, with comparisons to Node.js patterns.

If you're a Node.js developer looking to understand how WebSocket testing works in C#, this project serves as a comprehensive reference. We'll explore dependency injection, mocking strategies, and testing patterns that differ significantly from the Node.js ecosystem.

## Why This Project Exists

Testing WebSockets is challenging in any language. In Node.js, you might use `ws` or `socket.io` with tools like `jest` or `sinon` for mocking. C# takes a fundamentally different approach through **interfaces, dependency injection, and compile-time type safety**. This project demonstrates those patterns in a realistic scenario.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Familiarity with Node.js/Express and WebSockets
- Basic understanding of async/await patterns

## Quick Start

```bash
# Restore dependencies (like npm install)
dotnet restore

# Build the solution (like npm run build)
dotnet build

# Run tests (like npm test)
dotnet test

# Run the application (like npm start)
dotnet run --project src/WebSocketApi/WebSocketApi.csproj
```

**Application URLs:**
- Swagger UI: https://localhost:5001/swagger
- REST API: https://localhost:5001/api/messages
- WebSocket: wss://localhost:5001/ws

## Key Differences from Node.js

### 1. Dependency Injection (DI) is Built-In

**Node.js approach:**
```javascript
// Typically pass dependencies manually or use a DI container library
class WebSocketHandler {
  constructor(logger) {
    this.logger = logger;
  }
}
```

**C# approach:**
```csharp
// DI is first-class in ASP.NET Core
public class WebSocketHandler : IWebSocketHandler {
    private readonly ILogger<WebSocketHandler> _logger;

    public WebSocketHandler(ILogger<WebSocketHandler> logger) {
        _logger = logger;
    }
}

// Register in Program.cs
builder.Services.AddSingleton<IWebSocketHandler, WebSocketHandler>();
```

### 2. Interface-Based Design Enables Easy Mocking

**Key insight:** In C#, you create interfaces for everything you want to test. This is less common in JavaScript/TypeScript.

**See:** `src/WebSocketApi/Services/IWebSocketHandler.cs:6`

```csharp
public interface IWebSocketHandler {
    Task HandleWebSocketAsync(WebSocket webSocket, string connectionId);
    Task SendMessageToAllAsync(string message);
    int GetActiveConnectionCount();
}
```

This interface makes the implementation mockable without mocking the actual WebSocket class.

### 3. Moq vs. Sinon/Jest Mocks

**Node.js (Jest):**
```javascript
const mockWebSocket = {
  send: jest.fn(),
  on: jest.fn(),
  readyState: WebSocket.OPEN
};
```

**C# (Moq):**
```csharp
var mockHandler = new Mock<IWebSocketHandler>();
mockHandler.Setup(h => h.GetActiveConnectionCount())
    .Returns(5);
mockHandler.Verify(h => h.SendMessageToAllAsync(It.IsAny<string>()), Times.Once);
```

**Key difference:** Moq uses a fluent API with `Setup()` for defining behavior and `Verify()` for assertions. It's strongly-typed, so you get compile-time errors if you mock incorrectly.

## Testing Patterns Demonstrated

### Pattern 1: Testing Without Mocking WebSocket Directly

**The Challenge:** WebSocket is a concrete class in .NET that's difficult to mock directly (similar to Node.js).

**The Solution:** Abstract WebSocket operations behind an interface.

**See:** `tests/WebSocketApi.Tests/Services/WebSocketHandlerTests.cs:10`

```csharp
[Test]
public void GetActiveConnectionCount_InitiallyReturnsZero() {
    // Act
    var count = _handler.GetActiveConnectionCount();

    // Assert
    Assert.That(count, Is.EqualTo(0));
}
```

We test the **behavior** of our handler without needing a real WebSocket connection. The handler maintains connection state internally using `ConcurrentDictionary<string, WebSocket>`.

### Pattern 2: Mocking Service Dependencies

**Node.js approach:** You might mock at the module level using Jest's `jest.mock()`.

**C# approach:** Mock interfaces and inject them via constructor.

**See:** `tests/WebSocketApi.Tests/Controllers/MessagesControllerTests.cs:11`

```csharp
[SetUp]
public void Setup() {
    _mockMessageService = new Mock<IMessageService>();
    _mockLogger = new Mock<ILogger<MessagesController>>();
    _controller = new MessagesController(_mockMessageService.Object, _mockLogger.Object);
}

[Test]
public async Task CreateMessage_ReturnsCreatedAtAction_WithNewMessage() {
    // Arrange
    var request = new CreateMessageRequest { Sender = "Alice", Content = "New message" };
    var createdMessage = new Message { Id = "new-id", Sender = "Alice", Content = "New message" };

    _mockMessageService.Setup(s => s.CreateMessageAsync(request))
        .ReturnsAsync(createdMessage);

    // Act
    var result = await _controller.CreateMessage(request);

    // Assert
    Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
    _mockMessageService.Verify(s => s.CreateMessageAsync(request), Times.Once);
}
```

### Pattern 3: Arrange-Act-Assert (AAA)

C# test conventions heavily favor the AAA pattern (similar to Given-When-Then):

```csharp
[Test]
public async Task Example() {
    // Arrange - Set up test data and mocks
    var mockService = new Mock<IService>();
    mockService.Setup(s => s.DoSomething()).ReturnsAsync("result");

    // Act - Execute the code under test
    var result = await controller.PerformAction();

    // Assert - Verify the outcome
    Assert.That(result, Is.EqualTo("expected"));
    mockService.Verify(s => s.DoSomething(), Times.Once);
}
```

## Testing WebSocket Connections: The Hard Parts

### Challenge 1: Testing Concurrent Connections

**Implementation:** `src/WebSocketApi/Services/WebSocketHandler.cs:14`

The handler uses `ConcurrentDictionary<string, WebSocket>` to manage multiple connections (similar to a `Map` in Node.js but thread-safe).

```csharp
private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
```

**Testing strategy:** Test the observable behavior (connection counts, message delivery) without creating real WebSocket connections.

### Challenge 2: Testing Async Operations

Both Node.js and C# use async/await, but testing differs:

**Node.js (Jest):**
```javascript
test('sends message to all connections', async () => {
  await handler.sendToAll('test message');
  expect(mockSocket.send).toHaveBeenCalled();
});
```

**C# (NUnit):**
```csharp
[Test]
public async Task SendMessageToAllAsync_WithNoConnections_DoesNotThrow() {
    // Arrange
    var message = "test message";

    // Act & Assert
    Assert.DoesNotThrowAsync(async () =>
        await _handler.SendMessageToAllAsync(message));
}
```

NUnit requires explicit `async Task` return type and uses `Assert.DoesNotThrowAsync` for testing exception behavior.

### Challenge 3: Testing Error Conditions

**See:** `tests/WebSocketApi.Tests/Services/WebSocketHandlerTests.cs:32`

```csharp
[Test]
public async Task SendMessageToConnectionAsync_WithInvalidConnectionId_DoesNotThrow() {
    var invalidConnectionId = "non-existent-connection";
    var message = "test message";

    Assert.DoesNotThrowAsync(async () =>
        await _handler.SendMessageToConnectionAsync(invalidConnectionId, message));
}
```

This tests graceful failure handling—a critical aspect of WebSocket reliability.

## Project Architecture

```
websocket/
├── src/WebSocketApi/
│   ├── Controllers/              # Like Express routes
│   │   └── MessagesController.cs
│   ├── Services/                 # Business logic (like service layer in Node)
│   │   ├── IMessageService.cs    # Interface for DI
│   │   ├── MessageService.cs
│   │   ├── IWebSocketHandler.cs
│   │   └── WebSocketHandler.cs
│   ├── Models/                   # DTOs (Data Transfer Objects)
│   │   └── Message.cs
│   ├── Protos/                   # Protocol Buffer schemas
│   │   └── messages.proto
│   └── Program.cs                # App entry point (like index.js/app.js)
│
└── tests/WebSocketApi.Tests/
    ├── Controllers/              # Controller unit tests
    │   └── MessagesControllerTests.cs
    └── Services/                 # Service unit tests
        ├── MessageServiceTests.cs
        └── WebSocketHandlerTests.cs
```

## REST API Endpoints

Standard CRUD operations for message management:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/messages` | Get all messages |
| GET | `/api/messages/{id}` | Get message by ID |
| POST | `/api/messages` | Create new message |
| DELETE | `/api/messages/{id}` | Delete message |

**Example POST body:**
```json
{
  "sender": "Alice",
  "content": "Hello, World!"
}
```

## WebSocket Implementation

**Connect to:** `wss://localhost:5001/ws`

The WebSocket endpoint broadcasts messages to all connected clients using Protocol Buffers for serialization.

**JavaScript client example:**
```javascript
const ws = new WebSocket('wss://localhost:5001/ws');

ws.onopen = () => {
    console.log('Connected');
    ws.send('Hello from browser!');
};

ws.onmessage = (event) => {
    // Messages are protobuf-encoded binary
    console.log('Received binary message:', event.data);
};
```

**Key implementation details:**
- Connection lifecycle managed in `HandleWebSocketAsync()` - See: `src/WebSocketApi/Services/WebSocketHandler.cs:23`
- Binary messages (protobuf) sent via `WebSocketMessageType.Binary`
- Thread-safe connection storage using `ConcurrentDictionary`

## Interesting C# Nuances for Node.js Developers

### 1. Explicit Interface Implementation

Every public contract is defined as an interface first. This might feel verbose coming from JavaScript, but it makes testing dramatically easier.

### 2. Strong Typing Everywhere

```csharp
public async Task<ActionResult<Message>> GetMessage(string id)
```

The return type `ActionResult<Message>` is explicit. You can't accidentally return the wrong type. TypeScript has similar benefits, but C# enforces this at compile time with no escape hatches.

### 3. `[SetUp]` vs `beforeEach()`

NUnit uses attributes (annotations) rather than function calls:

```csharp
[SetUp]
public void Setup() {
    // Runs before each test
}

[TearDown]
public void Teardown() {
    // Runs after each test
}
```

### 4. Singleton Services

In Node.js, you might create a single instance manually. In ASP.NET Core:

```csharp
builder.Services.AddSingleton<IWebSocketHandler, WebSocketHandler>();
```

This creates **one instance** shared across all requests—perfect for maintaining WebSocket connections.

### 5. No `npm run` Scripts

C# uses project files (`.csproj`) instead of `package.json`. All commands are standardized:
- `dotnet build` - Compile
- `dotnet test` - Run tests
- `dotnet run` - Start application

## Running Tests

```bash
# Run all tests (17 tests included)
dotnet test

# Run specific test class
dotnet test --filter "FullyQualifiedName~MessagesControllerTests"

# Run single test
dotnet test --filter "FullyQualifiedName~GetActiveConnectionCount_InitiallyReturnsZero"

# With detailed output
dotnet test --verbosity normal

# With code coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Test Coverage

All 17 tests pass and cover:

✅ **Controller Tests** - REST API endpoints with mocked services
✅ **Service Tests** - Business logic and in-memory storage
✅ **WebSocket Tests** - Connection management and message broadcasting
✅ **Error Cases** - Invalid IDs, missing connections, edge cases
✅ **Async Operations** - Proper async/await testing patterns

## Protocol Buffers Integration

**Why protobuf?** Efficient binary serialization (smaller than JSON, faster to parse).

**Schema:** `src/WebSocketApi/Protos/messages.proto`

```protobuf
message ChatMessage {
  string id = 1;
  string sender = 2;
  string content = 3;
  int64 timestamp = 4;
}
```

Protobuf files are compiled automatically during build (via `Grpc.Tools` package) into C# classes.

## Key Takeaways for Node.js Developers

1. **Interface-first design** makes testing straightforward—embrace it
2. **Dependency Injection is built-in**—no need for external DI containers
3. **Moq's fluent API** is powerful once you understand `Setup()` and `Verify()`
4. **Type safety catches bugs at compile time**—no more `TypeError` in production
5. **Testing patterns are explicit**—AAA pattern, attributes, and strong typing guide you

## Further Exploration

- Modify `WebSocketHandler` to add authentication
- Extend tests to verify protobuf message serialization
- Add integration tests using `WebApplicationFactory`
- Implement connection limits and rate limiting
- Add broadcast to specific user groups/rooms

## Technologies

- **.NET 8** - Latest LTS version of .NET
- **ASP.NET Core** - Web framework (like Express.js)
- **NUnit** - Testing framework (like Jest/Mocha)
- **Moq** - Mocking library (like Sinon)
- **Protocol Buffers** - Binary serialization format
- **Swagger/OpenAPI** - API documentation

## Contributing

This is a learning resource. Feel free to fork and experiment!

## License

MIT
