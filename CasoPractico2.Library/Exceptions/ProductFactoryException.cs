namespace CasoPractico2.Library.Exceptions;

/// <summary>
/// Único tipo de error que sale del Factory. El worker lo captura, marca la tarea
/// como "error" y guarda Message en Notifications.
/// </summary>
public class ProductFactoryException : Exception
{
    public ProductFactoryException(string message) : base(message) { }
    public ProductFactoryException(string message, Exception inner) : base(message, inner) { }
}
