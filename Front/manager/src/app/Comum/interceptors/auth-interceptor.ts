import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandlerFn,
  HttpInterceptorFn,
  HttpRequest,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { catchError, filter, switchMap, take } from 'rxjs/operators';
import { retornaApis } from '../ambientes/environments.desenv';
// Importe seus serviços reais
import { NotificacoesService } from '../Components/notificacao-services/notificacao.service';
import { TipoDeMensagem } from '../enums/TipoMensagem';
import { LoginService } from '../../Modulos/ControleDeAcesso/Services/login-service';
import { Mensagem } from '../Models/mensagem';

let isRefreshing = false;
const refreshTokenSubject = new BehaviorSubject<any>(null);

export const authInterceptor: HttpInterceptorFn = (
  req: HttpRequest<any>,
  next: HttpHandlerFn
): Observable<HttpEvent<any>> => {
  const authService = inject(LoginService);
  // Injeta o seu serviço de notificações real
  const notificacoes = inject(NotificacoesService);

  const isApiUrl = retornaApis.apiUrls.some((url) => req.url.startsWith(url));

  if (!isApiUrl) {
    return next(req);
  }

  const authReq = req.clone({
    withCredentials: true,
  });

  return next(authReq).pipe(
    catchError((error) => {
      if (error instanceof HttpErrorResponse && error.status === 401) {
        // Passa o serviço de notificações para a função de tratamento de erro
        return handle401Error(authReq, next, authService, notificacoes);
      }
      return throwError(() => error);
    })
  );
};

function handle401Error(
  request: HttpRequest<any>,
  next: HttpHandlerFn,
  authService: LoginService,
  notificacoes: NotificacoesService // Agora recebe o NotificacoesService
): Observable<HttpEvent<any>> {
  if (request.url.includes('/login') || request.url.includes('/refresh-token')) {
    return throwError(() => new Error('Falha na autenticação inicial.'));
  }

  // Função auxiliar que usa o seu serviço para mostrar a mensagem
  const logoutAndRedirect = (errorMessage: string) => {
    const mensagemDeErro = new Mensagem(
      TipoDeMensagem.Erro,
      'Login expirado, faça login novamente.'
    );
    notificacoes.mostrar([mensagemDeErro]); // Usando o método 'mostrar' do seu serviço

    authService.logout();
    return throwError(() => new Error(errorMessage));
  };

  if (!isRefreshing) {
    isRefreshing = true;
    refreshTokenSubject.next(null);

    return authService.refreshToken().pipe(
      switchMap((user) => {
        isRefreshing = false;

        if (user) {
          refreshTokenSubject.next(user);
          return next(request);
        }

        return logoutAndRedirect('Sessão expirada após tentativa de renovação.');
      }),
      catchError((error) => {
        isRefreshing = false;
        return logoutAndRedirect(error.message || 'Erro desconhecido durante a renovação.');
      })
    );
  } else {
    return refreshTokenSubject.pipe(
      filter((user) => user != null),
      take(1),
      switchMap(() => next(request))
    );
  }
}
