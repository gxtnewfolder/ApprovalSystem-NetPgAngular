using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApprovalSystem.API.Models;

namespace ApprovalSystem.API.Interfaces
{
    public interface IDocumentRepository
    {
        Task<IEnumerable<Document>> GetAllAsync();
        Task<Document?> GetByIdAsync(int id);
        Task<List<Document>> GetByIdsAsync(List<int> ids);
        Task<bool> UpdateBulkStatusAndReasonAsync(List<int> ids, string status, string reason);
    }
}