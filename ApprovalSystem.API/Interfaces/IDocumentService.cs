using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApprovalSystem.API.Models;

namespace ApprovalSystem.API.Interfaces
{
    public interface IDocumentService
    {
        Task<IEnumerable<Document>> GetAllDocumentsAsync();
        Task<(bool Success, string Message)> ProcessBulkApprovalAsync(List<int> documentIds, string reason);
        Task<(bool Success, string Message)> ProcessBulkRejectionAsync(List<int> documentIds, string reason);
    }
}