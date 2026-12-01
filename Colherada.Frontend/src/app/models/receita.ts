
export interface IngredienteReceita {
  ingredienteId: number;
  nomeIngrediente: string;
  quantidade: number;
  unidade: number;
}

export interface Receita {
  id: number;
  nome: string;
  descricao: string;
  imagemUrl: string | null;
  duracao: number;
  dificuldade: number;
  modoPreparacao: string;
  estado: number;
  dataSubmissao: string;
  motivoRejeicao: string | null;
  autorId: string;
  categoriaId: number;
  nomeCategoria: string;
  ingredientes: IngredienteReceita[];
}

export interface IngredienteReceitaCriar {
  ingredienteId: number;
  quantidade: number;
  unidade: number;
}

export interface ReceitaCriar {
  nome: string;
  descricao: string;
  imagemUrl: string | null;
  duracao: number;
  dificuldade: number;
  modoPreparacao: string;
  categoriaId: number;
  ingredientes: IngredienteReceitaCriar[];
}
