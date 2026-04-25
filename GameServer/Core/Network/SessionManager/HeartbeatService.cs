using System;
using System.Threading;
using System.Threading.Tasks;

namespace GameServer.Core.Network.SessionManager
{
    public class HeartbeatService : IDisposable
    {
        private readonly ConnectionPool _pool;
        private readonly Timer _timer;
        private const int CheckInterval = 5000; // 5秒检测一次

        public HeartbeatService(ConnectionPool pool)
        {
            _pool = pool;
            _timer = new Timer(CheckHeartbeats, null, CheckInterval, CheckInterval);
        }

        private void CheckHeartbeats(object _)
        {
            // 实际项目中应检查最后活跃时间
            Console.WriteLine($"[Heartbeat] 当前活跃连接数: {_pool.Count}");
        }

        public void Dispose() => _timer?.Dispose();
    }
}
