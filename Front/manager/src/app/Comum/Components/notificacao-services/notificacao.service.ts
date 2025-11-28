import {
  ApplicationRef,
  ComponentRef,
  Injectable,
  Injector,
  createComponent,
  EnvironmentInjector,
} from '@angular/core';
import { Subject } from 'rxjs';
import { Mensagem } from '../../Models/mensagem';

@Injectable({
  providedIn: 'root',
})
export class NotificacoesService {
  private notificationSubject = new Subject<Mensagem[]>();
  public notifications$ = this.notificationSubject.asObservable();

  // Subject para controlar a visibilidade do modal
  private modalStateSubject = new Subject<boolean>();
  public modalState$ = this.modalStateSubject.asObservable();

  constructor() {}

  /**
   * Método chamado pelo interceptor.
   * Ele envia as mensagens e pede para o modal abrir.
   */
  public mostrar(mensagens: Mensagem[]): void {
    if (mensagens && mensagens.length > 0) {
      this.notificationSubject.next(mensagens);
      this.modalStateSubject.next(true); // true = abrir modal
    }
  }

  public fechar(): void {
    this.modalStateSubject.next(false); // false = fechar modal
  }
}
