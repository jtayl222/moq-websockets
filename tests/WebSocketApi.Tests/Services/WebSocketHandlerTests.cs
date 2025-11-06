using System.Net.WebSockets;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebSocketApi.Services;

namespace WebSocketApi.Tests.Services;

[TestFixture]
public class WebSocketHandlerTests
{
    private Mock<ILogger<WebSocketHandler>> _mockLogger;
    private WebSocketHandler _handler;

    [SetUp]
    public void Setup()
    {
        _mockLogger = new Mock<ILogger<WebSocketHandler>>();
        _handler = new WebSocketHandler(_mockLogger.Object);
    }

    [Test]
    public void GetActiveConnectionCount_InitiallyReturnsZero()
    {
        // Act
        var count = _handler.GetActiveConnectionCount();

        // Assert
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public async Task SendMessageToConnectionAsync_WithInvalidConnectionId_DoesNotThrow()
    {
        // Arrange
        var invalidConnectionId = "non-existent-connection";
        var message = "test message";

        // Act & Assert
        Assert.DoesNotThrowAsync(async () =>
            await _handler.SendMessageToConnectionAsync(invalidConnectionId, message));
    }

    [Test]
    public async Task SendMessageToAllAsync_WithNoConnections_DoesNotThrow()
    {
        // Arrange
        var message = "test message";

        // Act & Assert
        Assert.DoesNotThrowAsync(async () =>
            await _handler.SendMessageToAllAsync(message));
    }

    [Test]
    public void Constructor_InitializesWithLogger()
    {
        // Arrange & Act
        var handler = new WebSocketHandler(_mockLogger.Object);

        // Assert
        Assert.That(handler, Is.Not.Null);
        Assert.That(handler.GetActiveConnectionCount(), Is.EqualTo(0));
    }
}
