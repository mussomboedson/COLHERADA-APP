
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { AutenticacaoService } from '../services/autenticacao/autenticacao';

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {

  const autenticacaoService = inject(AutenticacaoService);

  const token = autenticacaoService.obterToken();

  // Diagnóstico temporário
  console.log('Interceptor: token encontrado?', !!token);
  console.log('Interceptor: tamanho do token:', token?.length ?? 0);

  if (
    token &&
    token.trim().length > 0 &&
    req.url.startsWith('https://localhost:7058/api/')
  ) {

    const requisicaoComToken = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token.trim()}`
      }
    });

    return next(requisicaoComToken);
  }

  return next(req);
};

