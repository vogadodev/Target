export interface Produto {
  id: string;
  nome: string;
  descricao: string;
  codigoUnico: string;
  preco: number;
  precoPromocional?: number;
  estaEmPromocao: boolean;
  temFreteGratis: boolean;
  quantidadeEstoque: number;
  estaAtivo: boolean;
}
