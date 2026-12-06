
import { DecimalPipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { LocationService } from '../../services/location.service';
import { Location } from '../../models/location.model';

interface PurchaseBillItem {
  item: string;
  batch: string;
  standardCost: number;
  standardPrice: number;
  margin: number;
  qty: number;
  freeQty: number;
  discount: number;
  totalCost: number;
  totalSelling: number;
}

@Component({
  selector: 'app-purchase-bill-page',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './purchase-bill-page.component.html',
  styleUrl: './purchase-bill-page.component.scss'
})
export class PurchaseBillPageComponent implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly locationService = inject(LocationService);

  readonly availableItems = [
    'Mango',
    'Apple',
    'Banana',
    'Orange',
    'Grapes',
    'Kiwi',
    'Strawberry'
  ];
  locations: Location[] = [];
  purchaseItems: PurchaseBillItem[] = [];

  purchaseForm = this.fb.group({
    item: ['', Validators.required],
    batch: ['', Validators.required],
    standardCost: [
      null as number | null,
      [Validators.required, Validators.min(0.01)]
    ],
    standardPrice: [
      null as number | null,
      [Validators.required, Validators.min(0.01)]
    ],
    margin: [0],
    qty: [
      null as number | null,
      [Validators.required, Validators.min(1)]
    ],
    freeQty: [
      null as number | null,
      [Validators.required, Validators.min(0)]
    ],
    discount: [
      null as number | null,
      [
        Validators.required,
        Validators.min(0),
        Validators.max(100)
      ]
    ]
  });

  constructor() {
    this.purchaseForm.valueChanges.subscribe(() => {
      this.calculateMargin();
    });
  }

  ngOnInit(): void {
    this.getLocations();
  }

  getLocations(): void {
    this.locationService.getLocations().subscribe({
      next: (response) => {
        this.locations = response;
      },
      error: (error) => {
        console.error('Error retrieving locations:', error);
      }
    });
  }

  get totalCost(): number {
    const standardCost = Number(
      this.purchaseForm.get('standardCost')?.value ?? 0
    );
    const qty = Number(
      this.purchaseForm.get('qty')?.value ?? 0
    );
    const discount = Number(
      this.purchaseForm.get('discount')?.value ?? 0
    );
    const grossCost = standardCost * qty;
    return grossCost - (grossCost * discount / 100);
  }

  get totalSelling(): number {
    const standardPrice = Number(
      this.purchaseForm.get('standardPrice')?.value ?? 0
    );
    const qty = Number(
      this.purchaseForm.get('qty')?.value ?? 0
    );
    return standardPrice * qty;
  }

  get totalItems(): number {
    return this.purchaseItems.length;
  }

  get totalQuantity(): number {
    return this.purchaseItems.reduce(
      (total, item) => total + item.qty + item.freeQty,
      0
    );
  }

  calculateMargin(): void {
    const standardCost = Number(
      this.purchaseForm.get('standardCost')?.value ?? 0
    );
    const standardPrice = Number(
      this.purchaseForm.get('standardPrice')?.value ?? 0
    );
    let margin = 0;
    if (standardCost > 0 && standardPrice > 0) {
      margin =
        ((standardPrice - standardCost) / standardCost) * 100;
    }
    this.purchaseForm.get('margin')?.setValue(
      Number(margin.toFixed(2)),
      { emitEvent: false }
    );
  }

  // Add item to purchase bill
  addItem(): void {

    if (this.purchaseForm.invalid) {
      return;
    }

    const formValue = this.purchaseForm.getRawValue();

    const standardCost = Number(formValue.standardCost);
    const standardPrice = Number(formValue.standardPrice);
    const qty = Number(formValue.qty);
    const freeQty = Number(formValue.freeQty);
    const discount = Number(formValue.discount);
    const margin = Number(formValue.margin);
    const grossCost = standardCost * qty;
    const discountAmount = grossCost * discount / 100;

    const item: PurchaseBillItem = {
      item: formValue.item!,
      batch: formValue.batch!,
      standardCost,
      standardPrice,
      margin,
      qty,
      freeQty,
      discount,
      totalCost: grossCost - discountAmount,
      totalSelling: standardPrice * qty
    };

    this.purchaseItems.push(item);

    this.purchaseForm.reset({
      item: '',
      batch: '',
      standardCost: null,
      standardPrice: null,
      margin: 0,
      qty: null,
      freeQty: null,
      discount: null
    });
  }
}
