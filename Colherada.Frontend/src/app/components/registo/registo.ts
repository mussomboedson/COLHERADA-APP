import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import {
  AutenticacaoService,
  RegistoUtilizador
} from '../../services/autenticacao/autenticacao';

@Component({
  selector: 'app-registo',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './registo.html',
  styleUrl: './registo.css'
})
export class Registo {

  private autenticacaoService = inject(AutenticacaoService);

  dados: RegistoUtilizador = {
    nome: '',
    email: '',
    palavraPasse: '',
    confirmacaoPalavraPasse: ''
  };

  carregando = false;

  mensagemSucesso = '';

  mensagemErro = '';

  registar(): void {

    this.mensagemSucesso = '';
    this.mensagemErro = '';

    if (
      !this.dados.nome.trim() ||
      !this.dados.email.trim() ||
      !this.dados.palavraPasse ||
      !this.dados.confirmacaoPalavraPasse
    ) {
      this.mensagemErro = 'Preencha todos os campos.';
      return;
    }

    if (this.dados.palavraPasse.length < 8) {
      this.mensagemErro =
        'A palavra-passe deve ter pelo menos 8 caracteres.';
      return;
    }

    if (
      this.dados.palavraPasse !==
      this.dados.confirmacaoPalavraPasse
    ) {
      this.mensagemErro =
        'As palavras-passe não coincidem.';
      return;
    }

    this.carregando = true;

    this.autenticacaoService.registar(this.dados).subscribe({

      next: () => {

        this.mensagemSucesso =
          'Registo efectuado com sucesso! Já pode iniciar sessão.';

        this.dados = {
          nome: '',
          email: '',
          palavraPasse: '',
          confirmacaoPalavraPasse: ''
        };

        this.carregando = false;
      },

      error: (erro) => {

        console.error('Erro no registo:', erro);

        if (erro.error?.erros) {
          this.mensagemErro = erro.error.erros.join(' ');
        } else {
          this.mensagemErro =
            'Não foi possível efectuar o registo.';
        }

        this.carregando = false;
      }

    });
  }
}
