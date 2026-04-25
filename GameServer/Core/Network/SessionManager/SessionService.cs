using System;
using GameServer.Core.Network.Abstractions;

namespace GameServer.Core.Network.SessionManager
{
    public class SessionService
    {
        private readonly ConnectionPool _connectionPool;

        public SessionService(ConnectionPool pool)
        {
            _connectionPool = pool;
        }

        public void HandleNewConnection(IConnection connection)
        {
            // 基础管理
            _connectionPool.AddConnection(connection);
            Console.WriteLine($"[Session] 新连接: {connection.Id}");

            // 业务钩子
            connection.OnDataReceived += data => 
                Console.WriteLine($"[Session] 收到数据({connection.Id}): {BitConverter.ToString(data)}");

            connection.OnDisconnected += () => 
                Console.WriteLine($"[Session] 连接断开: {connection.Id}");
        }
    }
}
