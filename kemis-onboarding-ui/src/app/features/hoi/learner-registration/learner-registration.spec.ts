import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LearnerRegistration } from './learner-registration';

describe('LearnerRegistration', () => {
  let component: LearnerRegistration;
  let fixture: ComponentFixture<LearnerRegistration>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LearnerRegistration],
    }).compileComponents();

    fixture = TestBed.createComponent(LearnerRegistration);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
