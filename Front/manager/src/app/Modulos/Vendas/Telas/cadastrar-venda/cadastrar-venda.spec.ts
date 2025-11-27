import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CadastrarVenda } from './cadastrar-venda';

describe('CadastrarVenda', () => {
  let component: CadastrarVenda;
  let fixture: ComponentFixture<CadastrarVenda>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CadastrarVenda]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CadastrarVenda);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
