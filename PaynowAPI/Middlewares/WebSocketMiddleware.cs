using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PaynowAPI.Objects.Request.Websocket;

public class WebSocketMiddleware
{
    private readonly RequestDelegate _next;
    private readonly WebSocketManager _webSocketManager;

    public WebSocketMiddleware(RequestDelegate next, WebSocketManager webSocketManager)
    {
        _next = next;
        _webSocketManager = webSocketManager;
    }

    public async Task Invoke(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest || context.Request.Path != "/ws")
        {
            await _next(context);
            return;
        }

        string userId = context.Request.Query["userId"];
        string roomId = context.Request.Query["roomId"];

        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(roomId))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("User ID and Room ID are required.");
            return;
        }

        WebSocket webSocket = await context.WebSockets.AcceptWebSocketAsync();

        if (!_webSocketManager.AddConnection(roomId, userId, webSocket))
        {
            context.Response.StatusCode = 409;
            await context.Response.WriteAsync("User already connected in this room.");
            return;
        }

        try
        {
            await HandleMessages(userId, roomId, webSocket);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WebSocket error: {ex.Message}");
        }
        finally
        {
            _webSocketManager.RemoveConnection(roomId, userId);
            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Disconnected", CancellationToken.None);
        }
    }

    private async Task HandleMessages(string userId, string roomId, WebSocket webSocket)
    {
        var buffer = new byte[1024 * 4];
        var keepAliveInterval = TimeSpan.FromMinutes(24*60); // Send a ping every 4 minutes

        while (webSocket.State == WebSocketState.Open)
        {
            var cts = new CancellationTokenSource(keepAliveInterval);
            WebSocketReceiveResult result;
            using var memoryStream = new MemoryStream();

            try
            {
                do
                {
                    result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cts.Token);
                    memoryStream.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                string messageJson = Encoding.UTF8.GetString(memoryStream.ToArray());

                var messageObj = JsonSerializer.Deserialize<WebSocketMessageItemRequest>(messageJson);
                if (messageObj != null)
                {
                    await _webSocketManager.SendMessageToRoom(roomId, userId, messageObj.Message);
                }
            }
            catch (OperationCanceledException)
            {
                // Send a heartbeat ping to keep the connection alive
                if (webSocket.State == WebSocketState.Open)
                {
                    byte[] pingMessage = Encoding.UTF8.GetBytes("ping");
                    await webSocket.SendAsync(new ArraySegment<byte>(pingMessage), WebSocketMessageType.Text, true, CancellationToken.None);
                }
            }
            catch (WebSocketException)
            {
                break; // WebSocket closed
            }
        }
    }




    /*

    private async Task HandleMessages(string userId, string roomId, WebSocket webSocket)
    {
        var buffer = new byte[1024 * 4];

        while (webSocket.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result;
            using var memoryStream = new MemoryStream();

            do
            {
                result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                memoryStream.Write(buffer, 0, result.Count);
            } while (!result.EndOfMessage);

            string messageJson = Encoding.UTF8.GetString(memoryStream.ToArray());

            try
            {
                var messageObj = JsonSerializer.Deserialize<WebSocketMessageItemRequest>(messageJson);
                if (messageObj != null)
                {
                    await _webSocketManager.SendMessageToRoom(roomId, userId, messageObj.Message);
                }
            }
            catch (JsonException)
            {
                Console.WriteLine("Invalid JSON message received.");
            }
        }
    }

    */
}

