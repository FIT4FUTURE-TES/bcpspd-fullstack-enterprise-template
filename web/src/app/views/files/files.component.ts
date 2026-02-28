import { Component, computed, ElementRef, inject, OnInit, signal, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FileService, FileItem } from '../../core/services/file.service';
import { ToastService } from '../../shared/services/toast.service';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';
import { FileSizePipe } from '../../shared/pipes/file-size.pipe';
import { FileIconPipe } from '../../shared/pipes/file-icon.pipe';

@Component({
  selector: 'app-files',
  standalone: true,
  imports: [CommonModule, PaginationComponent, EmptyStateComponent, ConfirmDialogComponent, FileSizePipe, FileIconPipe],
  templateUrl: './files.component.html',
  styleUrl: './files.component.css',
})
export class FilesComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  private fileService = inject(FileService);
  private toast       = inject(ToastService);

  // File list state
  files      = signal<FileItem[]>([]);
  totalFiles = signal(0);
  page       = signal(1);
  readonly pageSize = 20;
  isLoading  = signal(false);
  listError  = signal<string | null>(null);

  // Upload state
  isDragging    = signal(false);
  isUploading   = signal(false);
  uploadFileName = signal<string | null>(null);
  uploadPct     = signal(0);

  // Confirm delete
  deleteTarget = signal<FileItem | null>(null);
  pendingAction = signal<string | null>(null);

  readonly totalPages = computed(() => Math.ceil(this.totalFiles() / this.pageSize));

  ngOnInit(): void { this.loadFiles(); }

  loadFiles(): void {
    this.isLoading.set(true);
    this.listError.set(null);
    this.fileService.list(this.page(), this.pageSize).subscribe({
      next: res => { this.files.set(res.items); this.totalFiles.set(res.totalCount); this.isLoading.set(false); },
      error: () => { this.listError.set('Failed to load files.'); this.isLoading.set(false); }
    });
  }

  // ── Drag-drop ──────────────────────────────────────────────────
  onDragOver(e: DragEvent): void  { e.preventDefault(); this.isDragging.set(true); }
  onDragLeave(): void             { this.isDragging.set(false); }
  onDrop(e: DragEvent): void {
    e.preventDefault();
    this.isDragging.set(false);
    const file = e.dataTransfer?.files[0];
    if (file) this.startUpload(file);
  }

  onFileSelected(e: Event): void {
    const input = e.target as HTMLInputElement;
    if (input.files?.[0]) this.startUpload(input.files[0]);
    input.value = '';
  }

  triggerBrowse(): void { this.fileInput.nativeElement.click(); }

  // ── Upload ─────────────────────────────────────────────────────
  private startUpload(file: File): void {
    if (this.isUploading()) return;
    this.isUploading.set(true);
    this.uploadFileName.set(file.name);
    this.uploadPct.set(0);

    this.fileService.upload(file).subscribe({
      next: progress => {
        this.uploadPct.set(progress.progress);
        if (progress.done) {
          this.isUploading.set(false);
          this.uploadFileName.set(null);
          this.toast.success(`"${file.name}" uploaded successfully.`);
          this.loadFiles();
        }
      },
      error: err => {
        const msg = err.error?.error ?? 'Upload failed. Please try again.';
        this.toast.error(msg);
        this.isUploading.set(false);
        this.uploadFileName.set(null);
      }
    });
  }

  // ── Download ───────────────────────────────────────────────────
  download(file: FileItem): void {
    this.pendingAction.set(file.id + '-dl');
    this.fileService.getDownloadUrl(file.id).subscribe({
      next: res => { window.open(res.downloadUrl, '_blank'); this.pendingAction.set(null); },
      error: () => { this.toast.error('Could not get download link.'); this.pendingAction.set(null); }
    });
  }

  // ── Delete ─────────────────────────────────────────────────────
  confirmDelete(file: FileItem): void { this.deleteTarget.set(file); }

  onDeleteConfirmed(): void {
    const file = this.deleteTarget();
    if (!file) return;
    this.deleteTarget.set(null);
    this.pendingAction.set(file.id + '-del');
    this.fileService.delete(file.id).subscribe({
      next: () => { this.toast.success(`"${file.originalFileName}" deleted.`); this.loadFiles(); this.pendingAction.set(null); },
      error: () => { this.toast.error('Delete failed.'); this.pendingAction.set(null); }
    });
  }

  // ── Pagination ─────────────────────────────────────────────────
  prevPage(): void { if (this.page() > 1) { this.page.update(p => p - 1); this.loadFiles(); } }
  nextPage(): void { if (this.page() < this.totalPages()) { this.page.update(p => p + 1); this.loadFiles(); } }
}
