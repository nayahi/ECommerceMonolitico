namespace ECommerceMonolitico.Utilitarios
{
    public class SharedSystemState
    {
        private bool _systemCorrupted = false;
        private readonly object _lock = new object();
        private DateTime? _corruptionTime = null;
        private string _corruptionReason = "";

        public void CorruptSystem(string reason)
        {
            lock (_lock)
            {
                _systemCorrupted = true;
                _corruptionTime = DateTime.Now;
                _corruptionReason = reason;
                Console.WriteLine($"[CRÍTICO] SISTEMA CORRUPTO: {reason}");
            }
        }

        public void CheckSystemHealth()
        {
            lock (_lock)
            {
                if (_systemCorrupted)
                {
                    throw new SystemCorruptedException($"Sistema corrupto desde {_corruptionTime}: {_corruptionReason}");
                }
            }
        }

        public void ResetSystem()
        {
            lock (_lock)
            {
                _systemCorrupted = false;
                _corruptionTime = null;
                _corruptionReason = "";
                Console.WriteLine("[INFO] Sistema restaurado");
            }
        }

        public bool IsCorrupted => _systemCorrupted;
    }
}
