import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  provideHttpClientTesting,
  HttpTestingController
} from '@angular/common/http/testing';

import { ReceitaService } from './receita';
import { ReceitaCriar } from '../models/receita';

describe('ReceitaService', () => {
  let service: ReceitaService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7058/api/receitas';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ReceitaService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ReceitaService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('deve ser criado', () => {
    expect(service).toBeTruthy();
  });

  it('deve obter todas as receitas', () => {
    service.obterReceitas().subscribe();

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('GET');

    req.flush([]);
  });

  it('deve obter uma receita pelo ID', () => {
    service.obterReceitaPorId(1).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);

    expect(req.request.method).toBe('GET');

    req.flush({});
  });

  it('deve obter as receitas pendentes', () => {
    service.obterReceitasPendentes().subscribe();

    const req = httpMock.expectOne(`${apiUrl}/pendentes`);

    expect(req.request.method).toBe('GET');

    req.flush([]);
  });

  it('deve obter as receitas rejeitadas do utilizador', () => {
    service.obterMinhasReceitasRejeitadas().subscribe();

    const req = httpMock.expectOne(`${apiUrl}/minhas/rejeitadas`);

    expect(req.request.method).toBe('GET');

    req.flush([]);
  });

  it('deve criar uma receita', () => {
    const dados = {} as ReceitaCriar;

    service.criarReceita(dados).subscribe();

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(dados);

    req.flush({});
  });

  it('deve reenviar uma receita editada', () => {
    const dados = {} as ReceitaCriar;

    service.editarEReenviar(1, dados).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1/reenviar`);

    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(dados);

    req.flush({});
  });

  it('deve aprovar uma receita', () => {
    service.aprovarReceita(1).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1/aprovar`);

    expect(req.request.method).toBe('PATCH');
    expect(req.request.body).toEqual({});

    req.flush({});
  });

  it('deve rejeitar uma receita com motivo', () => {
    service.rejeitarReceita(1, 'Informação incompleta').subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1/rejeitar`);

    expect(req.request.method).toBe('PATCH');
    expect(req.request.body).toEqual({
      motivoRejeicao: 'Informação incompleta'
    });

    req.flush({});
  });
});
