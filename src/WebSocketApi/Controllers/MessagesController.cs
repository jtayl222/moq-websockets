using Microsoft.AspNetCore.Mvc;
using WebSocketApi.Models;
using WebSocketApi.Services;

namespace WebSocketApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(IMessageService messageService, ILogger<MessagesController> logger)
    {
        _messageService = messageService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Message>>> GetAllMessages()
    {
        _logger.LogInformation("Getting all messages");
        var messages = await _messageService.GetAllMessagesAsync();
        return Ok(messages);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetMessage(string id)
    {
        _logger.LogInformation("Getting message with id: {Id}", id);
        var message = await _messageService.GetMessageByIdAsync(id);

        if (message == null)
        {
            return NotFound();
        }

        return Ok(message);
    }

    [HttpPost]
    public async Task<ActionResult<Message>> CreateMessage(CreateMessageRequest request)
    {
        _logger.LogInformation("Creating new message from sender: {Sender}", request.Sender);
        var message = await _messageService.CreateMessageAsync(request);
        return CreatedAtAction(nameof(GetMessage), new { id = message.Id }, message);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMessage(string id)
    {
        _logger.LogInformation("Deleting message with id: {Id}", id);
        var result = await _messageService.DeleteMessageAsync(id);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
