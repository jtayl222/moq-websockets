using WebSocketApi.Models;

namespace WebSocketApi.Services;

public interface IMessageService
{
    Task<IEnumerable<Message>> GetAllMessagesAsync();
    Task<Message?> GetMessageByIdAsync(string id);
    Task<Message> CreateMessageAsync(CreateMessageRequest request);
    Task<bool> DeleteMessageAsync(string id);
}
