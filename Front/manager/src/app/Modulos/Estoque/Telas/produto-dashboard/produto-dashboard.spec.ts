import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProdutoDashboard } from './produto-dashboard';

describe('ProdutoDashboard', () => {
  let component: ProdutoDashboard;
  let fixture: ComponentFixture<ProdutoDashboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProdutoDashboard]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProdutoDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
