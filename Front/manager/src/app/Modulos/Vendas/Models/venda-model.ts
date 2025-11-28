export interface VendaModel {
  id: number;
  clienteNome: string;
  vendedorNome: string;
  dataVenda: Date;
  valorTotal: number;
  itens: Array<{
    produtoId: number;
    produtoNome: string;
    quantidade: number;
    precoUnitario: number;
  }>;
}
