import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

// Dados enviados no registo
export interface RegistoUtilizador {
  nome: string;
  email: string;
  palavraPasse: string;
  confirmacaoPalavraPasse: string;
}

// Dados enviados no login
export interface LoginUtilizador {
  email: string;
  palavraPasse: string;
}

// Resposta devolvida pela API
export interface RespostaAutenticacao {
  token: string;
  dataExpiracao: string;
  utilizadorId: string;
  nome: string;
  email: string;
  perfis: string[];
}

@Injectable({
  providedIn: 'root'
})
export class AutenticacaoService {

  private http = inject(HttpClient);

  private readonly apiUrl =
    'https://localhost:7058/api/autenticacao';

  // Registar utilizador
  registar(dados: RegistoUtilizador): Observable<any> {
    return this.http.post(
      this.apiUrl + '/registar',
      dados
    );
  }

  // Iniciar sessão
  login(dados: LoginUtilizador): Observable<RespostaAutenticacao> {
    return this.http.post<RespostaAutenticacao>(
      this.apiUrl + '/login',
      dados
    );
  }

  // Guardar os dados da autenticação
  guardarAutenticacao(dados: RespostaAutenticacao): void {
    localStorage.setItem('token', dados.token);

    localStorage.setItem(
      'utilizador',
      JSON.stringify(dados)
    );
  }

  // Terminar sessão
  terminarSessao(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('utilizador');
  }

  // Obter o token guardado
  obterToken(): string | null {
    return localStorage.getItem('token');
  }

  // Verificar se existe uma sessão
  estaAutenticado(): boolean {
    return this.obterToken() !== null;
  }

  // Obter os dados do utilizador autenticado
  obterUtilizador(): RespostaAutenticacao | null {

    const dados = localStorage.getItem('utilizador');

    if (!dados) {
      return null;
    }

    try {
      return JSON.parse(dados) as RespostaAutenticacao;
    } catch {
      return null;
    }
  }

  // Verificar se o utilizador é administrador
  eAdministrador(): boolean {

    const utilizador = this.obterUtilizador();

    return utilizador?.perfis?.includes('Administrador') ?? false;
  }
}