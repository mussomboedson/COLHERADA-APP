import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MinhasReceitasRejeitadas } from './minhas-receitas-rejeitadas';

describe('MinhasReceitasRejeitadas', () => {
  let component: MinhasReceitasRejeitadas;
  let fixture: ComponentFixture<MinhasReceitasRejeitadas>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MinhasReceitasRejeitadas],
    }).compileComponents();

    fixture = TestBed.createComponent(MinhasReceitasRejeitadas);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
