
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Receita } from '../../models/receita';
import { ReceitaService } from '../../services/receita';

@Component({
  selector: 'app-administracao',
  imports: [CommonModule, FormsModule],
  templateUrl: './administracao.html',
  styleUrl: './administracao.css'
})
export class Administracao implements OnInit {

  private receitaService = inject(ReceitaService);
  private cdr = inject(ChangeDetectorRef);

  receitasPendentes: Receita[] = [];

  carregando = true;
  mensagemErro = '';
  mensagemSucesso = '';

  receitaSelecionada: number | null = null;
  motivoRejeicao = '';

  ngOnInit(): void {
    this.carregarReceitasPendentes();
  }

  carregarReceitasPendentes(): void {

    this.carregando = true;
    this.mensagemErro = '';

    console.log('A iniciar carregamento de receitas pendentes...');

    this.receitaService.obterReceitasPendentes().subscribe({

      next: (receitas) => {

        console.log('Receitas pendentes recebidas:', receitas);

        this.receitasPendentes = receitas;
        this.carregando = false;

        this.cdr.detectChanges();

        console.log('Carregamento concluído.');
      },

      error: (erro) => {

        console.error('Erro ao carregar receitas pendentes:', erro);

        this.mensagemErro =
          'Não foi possível carregar as receitas pendentes.';

        this.carregando = false;

        this.cdr.detectChanges();
      }
    });
  }

  aprovarReceita(id: number): void {

    const confirmar = window.confirm(
      'Tem a certeza de que pretende aprovar esta receita?'
    );

    if (!confirmar) {
      return;
    }

    this.mensagemErro = '';
    this.mensagemSucesso = '';

    this.receitaService.aprovarReceita(id).subscribe({

      next: () => {

        this.mensagemSucesso =
          'Receita aprovada com sucesso.';

        this.carregarReceitasPendentes();
      },

      error: (erro) => {

        console.error('Erro ao aprovar receita:', erro);

        this.mensagemErro =
          'Não foi possível aprovar a receita.';
      }
    });
  }

  selecionarRejeicao(id: number): void {

    this.receitaSelecionada = id;
    this.motivoRejeicao = '';
    this.mensagemErro = '';
    this.mensagemSucesso = '';
  }

  cancelarRejeicao(): void {

    this.receitaSelecionada = null;
    this.motivoRejeicao = '';
  }

  rejeitarReceita(): void {

    if (this.receitaSelecionada === null) {
      return;
    }

    if (!this.motivoRejeicao.trim()) {

      this.mensagemErro =
        'Indique o motivo da rejeição.';

      return;
    }

    const id = this.receitaSelecionada;

    this.mensagemErro = '';
    this.mensagemSucesso = '';

    this.receitaService.rejeitarReceita(
      id,
      this.motivoRejeicao.trim()
    ).subscribe({

      next: () => {

        this.mensagemSucesso =
          'Receita rejeitada com sucesso.';

        this.cancelarRejeicao();
        this.carregarReceitasPendentes();
      },

      error: (erro) => {

        console.error('Erro ao rejeitar receita:', erro);

        this.mensagemErro =
          'Não foi possível rejeitar a receita.';
      }
    });
  }
}
