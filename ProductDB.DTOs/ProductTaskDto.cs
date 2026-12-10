using System;

namespace ProductDB.DTOs
{
    public class ProductTaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastModified { get; set; }
        public string PayloadJson { get; set; }
        public int RequestedByUserId { get; set; }

        public int? ResultProductId { get; set; }
    }
}