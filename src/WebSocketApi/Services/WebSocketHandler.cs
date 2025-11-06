using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using Google.Protobuf;
using WebSocketApi.Messages;

namespace WebSocketApi.Services;

public class WebSocketHandler : IWebSocketHandler
{
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
    private readonly ILogger<WebSocketHandler> _logger;

    public WebSocketHandler(ILogger<WebSocketHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleWebSocketAsync(WebSocket webSocket, string connectionId)
    {
        _connections.TryAdd(connectionId, webSocket);
        _logger.LogInformation("WebSocket connection established: {ConnectionId}", connectionId);

        // Send welcome message as protobuf
        var welcomeMessage = new StatusMessage
        {
            ConnectionId = connectionId,
            Status = "connected",
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        await SendProtobufMessageAsync(webSocket, welcomeMessage);

        var buffer = new byte[1024 * 4];

        try
        {
            while (webSocket.State == WebSocketState.Open)
            {
                var result = await webSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        CancellationToken.None);
                }
                else
                {
                    // Echo the message back
                    var receivedMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    _logger.LogInformation("Received message from {ConnectionId}: {Message}",
                        connectionId, receivedMessage);

                    // Create a chat message protobuf
                    var chatMessage = new ChatMessage
                    {
                        Id = Guid.NewGuid().ToString(),
                        Sender = connectionId,
                        Content = receivedMessage,
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                    };

                    // Broadcast to all connections
                    await SendMessageToAllAsync(chatMessage.ToByteArray());
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling WebSocket connection {ConnectionId}", connectionId);
        }
        finally
        {
            _connections.TryRemove(connectionId, out _);
            _logger.LogInformation("WebSocket connection closed: {ConnectionId}", connectionId);
        }
    }

    public async Task SendMessageToAllAsync(string message)
    {
        var buffer = Encoding.UTF8.GetBytes(message);
        await SendMessageToAllAsync(buffer);
    }

    private async Task SendMessageToAllAsync(byte[] buffer)
    {
        var tasks = _connections.Values.Select(socket =>
            SendMessageAsync(socket, buffer));

        await Task.WhenAll(tasks);
    }

    public async Task SendMessageToConnectionAsync(string connectionId, string message)
    {
        if (_connections.TryGetValue(connectionId, out var socket))
        {
            var buffer = Encoding.UTF8.GetBytes(message);
            await SendMessageAsync(socket, buffer);
        }
    }

    private async Task SendMessageAsync(WebSocket socket, byte[] buffer)
    {
        if (socket.State == WebSocketState.Open)
        {
            try
            {
                await socket.SendAsync(
                    new ArraySegment<byte>(buffer),
                    WebSocketMessageType.Binary,
                    true,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message to WebSocket");
            }
        }
    }

    private async Task SendProtobufMessageAsync(WebSocket socket, IMessage message)
    {
        var buffer = message.ToByteArray();
        await SendMessageAsync(socket, buffer);
    }

    public int GetActiveConnectionCount()
    {
        return _connections.Count;
    }
}
