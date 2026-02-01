import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { Track } from '../models/track.model';

@Injectable({
  providedIn: 'root'
})
export class FavoritesService {
  private apiUrl = 'http://localhost:5000/api/Favorite';
  private favoritesSubject = new BehaviorSubject<Set<string>>(new Set());
  public favorites$ = this.favoritesSubject.asObservable();

  constructor(private http: HttpClient) {}

  addFavorite(trackId: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/${trackId}`, {}).pipe(
      tap(() => {
        const favorites = this.favoritesSubject.value;
        favorites.add(trackId);
        this.favoritesSubject.next(favorites);
      })
    );
  }

  removeFavorite(trackId: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${trackId}`).pipe(
      tap(() => {
        const favorites = this.favoritesSubject.value;
        favorites.delete(trackId);
        this.favoritesSubject.next(favorites);
      })
    );
  }

  checkFavorite(trackId: string): Observable<{ isFavorite: boolean }> {
    return this.http.get<{ isFavorite: boolean }>(`${this.apiUrl}/check/${trackId}`);
  }

  getFavorites(): Observable<Track[]> {
    return this.http.get<Track[]>(this.apiUrl);
  }

  isFavorite(trackId: string): boolean {
    return this.favoritesSubject.value.has(trackId);
  }
}
