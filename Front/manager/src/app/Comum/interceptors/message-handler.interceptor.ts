import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandlerFn,
  HttpInterceptorFn,
  HttpRequest,
  HttpResponse,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { NotificacoesService } from '../Components/notificacao-services/notificacao.service';
import { TipoDeMensagem } from '../enums/TipoMensagem';
import { Mensagem } from '../Models/mensagem';
import { RetornoApi } from '../Models/resposta-padrao';

export const messageHandlerInterceptor: HttpInterceptorFn = (
  req: HttpRequest<any>,
  next: HttpHandlerFn
): Observable<HttpEvent<any>> => {
  const notificacoes = inject(NotificacoesService);
  return next(req).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) {
        // A chamada aqui não muda, mas a função 'tratarMensagens' agora está preparada para o 'event.body'
        tratarMensagens(event.body, notificacoes);
      }
    }),
    catchError((error: HttpErrorResponse) => {
      tratarErro(error, notificacoes);
      return throwError(() => error);
    })
  );
};

/**
 * Função auxiliar COMPLETA para tratar erros de respostas da API.
 * @param error O objeto de erro HTTP.
 * @param notificacoes A instância do serviço de notificações.
 */
function tratarErro(error: HttpErrorResponse, notificacoes: NotificacoesService): void {
  // Casos de erros de validação da API (como o da sua imagem)
  if (error.status === 400 || error.status === 404) {
    // O corpo do erro (error.error) deve conter o objeto com a lista de mensagens
    tratarMensagens(error.error, notificacoes);
  }
  // Caso de erro interno no servidor
  else if (error.status >= 500) {
    const retorno: Partial<RetornoApi> = error.error || {};
    // Se o backend quebrou e não enviou um corpo de erro formatado, criamos uma mensagem padrão.
    if (!retorno.mensagens || retorno.mensagens.length === 0) {
      retorno.mensagens = [
        new Mensagem(
          TipoDeMensagem.Erro,
          'Ocorreu um erro inesperado no servidor. Por favor, tente novamente mais tarde.'
        ),
      ];
    }
    tratarMensagens(retorno, notificacoes);
  }
  // Outros erros (como falha de rede, onde o status é 0)
  else {
    tratarMensagens(
      {
        mensagens: [
          new Mensagem(
            TipoDeMensagem.Erro,
            'Não foi possível se conectar ao servidor. Verifique sua conexão com a internet.'
          ),
        ],
      },
      notificacoes
    );
  }
}

/**
 * Função auxiliar para processar e exibir as mensagens contidas na resposta da API.
 * @param resultado O corpo da resposta da API, que pode ser de tipo 'desconhecido'.
 * @param notificacoes A instância do serviço de notificações.
 */
function tratarMensagens(resultado: unknown, notificacoes: NotificacoesService): void {
  if (
    resultado &&
    typeof resultado === 'object' &&
    'mensagens' in resultado &&
    Array.isArray((resultado as RetornoApi).mensagens)
  ) {
    const mensagensDoApi = (resultado as RetornoApi).mensagens;

    if (mensagensDoApi.length > 0) {
      const mensagensParaExibir: Mensagem[] = mensagensDoApi.map(
        (ms: Mensagem) => new Mensagem(ms.tipo as TipoDeMensagem, ms.texto, ms.detalhe)
      );
      notificacoes.mostrar(mensagensParaExibir);
    }
  }
}
