using ECommerceMonolitico.Utilitarios;

namespace ECommerceMonolitico.Servicios
{
    public class PagoService : IPagoService
    {
        private readonly SharedSystemState _systemState;
        private readonly DatabaseConnectionPool _connectionPool;
        private static readonly List<Task> _runawayTasks = new List<Task>();

        public PagoService(SharedSystemState systemState, DatabaseConnectionPool connectionPool)
        {
            _systemState = systemState;
            _connectionPool = connectionPool;
        }

        public async Task<bool> ProcesarPago(decimal monto, string metodoPago)
        {
            // Verificar si el sistema está corrupto
            _systemState.CheckSystemHealth();

            // Obtener conexión del pool
            var connection = await _connectionPool.GetConnectionAsync();

            try
            {
                // Procesar pago
                await Task.Delay(100);
                return true;
            }
            finally
            {
                _connectionPool.ReleaseConnection(connection);
            }
        }

        public void SimularBugCritico(string tipoBug)
        {
            switch (tipoBug)
            {
                case "memory-leak":
                    SimularMemoryLeak();
                    break;
                case "connection-leak":
                    SimularConnectionLeak();
                    break;
                case "infinite-loop":
                    SimularInfiniteLoop();
                    break;
                case "corrupt-state":
                    SimularCorruptState();
                    break;
                case "poison-pool":
                    SimularPoisonedPool();
                    break;
                default:
                    throw new Exception($"Tipo de bug desconocido: {tipoBug}");
            }
        }

        private void SimularMemoryLeak()
        {
            // Crear objetos grandes que no se liberan
            Task.Run(() =>
            {
                var leakedMemory = new List<byte[]>();
                for (int i = 0; i < 100; i++)
                {
                    leakedMemory.Add(new byte[10 * 1024 * 1024]); // 10MB cada uno
                    Thread.Sleep(100);
                    Console.WriteLine($"[MEMORY LEAK] Memoria consumida: {(i + 1) * 10}MB");

                    if (i > 20)
                    {
                        _systemState.CorruptSystem("Memoria agotada por bug en pagos");
                    }
                }
            });
        }

        private void SimularConnectionLeak()
        {
            // No liberar conexiones a la base de datos
            Task.Run(async () =>
            {
                for (int i = 0; i < 10; i++)
                {
                    await _connectionPool.GetConnectionAsync();
                    // NO liberar la conexión - LEAK!
                    Console.WriteLine($"[CONNECTION LEAK] Conexión {i + 1} fugada");
                    await Task.Delay(500);
                }

                // Después de fugar todas las conexiones, el sistema colapsa
                _systemState.CorruptSystem("Pool de conexiones agotado por bug en pagos");
            });
        }

        private void SimularInfiniteLoop()
        {
            // CPU al 100% bloqueando threads
            Task.Run(() =>
            {
                var threads = new List<Thread>();
                for (int i = 0; i < Environment.ProcessorCount; i++)
                {
                    var thread = new Thread(() =>
                    {
                        Console.WriteLine($"[INFINITE LOOP] Thread {Thread.CurrentThread.ManagedThreadId} bloqueado");
                        while (true)
                        {
                            // Loop infinito consumiendo CPU
                            var waste = Math.Sqrt(new Random().NextDouble());
                        }
                    });
                    thread.Start();
                    threads.Add(thread);
                }

                Thread.Sleep(2000);
                _systemState.CorruptSystem("CPU al 100% por loop infinito en pagos");
            });
        }

        private void SimularCorruptState()
        {
            // Corromper directamente el estado compartido
            Console.WriteLine("[CORRUPT STATE] Corrompiendo estado global del sistema...");
            _systemState.CorruptSystem("Estado corrupto por validación incorrecta en pagos");

            // Además, envenenar el pool de conexiones
            _connectionPool.PoisonPool("Transacción de pago mal formada");
        }

        private void SimularPoisonedPool()
        {
            // Envenenar el pool de conexiones compartido
            _connectionPool.PoisonPool("Query malformada en módulo de pagos");
            _systemState.CorruptSystem("Base de datos inaccesible por bug en pagos");
        }
    }
}
