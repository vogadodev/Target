import { Routes } from '@angular/router';
import { Home } from './Modulos/Home/home/home';
import { Login } from './Modulos/ControleDeAcesso/Telas/login/login';
import { LoandingDashboard } from './Modulos/ControleDeAcesso/Telas/loanding-dashboard/loanding-dashboard';
import { authGuard } from './guard/auth-guard';
import { VendasDashboard } from './Modulos/Vendas/Telas/vendas-dashboard/vendas-dashboard';
import { ProdutoDashboard } from './Modulos/Estoque/Telas/produto-dashboard/produto-dashboard';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home, data: { showMenu: true } },
  { path: 'login', component: Login, data: { showMenu: false } },
  {
    path: 'vendas',
    component: VendasDashboard,
    canActivate: [authGuard],
    data: { showMenu: true },
  },
  {
    path: 'produtos',
    component: ProdutoDashboard,
    canActivate: [authGuard],
    data: { showMenu: true },
  },
  // { path: 'vendedores', component: Vendedores, canActivate: [authGuard], data: { showMenu: true } },
  {
    path: 'loanding-dashboard',
    component: LoandingDashboard,
    canActivate: [authGuard],
    data: { showMenu: false },
  },
];
