using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApprovalSystem.API.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "รออนุมัติ";
        public string? ApprovalReason { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}