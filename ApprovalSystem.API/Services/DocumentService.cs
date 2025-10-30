using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApprovalSystem.API.Interfaces;
using ApprovalSystem.API.Models;

namespace ApprovalSystem.API.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _repository;

        public DocumentService(IDocumentRepository repository) => _repository = repository;

        public Task<IEnumerable<Document>> GetAllDocumentsAsync() => _repository.GetAllAsync();

        public async Task<(bool Success, string Message)> ProcessBulkApprovalAsync(List<int> documentIds, string reason)
        {
            var documents = await _repository.GetByIdsAsync(documentIds);

            if (documents.Count != documentIds.Count)
            {
                return (false, "ไม่พบรายการเอกสารครบตามจำนวนที่ระบุ");
            }

            var nonPendingCount = documents.Count(d => d.Status != "รออนุมัติ");
            if (nonPendingCount > 0)
            {
                return (false, $"มี {nonPendingCount} รายการที่ดำเนินการไปแล้ว การอนุมัติถูกยกเลิก");
            }

            bool success = await _repository.UpdateBulkStatusAndReasonAsync(documentIds, "อนุมัติ", reason);
            return success ? (true, "") : (false, "เกิดข้อผิดพลาดในการอัพเดทฐานข้อมูล");
        }

        public async Task<(bool Success, string Message)> ProcessBulkRejectionAsync(List<int> documentIds, string reason)
        {
            var documents = await _repository.GetByIdsAsync(documentIds);

            if (documents.Count != documentIds.Count)
            {
                return (false, "ไม่พบรายการเอกสารครบตามจำนวนที่ระบุ");
            }

            var nonPendingCount = documents.Count(d => d.Status != "รออนุมัติ");
            if (nonPendingCount > 0)
            {
                return (false, $"มี {nonPendingCount} รายการที่ดำเนินการไปแล้ว การไม่อนุมัติถูกยกเลิก");
            }

            bool success = await _repository.UpdateBulkStatusAndReasonAsync(documentIds, "ไม่อนุมัติ", reason);
            return success ? (true, "") : (false, "เกิดข้อผิดพลาดในการอัพเดทฐานข้อมูล");
        }
    }
}