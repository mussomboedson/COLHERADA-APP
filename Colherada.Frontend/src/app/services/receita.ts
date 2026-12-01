
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Receita,
  ReceitaCriar
} from '../models/receita';

@Injectable({
  providedIn: 'root'
})
export class ReceitaService {

  private http = inject(HttpClient);

  private readonly apiUrl =
    'https://localhost:7058/api/receitas';

  obterReceitas(): Observable<Receita[]> {
    return this.http.get<Receita[]>(this.apiUrl);
  }

  obterReceitaPorId(id: number): Observable<Receita> {
    return this.http.get<Receita>(
      this.apiUrl + '/' + id
    );
  }

  obterReceitasPendentes(): Observable<Receita[]> {
    return this.http.get<Receita[]>(
      this.apiUrl + '/pendentes'
    );
  }

  obterMinhasReceitasRejeitadas(): Observable<Receita[]> {
    return this.http.get<Receita[]>(
      this.apiUrl + '/minhas/rejeitadas'
    );
  }

  criarReceita(dados: ReceitaCriar): Observable<any> {
    return this.http.post(
      this.apiUrl,
      dados
    );
  }

  editarEReenviar(
    id: number,
    dados: ReceitaCriar
  ): Observable<any> {
    return this.http.put(
      this.apiUrl + '/' + id + '/reenviar',
      dados
    );
  }

  aprovarReceita(id: number): Observable<any> {
    return this.http.patch(
      this.apiUrl + '/' + id + '/aprovar',
      {}
    );
  }

  rejeitarReceita(
    id: number,
    motivo: string
  ): Observable<any> {
    return this.http.patch(
      this.apiUrl + '/' + id + '/rejeitar',
      { motivoRejeicao: motivo }
    );
  }
}




