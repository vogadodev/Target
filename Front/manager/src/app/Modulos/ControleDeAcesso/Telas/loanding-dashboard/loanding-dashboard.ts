import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { LoginService } from '../../Services/login-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loanding-dashboard',
  imports: [CommonModule],
  templateUrl: './loanding-dashboard.html',
  styleUrl: './loanding-dashboard.scss',
})
export class LoandingDashboard {
  messageUser: string = 'Estamos Carregando Seus Dados...';

  constructor(private route: Router, private loginService: LoginService) {}
  ngOnInit() {
    setTimeout(() => {
      this.messageUser = 'Preparando seu ambiente de trabalho...';
      setTimeout(() => {
        this.messageUser = 'Tudo Pronto!';
        setTimeout(() => {
          setTimeout(() => {
            this.messageUser = 'Aproveite todo potencial do Target Manager! Redirecionando...';
          }, 2000);
          this.loginService.checkAuthentication().subscribe({
            next: (user) => {
              this.route.navigateByUrl('/vendas');
            },
            error: (err) => console.error('Erro ao verificar autenticação:', err),
          });
        }, 2000);
      }, 2000);
    }, 3000);
  }
}
