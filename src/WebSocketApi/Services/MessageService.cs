using System.Collections.Concurrent;
using WebSocketApi.Models;

namespace WebSocketApi.Services;

public class MessageService : IMessageService
{
    private readonly ConcurrentDictionary<string, Message> _messages = new();

    public Task<IEnumerable<Message>> GetAllMessagesAsync()
    {
        return Task.FromResult(_messages.Values.AsEnumerable());
    }

    public Task<Message?> GetMessageByIdAsync(string id)
    {
        _messages.TryGetValue(id, out var message);
        return Task.FromResult(message);
    }

    public Task<Message> CreateMessageAsync(CreateMessageRequest request)
    {
        var message = new Message
        {
            Id = Guid.NewGuid().ToString(),
            Sender = request.Sender,
            Content = request.Content,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        _messages.TryAdd(message.Id, message);
        return Task.FromResult(message);
    }

    public Task<bool> DeleteMessageAsync(string id)
    {
        return Task.FromResult(_messages.TryRemove(id, out _));
    }
}
