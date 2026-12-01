
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { ReceitaService } from '../../services/receita';
import { CategoriaService } from '../../services/categoria';
import { IngredienteService } from '../../services/ingrediente';

import { Receita, ReceitaCriar, IngredienteReceitaCriar } from '../../models/receita';
import { Categoria } from '../../models/categoria';
import { Ingrediente } from '../../models/ingrediente';

@Component({
  selector: 'app-minhas-receitas-rejeitadas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './minhas-receitas-rejeitadas.html',
  styleUrl: './minhas-receitas-rejeitadas.css'
})
export class MinhasReceitasRejeitadas implements OnInit {

  private receitaService = inject(ReceitaService);
  private categoriaService = inject(CategoriaService);
  private ingredienteService = inject(IngredienteService);
  private cdr = inject(ChangeDetectorRef);

  receitas: Receita[] = [];

  categorias: Categoria[] = [];
  ingredientesDisponiveis: Ingrediente[] = [];

  receitaEmEdicao: ReceitaCriar | null = null;
  receitaEmEdicaoId: number | null = null;

  ingredienteSelecionadoId = 0;
  quantidadeIngrediente = 1;
  unidadeIngrediente = 1;

  carregando = false;
  carregandoFormulario = false;
  submetendo = false;

  mensagemErro = '';
  mensagemSucesso = '';

  ngOnInit(): void {
    this.carregarReceitasRejeitadas();
  }

  carregarReceitasRejeitadas(): void {

    this.carregando = true;
    this.mensagemErro = '';

    this.receitaService.obterMinhasReceitasRejeitadas().subscribe({

      next: (dados) => {

        this.receitas = dados;
        this.carregando = false;

        console.log('Receitas rejeitadas:', dados);

        this.cdr.detectChanges();
      },

      error: (erro) => {

        console.error('Erro ao carregar receitas rejeitadas:', erro);

        this.mensagemErro =
          'Não foi possível carregar as suas receitas rejeitadas.';

        this.carregando = false;

        this.cdr.detectChanges();
      }

    });
  }

  abrirEdicao(receita: Receita): void {

    this.mensagemErro = '';
    this.mensagemSucesso = '';

    this.receitaEmEdicaoId = receita.id;

    this.receitaEmEdicao = {
      nome: receita.nome,
      descricao: receita.descricao,
      imagemUrl: receita.imagemUrl,
      duracao: receita.duracao,
      dificuldade: receita.dificuldade,
      modoPreparacao: receita.modoPreparacao,
      categoriaId: receita.categoriaId,
      ingredientes: receita.ingredientes.map(item => ({
        ingredienteId: item.ingredienteId,
        quantidade: item.quantidade,
        unidade: item.unidade
      }))
    };

    this.carregandoFormulario = true;

    forkJoin({
      categorias: this.categoriaService.obterCategoriasActivas(),
      ingredientes: this.ingredienteService.obterIngredientesActivos()
    }).subscribe({

      next: (dados) => {

        this.categorias = dados.categorias;
        this.ingredientesDisponiveis = dados.ingredientes;

        this.carregandoFormulario = false;

        this.cdr.detectChanges();
      },

      error: (erro) => {

        console.error('Erro ao carregar dados do formulário:', erro);

        this.mensagemErro =
          'Não foi possível carregar categorias e ingredientes.';

        this.carregandoFormulario = false;

        this.cdr.detectChanges();
      }

    });
  }

  cancelarEdicao(): void {

    this.receitaEmEdicao = null;
    this.receitaEmEdicaoId = null;

    this.mensagemErro = '';
    this.mensagemSucesso = '';
  }

  adicionarIngrediente(): void {

    this.mensagemErro = '';

    if (!this.receitaEmEdicao) {
      return;
    }

    if (this.ingredienteSelecionadoId <= 0) {
      this.mensagemErro = 'Seleccione um ingrediente.';
      return;
    }

    if (
      !Number.isFinite(this.quantidadeIngrediente) ||
      this.quantidadeIngrediente <= 0
    ) {
      this.mensagemErro = 'Introduza uma quantidade válida.';
      return;
    }

    const jaExiste = this.receitaEmEdicao.ingredientes.some(
      ingrediente =>
        ingrediente.ingredienteId === this.ingredienteSelecionadoId
    );

    if (jaExiste) {
      this.mensagemErro = 'Este ingrediente já foi adicionado.';
      return;
    }

    const novoIngrediente: IngredienteReceitaCriar = {
      ingredienteId: this.ingredienteSelecionadoId,
      quantidade: this.quantidadeIngrediente,
      unidade: this.unidadeIngrediente
    };

    this.receitaEmEdicao.ingredientes.push(novoIngrediente);

    this.ingredienteSelecionadoId = 0;
    this.quantidadeIngrediente = 1;
    this.unidadeIngrediente = 1;
  }

  removerIngrediente(ingredienteId: number): void {

    if (!this.receitaEmEdicao) {
      return;
    }

    this.receitaEmEdicao.ingredientes =
      this.receitaEmEdicao.ingredientes.filter(
        ingrediente => ingrediente.ingredienteId !== ingredienteId
      );
  }

  obterNomeIngrediente(ingredienteId: number): string {

    const ingrediente = this.ingredientesDisponiveis.find(
      item => item.id === ingredienteId
    );

    return ingrediente
      ? ingrediente.nome
      : 'Ingrediente desconhecido';
  }

  obterNomeUnidade(unidade: number): string {

    switch (unidade) {
      case 1: return 'Gramas';
      case 2: return 'Quilogramas';
      case 3: return 'Mililitros';
      case 4: return 'Litros';
      case 5: return 'Unidades';
      case 6: return 'Colheres de sopa';
      case 7: return 'Colheres de chá';
      case 8: return 'Chávenas';
      default: return 'Unidade não definida';
    }
  }

  reenviarReceita(): void {

    this.mensagemErro = '';
    this.mensagemSucesso = '';

    if (!this.receitaEmEdicao || this.receitaEmEdicaoId === null) {
      return;
    }

    const receita = this.receitaEmEdicao;

    if (!receita.nome.trim()) {
      this.mensagemErro = 'Introduza o nome da receita.';
      return;
    }

    if (!receita.descricao.trim()) {
      this.mensagemErro = 'Introduza a descrição da receita.';
      return;
    }

    if (receita.duracao <= 0) {
      this.mensagemErro = 'Introduza uma duração válida.';
      return;
    }

    if (receita.categoriaId <= 0) {
      this.mensagemErro = 'Seleccione uma categoria.';
      return;
    }

    if (!receita.modoPreparacao.trim()) {
      this.mensagemErro = 'Introduza o modo de preparação.';
      return;
    }

    if (receita.ingredientes.length === 0) {
      this.mensagemErro = 'Adicione pelo menos um ingrediente.';
      return;
    }

    const dados: ReceitaCriar = {
      ...receita,
      nome: receita.nome.trim(),
      descricao: receita.descricao.trim(),
      modoPreparacao: receita.modoPreparacao.trim(),
      imagemUrl: receita.imagemUrl?.trim() || null
    };

    this.submetendo = true;

    this.receitaService.editarEReenviar(
      this.receitaEmEdicaoId,
      dados
    ).subscribe({

      next: () => {

        this.receitas = this.receitas.filter(
          item => item.id !== this.receitaEmEdicaoId
        );

        this.receitaEmEdicao = null;
        this.receitaEmEdicaoId = null;

        this.submetendo = false;

        this.mensagemSucesso =
          'Receita corrigida e reenviada com sucesso! Aguarda nova aprovação.';

        this.cdr.detectChanges();
      },

      error: (erro) => {

        console.error('Erro ao reenviar receita:', erro);

        this.submetendo = false;

        this.mensagemErro =
          erro.error?.detail ||
          erro.error?.title ||
          erro.error?.mensagem ||
          'Não foi possível reenviar a receita. Tente novamente.';

        this.cdr.detectChanges();
      }

    });
  }
}




