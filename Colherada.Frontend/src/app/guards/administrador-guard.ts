import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AutenticacaoService } from '../services/autenticacao/autenticacao';

export const administradorGuard: CanActivateFn = () => {

  const autenticacaoService = inject(AutenticacaoService);
  const router = inject(Router);

  // Verificar se existe uma sessão
  if (!autenticacaoService.estaAutenticado()) {
    return router.createUrlTree(['/login']);
  }

  // Verificar se o utilizador é administrador
  if (!autenticacaoService.eAdministrador()) {
    return router.createUrlTree(['/']);
  }

  return true;
};