import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Api, Cliente, Projeto, Requisito } from './api';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private api = inject(Api);

  clientes = signal<Cliente[]>([]);
  projetos = signal<Projeto[]>([]);
  requisitos = signal<Requisito[]>([]);
  projetoSelecionado = signal<Projeto | null>(null);
  erro = signal('');

  pendentes = computed(() => this.requisitos().filter(r => r.estado === 'perguntado'));

  novoClienteNome = ''; novoClienteContato = '';
  editandoCliente: Cliente | null = null;
  novoProjetoClienteId = ''; novoProjetoNome = ''; novoProjetoObjetivo = ''; novoProjetoRepo = '';
  editandoProjeto: Projeto | null = null;
  novaPergunta = '';
  respostas: Record<string, string> = {};

  ngOnInit(): void { this.carregar(); }

  private falhar = (e: { error?: { erro?: string } }) =>
    this.erro.set(e?.error?.erro ?? 'Erro ao falar com a API local.');

  carregar(): void {
    this.api.clientes().subscribe({ next: c => { this.erro.set(''); this.clientes.set(c); }, error: this.falhar });
    this.api.projetos().subscribe({ next: p => { this.erro.set(''); this.projetos.set(p); }, error: this.falhar });
  }

  salvarCliente(): void {
    const obs = this.editandoCliente
      ? this.api.editarCliente(this.editandoCliente.id, this.novoClienteNome, this.novoClienteContato, this.editandoCliente.observacoes)
      : this.api.criarCliente(this.novoClienteNome, this.novoClienteContato);
    obs.subscribe({ next: () => { this.erro.set(''); this.novoClienteNome = ''; this.novoClienteContato = ''; this.editandoCliente = null; this.carregar(); }, error: this.falhar });
  }
  editarCliente(c: Cliente): void { this.editandoCliente = c; this.novoClienteNome = c.nome; this.novoClienteContato = c.contato ?? ''; }
  arquivarCliente(c: Cliente): void { this.api.arquivarCliente(c.id).subscribe({ next: () => { this.erro.set(''); this.carregar(); }, error: this.falhar }); }

  salvarProjeto(): void {
    const obs = this.editandoProjeto
      ? this.api.editarProjeto(this.editandoProjeto.id, this.novoProjetoNome, this.novoProjetoObjetivo, this.novoProjetoRepo)
      : this.api.criarProjeto(this.novoProjetoClienteId, this.novoProjetoNome, this.novoProjetoObjetivo, this.novoProjetoRepo);
    obs.subscribe({ next: () => { this.erro.set(''); this.novoProjetoNome = ''; this.novoProjetoObjetivo = ''; this.novoProjetoRepo = ''; this.editandoProjeto = null; this.carregar(); }, error: this.falhar });
  }
  editarProjeto(p: Projeto): void {
    this.editandoProjeto = p; this.novoProjetoNome = p.nome;
    this.novoProjetoObjetivo = p.objetivo; this.novoProjetoRepo = p.repositorioGitHub ?? '';
  }
  arquivarProjeto(p: Projeto): void {
    this.api.arquivarProjeto(p.id).subscribe({
      next: () => {
        this.erro.set('');
        if (this.projetoSelecionado()?.id === p.id) {
          this.projetoSelecionado.set(null);
          this.requisitos.set([]);
        }
        this.carregar();
      },
      error: this.falhar,
    });
  }

  selecionarProjeto(p: Projeto): void {
    this.projetoSelecionado.set(p);
    this.api.requisitos(p.id).subscribe({ next: r => { this.erro.set(''); this.requisitos.set(r); }, error: this.falhar });
  }
  adicionarPergunta(): void {
    const projeto = this.projetoSelecionado(); if (!projeto) return;
    this.api.criarRequisito(projeto.id, this.novaPergunta).subscribe({
      next: () => { this.erro.set(''); this.novaPergunta = ''; this.selecionarProjeto(projeto); }, error: this.falhar });
  }
  responder(r: Requisito): void {
    const projeto = this.projetoSelecionado(); if (!projeto) return;
    this.api.responder(r.id, this.respostas[r.id] ?? '').subscribe({
      next: () => { this.erro.set(''); this.selecionarProjeto(projeto); }, error: this.falhar });
  }
  arquivarRequisito(r: Requisito): void {
    const projeto = this.projetoSelecionado(); if (!projeto) return;
    this.api.arquivarRequisito(r.id).subscribe({ next: () => { this.erro.set(''); this.selecionarProjeto(projeto); }, error: this.falhar });
  }
  nomeCliente(id: string): string { return this.clientes().find(c => c.id === id)?.nome ?? ''; }
}
