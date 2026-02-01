import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { Track } from '../models/track.model';

@Injectable({
  providedIn: 'root'
})
export class TrackService {
  private apiUrl = 'http://localhost:5000/api/Tracks';
  private currentTrackSubject = new BehaviorSubject<Track | null>(null);
  public currentTrack$ = this.currentTrackSubject.asObservable();

  constructor(private http: HttpClient) {}

  getTopTracksOfWeek(limit: number = 10): Observable<Track[]> {
    return this.http.get<Track[]>(`${this.apiUrl}/top-week?limit=${limit}`);
  }

  searchTracks(query: string = '', limit: number = 20): Observable<Track[]> {
    return this.http.get<Track[]>(`${this.apiUrl}/search?q=${encodeURIComponent(query)}&limit=${limit}`);
  }

  getSimilarTracks(trackId: string, limit: number = 10): Observable<Track[]> {
    return this.http.get<Track[]>(`${this.apiUrl}/similar/${trackId}?limit=${limit}`);
  }

  setCurrentTrack(track: Track): void {
    this.currentTrackSubject.next(track);
  }

  getCurrentTrack(): Track | null {
    return this.currentTrackSubject.value;
  }

  clearCurrentTrack(): void {
    this.currentTrackSubject.next(null);
  }
}
