
import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { DetalheReceita } from './components/detalhe-receita/detalhe-receita';
import { Registo } from './components/registo/registo';
import { Login } from './components/login/login';
import { NovaReceita } from './components/nova-receita/nova-receita';
import { Administracao } from './components/administracao/administracao';
import { MinhasReceitasRejeitadas } from './components/minhas-receitas-rejeitadas/minhas-receitas-rejeitadas';

import { autenticacaoGuard } from './guards/autenticacao-guard';
import { administradorGuard } from './guards/administrador-guard';

export const routes: Routes = [

  {
    path: '',
    component: Home
  },

  {
    path: 'receitas/:id',
    component: DetalheReceita
  },

  {
    path: 'registo',
    component: Registo
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'nova-receita',
    component: NovaReceita,
    canActivate: [autenticacaoGuard]
  },

  {
    path: 'minhas-receitas-rejeitadas',
    component: MinhasReceitasRejeitadas,
    canActivate: [autenticacaoGuard]
  },

  {
    path: 'administracao',
    component: Administracao,
    canActivate: [administradorGuard]
  },

  {
    path: '**',
    redirectTo: ''
  }

];

