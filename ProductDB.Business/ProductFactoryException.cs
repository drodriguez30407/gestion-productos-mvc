using System;

namespace ProductDB.Business
{
   
    public class ProductFactoryException : Exception
    {
        public ProductFactoryException(string message) : base(message) { }
        public ProductFactoryException(string message, Exception inner) : base(message, inner) { }
    }
}