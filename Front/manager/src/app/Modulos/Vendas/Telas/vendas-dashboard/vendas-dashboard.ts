import { Component, Input, input } from '@angular/core';
import { VendaModel } from '../../Models/venda-model';

@Component({
  selector: 'app-vendas-dashboard',
  imports: [],
  templateUrl: './vendas-dashboard.html',
  styleUrl: './vendas-dashboard.scss',
})
export class VendasDashboard {
  @Input() vendas: VendaModel[] = [];
}
