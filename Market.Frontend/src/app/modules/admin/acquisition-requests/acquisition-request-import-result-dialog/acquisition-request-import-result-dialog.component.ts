import { Component, inject, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ImportAcquisitionRequestsResult } from '../../../../api-services/acquisition-requests/acquisition-requests-api.models';

@Component({
  selector: 'app-acquisition-request-import-result-dialog',
  standalone: false,
  templateUrl: './acquisition-request-import-result-dialog.component.html',
  styleUrl: './acquisition-request-import-result-dialog.component.scss'
})
export class AcquisitionRequestImportResultDialogComponent {
  private dialogRef = inject(MatDialogRef<AcquisitionRequestImportResultDialogComponent>);

  constructor(@Inject(MAT_DIALOG_DATA) public data: ImportAcquisitionRequestsResult) {}

  onClose(): void {
    this.dialogRef.close();
  }
}
