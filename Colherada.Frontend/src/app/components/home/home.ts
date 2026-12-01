import {
Component,
OnInit,
inject,
ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { Receita } from '../../models/receita';
import { ReceitaService } from '../../services/receita';

@Component({
selector: 'app-home',
imports: [CommonModule, RouterLink, FormsModule],
templateUrl: './home.html',
styleUrl: './home.css',
})
export class Home implements OnInit {

private receitaService = inject(ReceitaService);

private cdr = inject(ChangeDetectorRef);

receitas: Receita[] = [];

termoPesquisa = '';

categoriaSelecionada = '';

carregando = true;

erro = '';

ngOnInit(): void {
this.carregarReceitas();
}

carregarReceitas(): void {

this.receitaService.obterReceitas().subscribe({

  next: (dados: Receita[]) => {

    this.receitas = dados;

    this.carregando = false;

    this.cdr.markForCheck();

    console.log('Receitas recebidas:', this.receitas);

  },

  error: (erro) => {

    console.error('Erro ao carregar receitas:', erro);

    this.erro = 'Não foi possível carregar as receitas.';

    this.carregando = false;

    this.cdr.markForCheck();

  }

});

}

// Filtrar receitas por nome, descrição e categoria
get receitasFiltradas(): Receita[] {

const pesquisa = this.termoPesquisa.trim().toLowerCase();

return this.receitas.filter(receita => {

  const correspondePesquisa =
    receita.nome.toLowerCase().includes(pesquisa) ||
    receita.descricao.toLowerCase().includes(pesquisa);

  const correspondeCategoria =
    this.categoriaSelecionada === '' ||
    receita.nomeCategoria.toLowerCase() ===
    this.categoriaSelecionada.toLowerCase();

  return correspondePesquisa && correspondeCategoria;

});

}

// Seleccionar uma categoria
filtrarPorCategoria(categoria: string): void {

this.categoriaSelecionada = categoria;

}

// Limpar pesquisa e filtros
limparFiltros(): void {

this.termoPesquisa = '';

this.categoriaSelecionada = '';

}

}