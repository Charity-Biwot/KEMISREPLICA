import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HoiShell } from './hoi-shell';

describe('HoiShell', () => {
  let component: HoiShell;
  let fixture: ComponentFixture<HoiShell>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HoiShell],
    }).compileComponents();

    fixture = TestBed.createComponent(HoiShell);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
