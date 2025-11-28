import { Component, EventEmitter, Input, Output } from '@angular/core';

import { TipoDeMensagem } from '../../enums/TipoMensagem';
import { CommonModule } from '@angular/common';
import { Mensagem } from '../../Models/mensagem';

@Component({
  selector: 'notificacao-toast',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notificacao-toast.component.html',
  styleUrl: './notificacao-toast.component.css',
})
export class NotificacaoToastComponent {
  @Input() notificacao!: Mensagem;
  @Output() closed = new EventEmitter<void>();

  public toastClasses: string[] = [];
  public iconClass = '';

  ngOnInit(): void {
    this.setAppearance();
  }

  private setAppearance(): void {
    const baseClasses = ['toast', 'align-items-center', 'border-0'];

    switch (this.notificacao.tipo) {
      case TipoDeMensagem.Erro:
        this.toastClasses = [...baseClasses, 'bg-danger', 'text-white'];
        this.iconClass = 'bi-exclamation-triangle-fill';
        break;
      case TipoDeMensagem.Aviso:
        this.toastClasses = [...baseClasses, 'bg-warning', 'text-dark'];
        this.iconClass = 'bi-info-circle-fill';
        break;
      case TipoDeMensagem.Informacao:
        this.toastClasses = [...baseClasses, 'bg-info', 'text-white'];
        this.iconClass = 'bi-info-circle-fill';
        break;
      default: // Notificacao / Sucesso
        this.toastClasses = [...baseClasses, 'bg-success', 'text-white'];
        this.iconClass = 'bi-check-circle-fill';
        break;
    }
  }

  public close(): void {
    this.closed.emit();
  }
}
