import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { AutenticacaoService } from '../../services/autenticacao/autenticacao';

@Component({
  selector: 'app-navbar',
  imports: [CommonModule, RouterLink],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {

  private autenticacaoService = inject(AutenticacaoService);
  private router = inject(Router);

  get estaAutenticado(): boolean {
    return this.autenticacaoService.estaAutenticado();
  }

  get eAdministrador(): boolean {
    return this.autenticacaoService.eAdministrador();
  }

  get nomeUtilizador(): string {
    return this.autenticacaoService.obterUtilizador()?.nome ?? '';
  }

  terminarSessao(): void {
    this.autenticacaoService.terminarSessao();
    this.router.navigate(['/']);
  }
}
