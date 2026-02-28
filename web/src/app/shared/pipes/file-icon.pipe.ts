import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'fileIcon', standalone: true })
export class FileIconPipe implements PipeTransform {
  transform(contentType: string): string {
    if (contentType.startsWith('image/'))                                  return '🖼️';
    if (contentType.startsWith('video/'))                                  return '🎬';
    if (contentType.startsWith('audio/'))                                  return '🎵';
    if (contentType === 'application/pdf')                                 return '📄';
    if (contentType.includes('spreadsheet') || contentType.includes('excel')) return '📊';
    if (contentType.includes('word') || contentType.includes('document')) return '📝';
    if (contentType.includes('presentation') || contentType.includes('powerpoint')) return '📑';
    if (contentType.includes('zip') || contentType.includes('compressed') || contentType.includes('tar')) return '📦';
    if (contentType.startsWith('text/'))                                   return '📃';
    return '📁';
  }
}
