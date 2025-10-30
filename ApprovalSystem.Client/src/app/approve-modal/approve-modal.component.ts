import { Component, inject } from '@angular/core';
import {
  MatDialogRef,
  MAT_DIALOG_DATA,
  MatDialogTitle,
  MatDialogContent,
  MatDialogActions,
} from '@angular/material/dialog';
import {
  FormBuilder,
  ReactiveFormsModule,
  FormGroup,
  Validators,
} from '@angular/forms';
import { DocumentService } from '../services/document.service';
import { BulkApprovalRequest, Document } from '../models/document.model';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-approve-modal',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogTitle,
    MatDialogContent,
    MatDialogActions,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
  ],
  templateUrl: './approve-modal.component.html',
  styleUrl: './approve-modal.component.css',
})
export class ApproveModalComponent {
  form: FormGroup;
  data: { documents: Document[], action: 'approve' | 'reject' } = inject(MAT_DIALOG_DATA);

  private dialogRef = inject(MatDialogRef<ApproveModalComponent>);
  private fb = inject(FormBuilder);
  private documentService = inject(DocumentService);

  constructor() {
    this.form = this.fb.group({
      reason: ['', Validators.required],
    });
  }

  onConfirm(): void {
    if (this.form.valid) {
      const request: BulkApprovalRequest = {
        documentIds: this.data.documents.map(d => d.id),
        reason: this.form.value.reason
      };
      
      this.documentService.approveDocuments(request).subscribe({
        next: () => this.dialogRef.close(true),
        error: (err) => {
          alert(`เกิดข้อผิดพลาด: ${err.error?.Message || 'ไม่สามารถติดต่อ API ได้'}`);
          this.dialogRef.close(false); 
        }
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
