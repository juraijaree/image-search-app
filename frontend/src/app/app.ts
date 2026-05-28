import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface ResultImage {
  id: string;
  thumbnailUrl: string;
  smallUrl: string;
  author: string;
  likes: number;
}

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly query = signal('');
  protected readonly results = signal<ResultImage[]>([]);

  protected onSubmit() {
    const q = this.query().trim();
    if (!q) return;
    console.log('search:', q);
  }
}
