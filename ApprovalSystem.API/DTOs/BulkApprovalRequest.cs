using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApprovalSystem.API.DTOs
{
    public class BulkApprovalRequest
    {
        public List<int> DocumentIds { get; set; } = new List<int>();
        public string Reason { get; set; } = string.Empty;
    }
}