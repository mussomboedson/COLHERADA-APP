import {
  Component,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import {
  AutenticacaoService,
  LoginUtilizador
} from '../../services/autenticacao/autenticacao';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  private autenticacaoService = inject(AutenticacaoService);

  private router = inject(Router);

  private cdr = inject(ChangeDetectorRef);

  dados: LoginUtilizador = {
    email: '',
    palavraPasse: ''
  };

  carregando = false;

  mensagemErro = '';

  iniciarSessao(): void {

    this.mensagemErro = '';

    if (!this.dados.email.trim() || !this.dados.palavraPasse) {
      this.mensagemErro = 'Preencha todos os campos.';
      return;
    }

    this.carregando = true;

    this.autenticacaoService.login(this.dados).subscribe({

      next: (resposta) => {

        this.autenticacaoService.guardarAutenticacao(resposta);

        this.carregando = false;

        this.cdr.markForCheck();

        this.router.navigate(['/']);

      },

      error: (erro) => {

        console.error('Erro no login:', erro);

        this.mensagemErro =
          erro.error?.mensagem ||
          'Email ou palavra-passe incorrectos.';

        this.carregando = false;

        this.cdr.markForCheck();

      }

    });
  }
}
