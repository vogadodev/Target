import { CommonModule } from '@angular/common';
import { Component, HostListener } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LoginService } from '../../ControleDeAcesso/Services/login-service';

@Component({
  selector: 'app-menu-principal',
  imports: [CommonModule, RouterLink],
  templateUrl: './menu-principal.html',
  styleUrl: './menu-principal.scss',
})
export class MenuPrincipal {
  @HostListener('window:scroll', ['$event'])
  opcoesMenu = [
    { nome: 'Vendas', link: '/vendas' },
    { nome: 'Estoque', link: '/estoque' },
    { nome: 'Produtos', link: '/produtos' },
    { nome: 'Vendedores', link: '/vendedores' },
  ];

  isNavbarHidden = false;
  lastScrollTop = 0;
  userName: string = '';

  constructor(private loginService: LoginService) {}

  onScroll(event: Event) {
    const currentScrollTop = window.pageYOffset || document.documentElement.scrollTop;

    if (currentScrollTop > this.lastScrollTop) {
      // Rolando para baixo
      this.isNavbarHidden = true;
    } else {
      // Rolando para cima
      this.isNavbarHidden = false;
    }
    this.lastScrollTop = currentScrollTop <= 0 ? 0 : currentScrollTop;
  }

  validarLogin(): boolean {
    const user = this.loginService.currentUserValue;
    if (user && user.userName) {
      this.userName = user.userName;
      return true;
    }
    return false;
  }

  logout(): void {
    this.loginService.logout();
  }
}
