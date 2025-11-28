import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, catchError, Observable, of, switchMap, tap } from 'rxjs';
import { LoginModel } from '../Models/login-model';

@Injectable({
  providedIn: 'root',
})
export class LoginService {
  private apiUrl = 'https://localhost:7281/api/v1/auth';

  private currentUserSubject = new BehaviorSubject<LoginModel | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient, private router: Router) {}

  public get currentUserValue(): LoginModel | null {
    return this.currentUserSubject.value;
  }

  login(credentials: any): Observable<LoginModel> {
    return this.http.post<LoginModel>(`${this.apiUrl}/login`, credentials).pipe(
      tap((user) => {
        this.currentUserSubject.next({ userId: user.userId, userName: user.userName });
      })
    );
  }

  logout(): void {
    this.http.post(`${this.apiUrl}/logout`, {}).subscribe({
      next: () => this.clearAuth(),
      error: () => this.clearAuth(),
    });
  }

  private clearAuth(): void {
    this.currentUserSubject.next(null);
    this.router.navigate(['/home/login']);
  }

  refreshToken(): Observable<LoginModel | null> {
    return this.http.post<LoginModel>(`${this.apiUrl}/refreshtoken`, {}).pipe(
      tap((user) => {
        this.currentUserSubject.next({ userId: user.userId, userName: user.userName });
      }),
      catchError(() => {
        this.clearAuth();
        return of(null);
      })
    );
  }

  public checkAuthentication(): Observable<LoginModel | null> {
    return this.http.get<LoginModel>(`${this.apiUrl}/me`).pipe(
      tap((user) => {
        this.currentUserSubject.next({ userId: user.userId, userName: user.userName });
      }),
      catchError((error) => {
        if (error instanceof HttpErrorResponse && error.status === 401) {
          return this.refreshToken().pipe(
            switchMap((refreshResult) => {
              if (refreshResult) {
                return this.http.get<LoginModel>(`${this.apiUrl}/me`).pipe(
                  tap((user) => {
                    this.currentUserSubject.next({ userId: user.userId, userName: user.userName });
                  }),
                  catchError(() => {
                    this.clearAuth();
                    return of(null);
                  })
                );
              }
              this.clearAuth();
              return of(null);
            })
          );
        }
        this.clearAuth();
        return of(null);
      })
    );
  }
}
