import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface ResultImage {
  imageId: string;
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
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly preview = signal<ResultImage | null>(null);

  private eventSource: EventSource | null = null;

  constructor() {
    inject(DestroyRef).onDestroy(() => this.eventSource?.close());
  }

  protected async onSubmit() {
    const q = this.query().trim();
    if (!q) return;

    this.eventSource?.close();
    this.results.set([]);
    this.error.set(null);
    this.loading.set(true);

    try {
      const res = await fetch(`/api/image-jobs?query=${encodeURIComponent(q)}`, {
        method: 'POST',
      });
      if (!res.ok) throw new Error(`Failed to create job (${res.status})`);
      const { jobId } = (await res.json()) as { jobId: string };
      this.streamJob(jobId);
    } catch (err) {
      this.error.set(err instanceof Error ? err.message : 'Unknown error');
      this.loading.set(false);
    }
  }

  private streamJob(jobId: string) {
    const source = new EventSource(`/api/image-jobs/${jobId}`);
    this.eventSource = source;

    source.addEventListener('image_complete', (e) => {
      const image = JSON.parse((e as MessageEvent).data) as ResultImage;
      this.results.update((list) => [...list, image]);
    });

    source.addEventListener('image_failed', (e) => {
      const { imageId, error } = JSON.parse((e as MessageEvent).data);
      console.warn(`image ${imageId} failed:`, error);
    });

    source.addEventListener('error', (e) => {
      const data = (e as MessageEvent).data;
      if (data) {
        const { error } = JSON.parse(data);
        this.error.set(error);
      } else if (source.readyState === EventSource.CLOSED) {
        this.error.set('Connection lost');
      }
      this.finish();
    });

    source.addEventListener('complete', () => this.finish());
  }

  private finish() {
    this.eventSource?.close();
    this.eventSource = null;
    this.loading.set(false);
  }
}
