import {
Component,
OnInit,
inject,
ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Receita } from '../../models/receita';
import { ReceitaService } from '../../services/receita';

@Component({
selector: 'app-detalhe-receita',
imports: [CommonModule, RouterLink],
templateUrl: './detalhe-receita.html',
styleUrl: './detalhe-receita.css'
})
export class DetalheReceita implements OnInit {

private route = inject(ActivatedRoute);

private receitaService = inject(ReceitaService);

private cdr = inject(ChangeDetectorRef);

receita: Receita | null = null;

carregando = true;

erro = '';

ngOnInit(): void {
this.carregarReceita();
}

carregarReceita(): void {

const id = Number(this.route.snapshot.paramMap.get('id'));

if (!Number.isInteger(id) || id <= 0) {

  this.erro = 'O identificador da receita é inválido.';
  this.carregando = false;
  this.cdr.markForCheck();

  return;
}

this.receitaService.obterReceitaPorId(id).subscribe({

  next: (dados: Receita) => {

    this.receita = dados;
    this.carregando = false;

    this.cdr.markForCheck();

    console.log('Receita carregada:', this.receita);

  },

  error: (erro) => {

    console.error('Erro ao carregar receita:', erro);

    this.erro = 'Não foi possível encontrar esta receita.';
    this.carregando = false;

    this.cdr.markForCheck();

  }

});

}

// Converter o código da unidade de medida para texto
obterNomeUnidade(unidade: number): string {

switch (unidade) {

  case 1:
    return 'Gramas';

  case 2:
    return 'Quilogramas';

  case 3:
    return 'Mililitros';

  case 4:
    return 'Litros';

  case 5:
    return 'Unidades';

  case 6:
    return 'Colheres de sopa';

  case 7:
    return 'Colheres de chá';

  case 8:
    return 'Chávenas';

  default:
    return 'Unidade não definida';

}

}

}
