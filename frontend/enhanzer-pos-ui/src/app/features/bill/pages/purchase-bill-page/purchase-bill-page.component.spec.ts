import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PurchaseBillPageComponent } from './purchase-bill-page.component';

describe('PurchaseBillPageComponent', () => {
  let component: PurchaseBillPageComponent;
  let fixture: ComponentFixture<PurchaseBillPageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PurchaseBillPageComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PurchaseBillPageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
