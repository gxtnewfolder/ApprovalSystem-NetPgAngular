using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApprovalSystem.API.Data;
using ApprovalSystem.API.Models;

namespace ApprovalSystem.API.Services
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Documents.Any())
            {
                return;
            }

            var staticDate = DateTime.UtcNow.AddDays(-5);

            var documents = new Document[]
            {
            new Document { Title = "รายการ 1 (อนุมัติแล้ว)", Amount = 10000, Status = "อนุมัติ", CreatedDate = staticDate },
            new Document { Title = "รายการ 2 (รออนุมัติ)", Amount = 830000, Status = "รออนุมัติ", CreatedDate = staticDate.AddDays(1) },
            new Document { Title = "รายการ 3 (ไม่อนุมัติแล้ว)", Amount = 5000, Status = "ไม่อนุมัติ", CreatedDate = staticDate.AddDays(2) },
            new Document { Title = "รายการ 4 (รออนุมัติ)", Amount = 20000, Status = "รออนุมัติ", CreatedDate = staticDate.AddDays(3) }
            };

            context.Documents.AddRange(documents);
            context.SaveChanges();
        }
    }
}