import { Component, Input, Output } from '@angular/core';
import { Router } from '@angular/router';
import { LoginService } from '../../Services/login-service';
import { CommonModule } from '@angular/common';
import { VendaModel } from '../../../Vendas/Models/venda-model';

@Component({
  selector: 'app-loanding-dashboard',
  imports: [CommonModule],
  templateUrl: './loanding-dashboard.html',
  styleUrl: './loanding-dashboard.scss',
})
export class LoandingDashboard {
  messageUser: string = 'Estamos Carregando Seus Dados...';

  @Output() vendas: VendaModel[] = [];

  constructor(private route: Router) {}
  ngOnInit() {
    setTimeout(() => {
      this.messageUser = 'Preparando seu ambiente de trabalho...';
      setTimeout(() => {
        this.messageUser = 'Tudo Pronto!';
        setTimeout(() => {
          this.route.navigate(['/vendas-dashboard']);
          setTimeout(() => {
            this.messageUser = 'Aproveite todo potencial do Target Manager! Redirecionando...';
          }, 1000);
        }, 1000);
      }, 1000);
    }, 1000);
  }
}
