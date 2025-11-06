using System.Net.WebSockets;

namespace WebSocketApi.Services;

public interface IWebSocketHandler
{
    Task HandleWebSocketAsync(WebSocket webSocket, string connectionId);
    Task SendMessageToAllAsync(string message);
    Task SendMessageToConnectionAsync(string connectionId, string message);
    int GetActiveConnectionCount();
}
