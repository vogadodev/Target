import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VendasDashboard } from './vendas-dashboard';

describe('VendasDashboard', () => {
  let component: VendasDashboard;
  let fixture: ComponentFixture<VendasDashboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VendasDashboard]
    })
    .compileComponents();

    fixture = TestBed.createComponent(VendasDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
