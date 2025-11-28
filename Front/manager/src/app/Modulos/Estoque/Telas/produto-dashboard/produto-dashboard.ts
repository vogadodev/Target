import { Component, computed, signal } from '@angular/core';
import { Produto } from '../../Models/produto-model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-produto-dashboard',
  imports: [CommonModule, FormsModule],
  templateUrl: './produto-dashboard.html',
  styleUrl: './produto-dashboard.scss',
})
export class ProdutoDashboard {
  currentView = signal<'list' | 'form'>('list');
  termoBusca = '';
  editandoId = signal<string | null>(null);
  formModel: Produto = this.getEmptyProduto();
  modalEntradaAberta = false;
  produtoSelecionadoParaEntrada: Produto | null = null;
  dadosEntrada: EntradaNotaFiscal = { produtoId: '', numeroNota: '', quantidade: 0 };

  produtos = signal<Produto[]>([
    {
      id: crypto.randomUUID(),
      nome: 'Smartphone Galaxy S23',
      descricao: '128GB, Tela AMOLED, 5G',
      codigoUnico: 'SAM-S23-128',
      preco: 4500.0,
      estaEmPromocao: true,
      precoPromocional: 3999.0,
      temFreteGratis: true,
      quantidadeEstoque: 15,
      estaAtivo: true,
    },
    {
      id: crypto.randomUUID(),
      nome: 'Monitor Dell 27"',
      descricao: '4K USB-C Hub Monitor',
      codigoUnico: 'DELL-27-4K',
      preco: 2800.0,
      estaEmPromocao: false,
      temFreteGratis: false,
      quantidadeEstoque: 4,
      estaAtivo: true,
    },
    {
      id: crypto.randomUUID(),
      nome: 'Teclado Mecânico RGB',
      descricao: 'Switch Blue, ABNT2',
      codigoUnico: 'KEY-MECH-RGB',
      preco: 350.0,
      estaEmPromocao: false,
      temFreteGratis: true,
      quantidadeEstoque: 0, // Sem estoque
      estaAtivo: false,
    },
  ]);

  totalProdutos = computed(() => this.produtos().length);

  totalEstoque = computed(() => this.produtos().reduce((acc, p) => acc + p.quantidadeEstoque, 0));

  valorTotalEstoque = computed(() =>
    this.produtos().reduce((acc, p) => acc + p.quantidadeEstoque * p.preco, 0)
  );

  produtosFiltrados() {
    if (!this.termoBusca) return this.produtos();
    const termo = this.termoBusca.toLowerCase();
    return this.produtos().filter(
      (p) => p.nome.toLowerCase().includes(termo) || p.codigoUnico.toLowerCase().includes(termo)
    );
  }
  novoProduto() {
    this.editandoId.set(null);
    this.formModel = this.getEmptyProduto();
    this.currentView.set('form');
  }

  editarProduto(p: Produto) {
    this.editandoId.set(p.id);
    this.formModel = { ...p }; // Clona o objeto para não editar a lista diretamente antes de salvar
    this.currentView.set('form');
  }

  salvarProduto() {
    if (this.editandoId()) {
      // Atualizar Existente
      this.produtos.update((lista) =>
        lista.map((p) => (p.id === this.editandoId() ? this.formModel : p))
      );
    } else {
      // Criar Novo
      const novoProd = { ...this.formModel, id: crypto.randomUUID() };
      this.produtos.update((lista) => [...lista, novoProd]);
    }
    this.cancelarEdicao();
  }

  removerProduto(id: string) {
    if (confirm('Tem certeza que deseja remover este produto?')) {
      this.produtos.update((lista) => lista.filter((p) => p.id !== id));
    }
  }

  cancelarEdicao() {
    this.currentView.set('list');
    this.editandoId.set(null);
  }

  // --- Ações de Estoque (Nota Fiscal) ---

  abrirModalEntrada(p: Produto) {
    this.produtoSelecionadoParaEntrada = p;
    this.dadosEntrada = {
      produtoId: p.id,
      numeroNota: '',
      quantidade: 10, // Valor padrão sugerido
    };
    this.modalEntradaAberta = true;
  }

  fecharModalEntrada() {
    this.modalEntradaAberta = false;
    this.produtoSelecionadoParaEntrada = null;
  }

  confirmarEntradaEstoque() {
    if (!this.produtoSelecionadoParaEntrada || this.dadosEntrada.quantidade <= 0) return;

    // Lógica de negócio: Adicionar quantidade via Nota Fiscal
    this.produtos.update((lista) =>
      lista.map((p) => {
        if (p.id === this.dadosEntrada.produtoId) {
          // Aqui você poderia salvar um histórico de movimentação se necessário
          return { ...p, quantidadeEstoque: p.quantidadeEstoque + this.dadosEntrada.quantidade };
        }
        return p;
      })
    );

    alert(
      `Entrada de ${this.dadosEntrada.quantidade} unidades confirmada para a NF ${this.dadosEntrada.numeroNota}!`
    );
    this.fecharModalEntrada();
  }

  // --- Utilitários ---

  getBadgeClass(qtd: number): string {
    if (qtd === 0) return 'bg-danger';
    if (qtd < 5) return 'bg-warning text-dark';
    return 'bg-success';
  }

  getEmptyProduto(): Produto {
    return {
      id: '',
      nome: '',
      descricao: '',
      codigoUnico: '',
      preco: 0,
      estaEmPromocao: false,
      temFreteGratis: false,
      quantidadeEstoque: 0,
      estaAtivo: true,
    };
  }
}
