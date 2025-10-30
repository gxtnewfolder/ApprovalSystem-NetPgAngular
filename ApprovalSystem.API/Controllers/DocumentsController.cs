using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using ApprovalSystem.API.DTOs;
using ApprovalSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ApprovalSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : Controller
    {
        private readonly ILogger<DocumentsController> _logger;
        private readonly IDocumentService _service;

        public DocumentsController(ILogger<DocumentsController> logger, IDocumentService service)
        {
            _logger = logger;
            _service = service;
        }

        // GET: api/Documents (IT 03-1)
        [HttpGet]
        public async Task<IActionResult> GetDocuments()
        {
            var documents = await _service.GetAllDocumentsAsync();
            return Ok(documents);
        }

        // POST: api/Documents/approve (Bulk หรือ Single)
        [HttpPost("approve")]
        public async Task<IActionResult> ApproveDocument([FromBody] BulkApprovalRequest request)
        {
            var result = await _service.ProcessBulkApprovalAsync(request.DocumentIds, request.Reason);
            if (!result.Success)
            {
                return BadRequest(new { Message = result.Message });
            }
            return NoContent();
        }

        // POST: api/Documents/reject (Bulk หรือ Single)
        [HttpPost("reject")]
        public async Task<IActionResult> RejectDocument([FromBody] BulkApprovalRequest request)
        {
            var result = await _service.ProcessBulkRejectionAsync(request.DocumentIds, request.Reason);
            if (!result.Success)
            {
                return BadRequest(new { Message = result.Message });
            }
            return NoContent();
        }
    }
}