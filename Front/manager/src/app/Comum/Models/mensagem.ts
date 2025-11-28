import { TipoDeMensagem } from '../enums/TipoMensagem';

export class Mensagem {
  constructor(public tipo: TipoDeMensagem, public texto: string, public detalhe?: string) {}
}
