import { Mensagem } from './mensagem';

export interface RetornoApi<T = any> {
  data: T;
  mensagens: Mensagem[];
}
