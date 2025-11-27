import { LoginService } from './../Modulos/ControleDeAcesso/Services/login-service';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs/operators';

export const authGuard: CanActivateFn = () => {
  const authService = inject(LoginService);
  const router = inject(Router);

  if (authService.currentUserValue) {
    return true;
  }
  return authService.checkAuthentication().pipe(
    map((user) => {
      if (user) {
        // O cookie era válido, o usuário está logado. Permite o acesso.
        return true;
      }
      authService.logout();
      router.navigate(['/login']);
      return false;
    })
  );
};
