import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RegisteredLearners } from './registered-learners';

describe('RegisteredLearners', () => {
  let component: RegisteredLearners;
  let fixture: ComponentFixture<RegisteredLearners>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegisteredLearners],
    }).compileComponents();

    fixture = TestBed.createComponent(RegisteredLearners);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
