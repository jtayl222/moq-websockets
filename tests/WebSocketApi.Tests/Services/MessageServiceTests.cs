using NUnit.Framework;
using WebSocketApi.Models;
using WebSocketApi.Services;

namespace WebSocketApi.Tests.Services;

[TestFixture]
public class MessageServiceTests
{
    private MessageService _service;

    [SetUp]
    public void Setup()
    {
        _service = new MessageService();
    }

    [Test]
    public async Task GetAllMessagesAsync_InitiallyReturnsEmptyList()
    {
        // Act
        var messages = await _service.GetAllMessagesAsync();

        // Assert
        Assert.That(messages, Is.Empty);
    }

    [Test]
    public async Task CreateMessageAsync_AddsMessageToCollection()
    {
        // Arrange
        var request = new CreateMessageRequest
        {
            Sender = "TestUser",
            Content = "Test content"
        };

        // Act
        var createdMessage = await _service.CreateMessageAsync(request);

        // Assert
        Assert.That(createdMessage.Sender, Is.EqualTo(request.Sender));
        Assert.That(createdMessage.Content, Is.EqualTo(request.Content));
        Assert.That(createdMessage.Id, Is.Not.Null.And.Not.Empty);
        Assert.That(createdMessage.Timestamp, Is.GreaterThan(0));
    }

    [Test]
    public async Task GetMessageByIdAsync_ReturnsCreatedMessage()
    {
        // Arrange
        var request = new CreateMessageRequest
        {
            Sender = "TestUser",
            Content = "Test content"
        };
        var createdMessage = await _service.CreateMessageAsync(request);

        // Act
        var retrievedMessage = await _service.GetMessageByIdAsync(createdMessage.Id);

        // Assert
        Assert.That(retrievedMessage, Is.Not.Null);
        Assert.That(retrievedMessage?.Id, Is.EqualTo(createdMessage.Id));
        Assert.That(retrievedMessage?.Sender, Is.EqualTo(createdMessage.Sender));
        Assert.That(retrievedMessage?.Content, Is.EqualTo(createdMessage.Content));
    }

    [Test]
    public async Task GetMessageByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var message = await _service.GetMessageByIdAsync("non-existent-id");

        // Assert
        Assert.That(message, Is.Null);
    }

    [Test]
    public async Task DeleteMessageAsync_RemovesMessage()
    {
        // Arrange
        var request = new CreateMessageRequest
        {
            Sender = "TestUser",
            Content = "Test content"
        };
        var createdMessage = await _service.CreateMessageAsync(request);

        // Act
        var deleteResult = await _service.DeleteMessageAsync(createdMessage.Id);
        var retrievedMessage = await _service.GetMessageByIdAsync(createdMessage.Id);

        // Assert
        Assert.That(deleteResult, Is.True);
        Assert.That(retrievedMessage, Is.Null);
    }

    [Test]
    public async Task DeleteMessageAsync_WithInvalidId_ReturnsFalse()
    {
        // Act
        var result = await _service.DeleteMessageAsync("non-existent-id");

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task GetAllMessagesAsync_ReturnsAllCreatedMessages()
    {
        // Arrange
        var request1 = new CreateMessageRequest { Sender = "User1", Content = "Content1" };
        var request2 = new CreateMessageRequest { Sender = "User2", Content = "Content2" };
        await _service.CreateMessageAsync(request1);
        await _service.CreateMessageAsync(request2);

        // Act
        var messages = await _service.GetAllMessagesAsync();

        // Assert
        Assert.That(messages.Count(), Is.EqualTo(2));
    }
}
