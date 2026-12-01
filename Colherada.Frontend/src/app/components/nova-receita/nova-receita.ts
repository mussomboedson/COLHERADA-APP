import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { Categoria } from '../../models/categoria';
import { Ingrediente } from '../../models/ingrediente';

import {
  ReceitaCriar,
  IngredienteReceitaCriar
} from '../../models/receita';

import { CategoriaService } from '../../services/categoria';
import { IngredienteService } from '../../services/ingrediente';
import { ReceitaService } from '../../services/receita';

@Component({
  selector: 'app-nova-receita',
  imports: [CommonModule, FormsModule],
  templateUrl: './nova-receita.html',
  styleUrl: './nova-receita.css'
})
export class NovaReceita implements OnInit {

  private categoriaService = inject(CategoriaService);
  private ingredienteService = inject(IngredienteService);
  private receitaService = inject(ReceitaService);
  private cdr = inject(ChangeDetectorRef);
  private router = inject(Router);

  categorias: Categoria[] = [];
  ingredientesDisponiveis: Ingrediente[] = [];

  receita: ReceitaCriar = {
    nome: '',
    descricao: '',
    imagemUrl: null,
    duracao: 0,
    dificuldade: 1,
    modoPreparacao: '',
    categoriaId: 0,
    ingredientes: []
  };

  ingredienteSelecionadoId = 0;
  quantidadeIngrediente = 1;
  unidadeIngrediente = 1;

  carregando = true;
  submetendo = false;

  mensagemErro = '';
  mensagemSucesso = '';

  ngOnInit(): void {
    this.carregarCategorias();
    this.carregarIngredientes();
  }

  carregarCategorias(): void {
    this.categoriaService.obterCategoriasActivas().subscribe({
      next: (dados: Categoria[]) => {
        this.categorias = dados;
        this.cdr.markForCheck();
      },
      error: (erro) => {
        console.error('Erro ao carregar categorias:', erro);
        this.mensagemErro =
          'Não foi possível carregar as categorias.';
        this.cdr.markForCheck();
      }
    });
  }

  carregarIngredientes(): void {
    this.ingredienteService.obterIngredientesActivos().subscribe({
      next: (dados: Ingrediente[]) => {
        this.ingredientesDisponiveis = dados;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: (erro) => {
        console.error('Erro ao carregar ingredientes:', erro);
        this.mensagemErro =
          'Não foi possível carregar os ingredientes.';
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  adicionarIngrediente(): void {

    this.mensagemErro = '';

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

    const jaExiste = this.receita.ingredientes.some(
      ingrediente =>
        ingrediente.ingredienteId === this.ingredienteSelecionadoId
    );

    if (jaExiste) {
      this.mensagemErro =
        'Este ingrediente já foi adicionado.';
      return;
    }

    const novoIngrediente: IngredienteReceitaCriar = {
      ingredienteId: this.ingredienteSelecionadoId,
      quantidade: this.quantidadeIngrediente,
      unidade: this.unidadeIngrediente
    };

    this.receita.ingredientes.push(novoIngrediente);

    this.ingredienteSelecionadoId = 0;
    this.quantidadeIngrediente = 1;
    this.unidadeIngrediente = 1;
  }

  removerIngrediente(ingredienteId: number): void {

    this.receita.ingredientes =
      this.receita.ingredientes.filter(
        ingrediente =>
          ingrediente.ingredienteId !== ingredienteId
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

  submeterReceita(): void {

    this.mensagemErro = '';
    this.mensagemSucesso = '';

    if (!this.receita.nome.trim()) {
      this.mensagemErro = 'Introduza o nome da receita.';
      return;
    }

    if (!this.receita.descricao.trim()) {
      this.mensagemErro = 'Introduza a descrição da receita.';
      return;
    }

    if (this.receita.duracao <= 0) {
      this.mensagemErro = 'Introduza uma duração válida.';
      return;
    }

    if (this.receita.categoriaId <= 0) {
      this.mensagemErro = 'Seleccione uma categoria.';
      return;
    }

    if (!this.receita.modoPreparacao.trim()) {
      this.mensagemErro = 'Introduza o modo de preparação.';
      return;
    }

    if (this.receita.ingredientes.length === 0) {
      this.mensagemErro =
        'Adicione pelo menos um ingrediente.';
      return;
    }

    const dados: ReceitaCriar = {
      ...this.receita,
      nome: this.receita.nome.trim(),
      descricao: this.receita.descricao.trim(),
      modoPreparacao: this.receita.modoPreparacao.trim(),
      imagemUrl: this.receita.imagemUrl?.trim() || null
    };

    this.submetendo = true;

    this.receitaService.criarReceita(dados).subscribe({
      next: () => {
        this.submetendo = false;
        this.mensagemSucesso =
          'Receita submetida com sucesso! Aguarda a aprovação do administrador.';

        this.cdr.markForCheck();
      },
      error: (erro) => {
        console.error('Erro ao submeter receita:', erro);

        this.submetendo = false;

        this.mensagemErro =
          erro.error?.detail ||
          erro.error?.title ||
          erro.error?.mensagem ||
          'Não foi possível submeter a receita. Tente novamente.';

        this.cdr.markForCheck();
      }
    });
  }
}
