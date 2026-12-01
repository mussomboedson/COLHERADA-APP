import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AutenticacaoService } from '../services/autenticacao/autenticacao';

export const autenticacaoGuard: CanActivateFn = () => {

  const autenticacaoService = inject(AutenticacaoService);

  const router = inject(Router);

  // Verificar se existe uma sessão iniciada
  if (autenticacaoService.estaAutenticado()) {
    return true;
  }

  // Redireccionar para o login
  return router.createUrlTree(['/login']);
};
