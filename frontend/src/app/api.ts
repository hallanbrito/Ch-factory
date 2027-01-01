import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface Cliente { id: string; nome: string; contato?: string; observacoes?: string; arquivadoEm?: string; }
export interface Projeto { id: string; clienteId: string; nome: string; objetivo: string; repositorioGitHub?: string; estado: string; arquivadoEm?: string; }
export interface Requisito { id: string; projetoId: string; pergunta: string; resposta?: string; origem: string; estado: string; respondidoEm?: string; }

@Injectable({ providedIn: 'root' })
export class Api {
  private http = inject(HttpClient);

  clientes(): Observable<Cliente[]> { return this.http.get<Cliente[]>('/api/clientes'); }
  criarCliente(nome: string, contato: string): Observable<Cliente> {
    return this.http.post<Cliente>('/api/clientes', { nome, contato: contato || null, observacoes: null });
  }
  editarCliente(id: string, nome: string, contato: string, observacoes?: string): Observable<Cliente> {
    return this.http.put<Cliente>(`/api/clientes/${id}`, { nome, contato: contato || null, observacoes: observacoes ?? null });
  }
  arquivarCliente(id: string): Observable<Cliente> { return this.http.post<Cliente>(`/api/clientes/${id}/arquivar`, {}); }

  projetos(): Observable<Projeto[]> { return this.http.get<Projeto[]>('/api/projetos'); }
  criarProjeto(clienteId: string, nome: string, objetivo: string, repo: string): Observable<Projeto> {
    return this.http.post<Projeto>('/api/projetos', { clienteId, nome, objetivo, repositorioGitHub: repo || null });
  }
  editarProjeto(id: string, nome: string, objetivo: string, repo: string): Observable<Projeto> {
    return this.http.put<Projeto>(`/api/projetos/${id}`, { nome, objetivo, repositorioGitHub: repo || null });
  }
  arquivarProjeto(id: string): Observable<Projeto> { return this.http.post<Projeto>(`/api/projetos/${id}/arquivar`, {}); }

  requisitos(projetoId: string): Observable<Requisito[]> {
    return this.http.get<Requisito[]>(`/api/projetos/${projetoId}/requisitos`);
  }
  criarRequisito(projetoId: string, pergunta: string): Observable<Requisito> {
    return this.http.post<Requisito>(`/api/projetos/${projetoId}/requisitos`, { pergunta, origem: 'engenheiro' });
  }
  responder(id: string, resposta: string): Observable<Requisito> {
    return this.http.post<Requisito>(`/api/requisitos/${id}/responder`, { resposta });
  }
  arquivarRequisito(id: string): Observable<Requisito> {
    return this.http.post<Requisito>(`/api/requisitos/${id}/arquivar`, {});
  }
}
