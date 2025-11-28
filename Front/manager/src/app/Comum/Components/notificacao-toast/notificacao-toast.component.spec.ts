import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NotificacaoToastComponent } from './notificacao-toast.component';

describe('NotificacaoToastComponent', () => {
  let component: NotificacaoToastComponent;
  let fixture: ComponentFixture<NotificacaoToastComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NotificacaoToastComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(NotificacaoToastComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
