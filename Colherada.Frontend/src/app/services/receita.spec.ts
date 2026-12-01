import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Receita } from '../models/receita';

@Injectable({
  providedIn: 'root'
})
export class ReceitaService {

  private readonly apiUrl = 'https://localhost:7058/api/receitas';

  constructor(private http: HttpClient) { }

  // Obter todas as receitas
  obterReceitas(): Observable<Receita[]> {
    return this.http.get<Receita[]>(this.apiUrl);
  }

  // Obter uma receita pelo seu ID
  obterReceitaPorId(id: number): Observable<Receita> {
    return this.http.get<Receita>(`${this.apiUrl}/${id}`);
  }

}
