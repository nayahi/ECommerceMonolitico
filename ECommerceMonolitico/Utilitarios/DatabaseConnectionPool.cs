namespace ECommerceMonolitico.Utilitarios
{
    public class DatabaseConnectionPool
    {
        private readonly List<MockConnection> _connections = new List<MockConnection>();
        private readonly SemaphoreSlim _connectionSemaphore;
        private bool _poolPoisoned = false;
        private readonly object _lock = new object();

        public DatabaseConnectionPool()
        {
            // Pool limitado de conexiones (simula conexiones reales a BD)
            _connectionSemaphore = new SemaphoreSlim(10, 10);
            for (int i = 0; i < 10; i++)
            {
                _connections.Add(new MockConnection { Id = i, IsHealthy = true });
            }
        }

        public async Task<MockConnection> GetConnectionAsync()
        {
            if (_poolPoisoned)
            {
                throw new Exception("Pool de conexiones envenenado - Base de datos inaccesible");
            }

            await _connectionSemaphore.WaitAsync();

            lock (_lock)
            {
                var connection = _connections.FirstOrDefault(c => c.IsHealthy);
                if (connection == null)
                {
                    throw new Exception("No hay conexiones disponibles - Sistema colapsado");
                }
                return connection;
            }
        }

        public void ReleaseConnection(MockConnection connection)
        {
            _connectionSemaphore.Release();
        }

        public void PoisonPool(string reason)
        {
            lock (_lock)
            {
                _poolPoisoned = true;
                // Marcar todas las conexiones como no saludables
                foreach (var conn in _connections)
                {
                    conn.IsHealthy = false;
                }
                Console.WriteLine($"[CATÁSTROFE] Pool de conexiones envenenado: {reason}");
            }
        }

        public void LeakConnections(int count)
        {
            lock (_lock)
            {
                // Simular fuga de conexiones - no se liberan
                for (int i = 0; i < Math.Min(count, _connections.Count); i++)
                {
                    _connections[i].IsHealthy = false;
                }
                Console.WriteLine($"[MEMORY LEAK] {count} conexiones fugadas - Quedan {_connections.Count(c => c.IsHealthy)} saludables");
            }
        }

        public void ResetPool()
        {
            lock (_lock)
            {
                _poolPoisoned = false;
                foreach (var conn in _connections)
                {
                    conn.IsHealthy = true;
                }
                Console.WriteLine("[INFO] Pool de conexiones restaurado");
            }
        }
    }

    public class MockConnection
    {
        public int Id { get; set; }
        public bool IsHealthy { get; set; }
    }
}
