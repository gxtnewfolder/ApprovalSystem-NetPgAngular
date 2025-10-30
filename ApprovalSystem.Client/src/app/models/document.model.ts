export interface Document {
  id: number;
  title: string;
  amount: number;
  status: 'รออนุมัติ' | 'อนุมัติ' | 'ไม่อนุมัติ';
  approvalReason: string | null;
  createdDate: Date;
}

export interface BulkApprovalRequest {
  documentIds: number[];
  reason: string;
}