using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebSocketApi.Controllers;
using WebSocketApi.Models;
using WebSocketApi.Services;

namespace WebSocketApi.Tests.Controllers;

[TestFixture]
public class MessagesControllerTests
{
    private Mock<IMessageService> _mockMessageService;
    private Mock<ILogger<MessagesController>> _mockLogger;
    private MessagesController _controller;

    [SetUp]
    public void Setup()
    {
        _mockMessageService = new Mock<IMessageService>();
        _mockLogger = new Mock<ILogger<MessagesController>>();
        _controller = new MessagesController(_mockMessageService.Object, _mockLogger.Object);
    }

    [Test]
    public async Task GetAllMessages_ReturnsOkResult_WithListOfMessages()
    {
        // Arrange
        var messages = new List<Message>
        {
            new Message { Id = "1", Sender = "Alice", Content = "Hello" },
            new Message { Id = "2", Sender = "Bob", Content = "Hi there" }
        };
        _mockMessageService.Setup(s => s.GetAllMessagesAsync())
            .ReturnsAsync(messages);

        // Act
        var result = await _controller.GetAllMessages();

        // Assert
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(messages));
        _mockMessageService.Verify(s => s.GetAllMessagesAsync(), Times.Once);
    }

    [Test]
    public async Task GetMessage_WithValidId_ReturnsOkResult_WithMessage()
    {
        // Arrange
        var messageId = "test-id";
        var message = new Message { Id = messageId, Sender = "Alice", Content = "Test" };
        _mockMessageService.Setup(s => s.GetMessageByIdAsync(messageId))
            .ReturnsAsync(message);

        // Act
        var result = await _controller.GetMessage(messageId);

        // Assert
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(message));
        _mockMessageService.Verify(s => s.GetMessageByIdAsync(messageId), Times.Once);
    }

    [Test]
    public async Task GetMessage_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var messageId = "invalid-id";
        _mockMessageService.Setup(s => s.GetMessageByIdAsync(messageId))
            .ReturnsAsync((Message?)null);

        // Act
        var result = await _controller.GetMessage(messageId);

        // Assert
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
        _mockMessageService.Verify(s => s.GetMessageByIdAsync(messageId), Times.Once);
    }

    [Test]
    public async Task CreateMessage_ReturnsCreatedAtAction_WithNewMessage()
    {
        // Arrange
        var request = new CreateMessageRequest { Sender = "Alice", Content = "New message" };
        var createdMessage = new Message
        {
            Id = "new-id",
            Sender = request.Sender,
            Content = request.Content
        };
        _mockMessageService.Setup(s => s.CreateMessageAsync(request))
            .ReturnsAsync(createdMessage);

        // Act
        var result = await _controller.CreateMessage(request);

        // Assert
        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.That(createdResult?.Value, Is.EqualTo(createdMessage));
        Assert.That(createdResult?.ActionName, Is.EqualTo(nameof(MessagesController.GetMessage)));
        _mockMessageService.Verify(s => s.CreateMessageAsync(request), Times.Once);
    }

    [Test]
    public async Task DeleteMessage_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var messageId = "test-id";
        _mockMessageService.Setup(s => s.DeleteMessageAsync(messageId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteMessage(messageId);

        // Assert
        Assert.That(result, Is.TypeOf<NoContentResult>());
        _mockMessageService.Verify(s => s.DeleteMessageAsync(messageId), Times.Once);
    }

    [Test]
    public async Task DeleteMessage_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var messageId = "invalid-id";
        _mockMessageService.Setup(s => s.DeleteMessageAsync(messageId))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteMessage(messageId);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
        _mockMessageService.Verify(s => s.DeleteMessageAsync(messageId), Times.Once);
    }
}
