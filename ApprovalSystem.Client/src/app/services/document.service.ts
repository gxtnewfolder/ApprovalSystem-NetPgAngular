import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Document, BulkApprovalRequest } from '../models/document.model';

@Injectable({
  providedIn: 'root'
})
export class DocumentService {
  private apiUrl = 'http://localhost:5010/api/documents'; 
  private http = inject(HttpClient);

  getDocuments(): Observable<Document[]> {
    return this.http.get<Document[]>(this.apiUrl);
  }

  // POST /api/documents/approve (Bulk Endpoint)
  approveDocuments(request: BulkApprovalRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/approve`, request);
  }

  // POST /api/documents/reject (Bulk Endpoint)
  rejectDocuments(request: BulkApprovalRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/reject`, request);
  }
}
