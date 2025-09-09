namespace ECommerceMonolitico.Utilitarios
{
    public class SystemCorruptedException : Exception
    {
        public SystemCorruptedException(string message) : base(message) { }
    }
}
