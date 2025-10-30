using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApprovalSystem.API.Data;
using ApprovalSystem.API.Interfaces;
using ApprovalSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApprovalSystem.API.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly AppDbContext _context;

        public DocumentRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Document>> GetAllAsync() =>
            await _context.Documents.ToListAsync();

        public async Task<Document?> GetByIdAsync(int id) =>
            await _context.Documents.FindAsync(id);

        public async Task<List<Document>> GetByIdsAsync(List<int> ids) =>
            await _context.Documents.Where(d => ids.Contains(d.Id)).ToListAsync();

        public async Task<bool> UpdateBulkStatusAndReasonAsync(List<int> ids, string newStatus, string reason)
        {
            var documentsToUpdate = await _context.Documents
                .Where(d => ids.Contains(d.Id))
                .ToListAsync();

            foreach (var doc in documentsToUpdate)
            {
                doc.Status = newStatus;
                doc.ApprovalReason = reason;
            }

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}