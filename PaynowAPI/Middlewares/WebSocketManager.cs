using PaynowAPI.Objects.Request.Websocket;
using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

public class WebSocketManager
{
    private static ConcurrentDictionary<string, ConcurrentDictionary<string, WebSocket>> _rooms =
        new ConcurrentDictionary<string, ConcurrentDictionary<string, WebSocket>>();

    public bool AddConnection(string roomId, string userId, WebSocket webSocket)
    {
        var room = _rooms.GetOrAdd(roomId, _ => new ConcurrentDictionary<string, WebSocket>());
        return room.TryAdd(userId, webSocket);
    }

    public void RemoveConnection(string roomId, string userId)
    {
        if (_rooms.TryGetValue(roomId, out var room))
        {
            room.TryRemove(userId, out _);
            if (room.IsEmpty) _rooms.TryRemove(roomId, out _);
        }
    }

    public async Task SendMessageToRoom(string roomId, string senderId, string message)
    {
        if (_rooms.TryGetValue(roomId, out var room))
        {
            var chatMessage = new WebSocketMessageItemRequest
            {
                SenderId = senderId,
                Message = message
            };

            string messageJson = JsonSerializer.Serialize(chatMessage);
            byte[] messageBytes = Encoding.UTF8.GetBytes(messageJson);

            foreach (var user in room)
            {
                if (user.Key != senderId && user.Value.State == WebSocketState.Open)
                {
                    await user.Value.SendAsync(new ArraySegment<byte>(messageBytes),
                        WebSocketMessageType.Text, true, CancellationToken.None);
                }
            }
        }
    }
}
