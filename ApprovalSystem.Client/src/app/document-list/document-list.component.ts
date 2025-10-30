import { Component, OnInit, inject } from '@angular/core';
import { Document } from '../models/document.model';
import { DocumentService } from '../services/document.service';
import { MatDialog } from '@angular/material/dialog';
import { ApproveModalComponent } from '../approve-modal/approve-modal.component';
import { RejectModalComponent } from '../reject-modal/reject-modal.component';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTooltipModule } from '@angular/material/tooltip';
import { SelectionModel } from '@angular/cdk/collections';

@Component({
  selector: 'app-document-list',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatTableModule, MatIconModule, MatCheckboxModule, MatTooltipModule],
  templateUrl: './document-list.component.html',
  styleUrl: './document-list.component.css',
})
export class DocumentListComponent implements OnInit {
  documents: Document[] = [];
  displayedColumns: string[] = ['select', 'title', 'amount', 'reason', 'status', 'actions']; 
  
  selection = new SelectionModel<Document>(true, []);

  private documentService = inject(DocumentService);
  private dialog = inject(MatDialog);

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.documentService.getDocuments().subscribe({
      next: (data) => this.documents = data,
      error: (err) => console.error('Failed to load documents', err),
    });
  }

  isAllSelected() {
    const numSelected = this.selection.selected.length;
    const numRows = this.documents.filter(d => d.status === 'รออนุมัติ').length;
    return numSelected === numRows;
  }

  masterToggle() {
    this.isAllSelected() 
      ? this.selection.clear()
      : this.documents.filter(d => d.status === 'รออนุมัติ').forEach(row => this.selection.select(row));
  }

  openBulkApprovalModal(action: 'approve' | 'reject'): void {
    if (this.selection.isEmpty()) return;

    const selectedDocuments = this.selection.selected;
    
    const dialogRef = action === 'approve'
      ? this.dialog.open(ApproveModalComponent, {
          width: '400px',
          data: { documents: selectedDocuments, action: action }
        })
      : this.dialog.open(RejectModalComponent, {
          width: '400px',
          data: { documents: selectedDocuments, action: action }
        });

    dialogRef.afterClosed().subscribe(result => {
      if (result === true) {
        this.selection.clear();
        this.loadDocuments();
      }
    });
  }

  openSingleActionModal(document: Document, action: 'approve' | 'reject'): void {
    if (document.status !== 'รออนุมัติ') return;
    
    const dialogRef = action === 'approve'
      ? this.dialog.open(ApproveModalComponent, {
          width: '400px',
          data: { documents: [document], action: action }
        })
      : this.dialog.open(RejectModalComponent, {
          width: '400px',
          data: { documents: [document], action: action }
        });
      
    dialogRef.afterClosed().subscribe(result => {
      if (result === true) {
        this.loadDocuments();
      }
    });
  }

  isActionEnabled(document: Document): boolean {
      return document.status === 'รออนุมัติ';
  }
}
