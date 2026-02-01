import { Component, OnInit, OnDestroy, ViewChild, ElementRef, NgZone, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSliderModule } from '@angular/material/slider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TrackService } from '../../services/track.service';
import { Track } from '../../models/track.model';
import { TrackCardComponent } from '../track-card/track-card';
import { Observable, Subscription } from 'rxjs';
import { FavoritesService } from '../../services/favorites.service';

@Component({
  selector: 'app-player',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatSliderModule,
    MatProgressSpinnerModule,
    TrackCardComponent
  ],
  templateUrl: './player.html',
  styleUrl: './player.css'
})
export class PlayerComponent implements OnInit, OnDestroy {
  @ViewChild('audioPlayer') audioPlayerRef!: ElementRef<HTMLAudioElement>;

  currentTrack: Track | null = null;
  moreSimilarTracks$!: Observable<Track[]>;

  isPlaying: boolean = false;
  isLoading: boolean = true;
  currentTime: number = 0;
  duration: number = 0;
  volume: number = 1;
  isFavorite: boolean = false;


  private trackSubscription?: Subscription;

  constructor(
    private trackService: TrackService,
    private router: Router,
    private cdr: ChangeDetectorRef,
    private favoritesService: FavoritesService
  ) {}

  ngOnInit(): void {
    this.trackSubscription = this.trackService.currentTrack$.subscribe(track => {
      if (!track) {
        this.router.navigate(['/home']);
        return;
      }

      this.currentTrack = track;
      this.isLoading = false;

      this.moreSimilarTracks$ = this.trackService.getSimilarTracks(track.id, 20);

      this.favoritesService.checkFavorite(track.id).subscribe(result => {
        this.isFavorite = result.isFavorite;
      });

      setTimeout(() => this.loadAndPlay(), 0);
    });
  }

  ngOnDestroy(): void {
    this.trackSubscription?.unsubscribe();
    this.pause();
  }

  loadAndPlay(): void {
    if (!this.currentTrack || !this.audioPlayerRef) return;

    const audio = this.audioPlayerRef.nativeElement;

    audio.src = this.currentTrack.audioUrl;
    audio.load();

    audio.addEventListener('loadedmetadata', () => {
      this.duration = audio.duration;
      this.cdr.detectChanges();
    });

    audio.addEventListener('timeupdate', () => {
      this.currentTime = audio.currentTime;
      this.cdr.detectChanges();
    });

    audio.addEventListener('ended', () => {
      this.isPlaying = false;
      this.cdr.detectChanges();
    });

    this.play();
  }

  play(): void {
    const audio = this.audioPlayerRef?.nativeElement;
    if (audio) {
      audio.play();
      this.isPlaying = true;
    }
  }

  pause(): void {
    const audio = this.audioPlayerRef?.nativeElement;
    if (audio) {
      audio.pause();
      this.isPlaying = false;
    }
  }

  togglePlayPause(): void {
    if (this.isPlaying) {
      this.pause();
    } else {
      this.play();
    }
  }

  seek(event: Event): void {
    const input = event.target as HTMLInputElement;
    const audio = this.audioPlayerRef?.nativeElement;
    if (audio) {
      audio.currentTime = parseFloat(input.value);
    }
  }

  changeVolume(event: Event): void {
    const input = event.target as HTMLInputElement;
    const audio = this.audioPlayerRef?.nativeElement;
    this.volume = parseFloat(input.value);
    if (audio) {
      audio.volume = this.volume;
    }
  }

  formatTime(seconds: number): string {
    if (isNaN(seconds)) return '0:00';
    const mins = Math.floor(seconds / 60);
    const secs = Math.floor(seconds % 60);
    return `${mins}:${secs.toString().padStart(2, '0')}`;
  }

  goBack(): void {
    this.router.navigate(['/home']);
  }

  toggleFavorite(): void {
    if (!this.currentTrack) return;

    if (this.isFavorite) {
      this.favoritesService.removeFavorite(this.currentTrack.id).subscribe({
        next: () => {
          this.isFavorite = false;
        },
        error: (err) => console.error('Error removing favorite:', err)
      });
    } else {
      this.favoritesService.addFavorite(this.currentTrack.id).subscribe({
        next: () => {
          this.isFavorite = true;
        },
        error: (err) => console.error('Error adding favorite:', err)
      });
    }
  }
}
