namespace ECommerceMonolitico.Utilitarios
{
    public class PerformanceSimulator
    {
        private static int _activeSearches = 0;
        private static readonly object _lock = new object();
        private static readonly SemaphoreSlim _resourcePool = new SemaphoreSlim(10, 10);
        private static DateTime _lastHeavyOperation = DateTime.MinValue;
        private static readonly List<Task> _backgroundTasks = new List<Task>();

        // Simula que las búsquedas consumen recursos compartidos del sistema
        public async Task SimularCargaPesada()
        {
            lock (_lock)
            {
                _activeSearches++;
                _lastHeavyOperation = DateTime.Now;
            }

            try
            {
                // Consumir recursos del pool compartido
                await _resourcePool.WaitAsync();

                // Simular procesamiento pesado de CPU
                var endTime = DateTime.Now.AddMilliseconds(500 + (_activeSearches * 200));
                var numbers = new List<double>();

                while (DateTime.Now < endTime)
                {
                    // Operación intensiva de CPU
                    for (int i = 0; i < 10000; i++)
                    {
                        numbers.Add(Math.Sqrt(i) * Math.PI);
                        if (numbers.Count > 1000) numbers.Clear();
                    }

                    // Simular consumo de memoria
                    var tempArray = new byte[1024 * 1024 * (_activeSearches > 5 ? 10 : 5)]; // 5-10 MB
                    await Task.Delay(10);
                }

                // Si hay muchas búsquedas activas, iniciar tareas en background que consuman recursos
                if (_activeSearches > 2)
                {
                    _ = Task.Run(async () =>
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            await Task.Delay(100);
                            // Consumo adicional de CPU
                            var waste = Enumerable.Range(0, 100000)
                                .Select(x => Math.Sqrt(x))
                                .ToList();
                        }
                    });
                }

                Console.WriteLine($"[SIMULACIÓN] Búsquedas activas: {_activeSearches}, Delay aplicado: {500 + (_activeSearches * 200)}ms");
            }
            finally
            {
                _resourcePool.Release();
                lock (_lock)
                {
                    _activeSearches--;
                }
            }
        }

        // Este método afecta TODAS las operaciones, no solo las búsquedas
        public async Task AplicarDegradacionGlobal()
        {
            int currentActiveSearches;
            TimeSpan timeSinceLastHeavy;

            lock (_lock)
            {
                currentActiveSearches = _activeSearches;
                timeSinceLastHeavy = DateTime.Now - _lastHeavyOperation;
            }

            // Si hay búsquedas activas o hubo una recientemente, degradar TODO
            if (currentActiveSearches > 0 || timeSinceLastHeavy.TotalSeconds < 5)
            {
                // Esperar proporcionalmente a la carga
                var globalDelay = currentActiveSearches * 300;

                // Reducir el pool de recursos disponibles
                if (currentActiveSearches > 2)
                {
                    await _resourcePool.WaitAsync();
                    try
                    {
                        await Task.Delay(globalDelay);

                        // Simular contención de recursos
                        var wasteTime = DateTime.Now.AddMilliseconds(100);
                        while (DateTime.Now < wasteTime)
                        {
                            var waste = Math.Sqrt(new Random().NextDouble());
                        }
                    }
                    finally
                    {
                        _resourcePool.Release();
                    }
                }
                else
                {
                    await Task.Delay(Math.Min(globalDelay, 500));
                }

                Console.WriteLine($"[DEGRADACIÓN GLOBAL] Aplicada a operación normal. Delay: {globalDelay}ms");
            }
        }

        public void ResetCounter()
        {
            lock (_lock)
            {
                _activeSearches = 0;
                _lastHeavyOperation = DateTime.MinValue;
            }
            Console.WriteLine("[RESET] Sistema reiniciado");
        }

        public int GetActiveSearchCount()
        {
            lock (_lock)
            {
                return _activeSearches;
            }
        }
    }
    //Solo degrada las busquedas
    //public class PerformanceSimulator
    //{
    //    private static int _requestCount = 0;

    //    public async Task SimularCargaPesada()
    //    {
    //        _requestCount++;

    //        // Simular degradación con múltiples requests
    //        if (_requestCount > 5)
    //        {
    //            var delay = Math.Min(_requestCount * 200, 5000);
    //            Console.WriteLine($"[SIMULACIÓN] Sistema degradado. Delay: {delay}ms");
    //            await Task.Delay(delay);
    //        }
    //        else
    //        {
    //            await Task.Delay(100);
    //        }
    //    }

    //    public void ResetCounter()
    //    {
    //        _requestCount = 0;
    //    }
    //}
}
