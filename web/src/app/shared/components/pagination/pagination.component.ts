import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [],
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.css',
})
export class PaginationComponent {
  @Input() page       = 1;
  @Input() totalPages = 1;
  @Input() totalItems = 0;
  @Input() pageSize   = 20;

  @Output() prev = new EventEmitter<void>();
  @Output() next = new EventEmitter<void>();
}
