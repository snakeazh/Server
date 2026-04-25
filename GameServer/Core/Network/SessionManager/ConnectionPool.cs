using System;
using System.Collections.Concurrent;
using GameServer.Core.Network.Abstractions;

namespace GameServer.Core.Network.SessionManager
{
    public class ConnectionPool
    {
        private readonly ConcurrentDictionary<Guid, IConnection> _activeConnections = new();
        
        public int Count => _activeConnections.Count;

        public void AddConnection(IConnection connection)
        {
            _activeConnections[connection.Id] = connection;
            connection.OnDisconnected += () => RemoveConnection(connection.Id);
        }

        public bool RemoveConnection(Guid connectionId) 
            => _activeConnections.TryRemove(connectionId, out _);

        public IConnection GetConnection(Guid connectionId)
            => _activeConnections.TryGetValue(connectionId, out var conn) ? conn : null;

        public void Broadcast(byte[] data)
        {
            foreach (var conn in _activeConnections.Values)
            {
                try { conn.Send(data); }
                catch { /* 记录日志 */ }
            }
        }
    }
}
