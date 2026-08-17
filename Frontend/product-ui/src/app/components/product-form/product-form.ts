import {
  Component,
  inject,
  OnInit,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import {
  Product,
  ProductRequest
} from '../../models/product';

import {
  ProductService
} from '../../services/product.service';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [
    FormsModule,
    RouterLink
  ],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css'
})
export class ProductForm implements OnInit {
  private readonly productService =
    inject(ProductService);

  private readonly route =
    inject(ActivatedRoute);

  private readonly router =
    inject(Router);

  product: Product = {
    id: 0,
    name: '',
    price: 0.01,
    quantity: 0
  };

  isEditMode = false;

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    const idText =
      this.route.snapshot.paramMap.get('id');

    if (!idText) {
      return;
    }

    const id = Number(idText);

    if (!Number.isInteger(id) || id <= 0) {
      void this.router.navigate(['/products']);
      return;
    }

    this.isEditMode = true;
    this.loadProduct(id);
  }

  loadProduct(id: number): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.productService
      .getById(id)
      .subscribe({
        next: product => {
          console.log(
            'Product received for editing:',
            product
          );

          this.product = product;
          this.loading.set(false);
        },
        error: error => {
          console.error(
            'Unable to load product:',
            error
          );

          this.errorMessage.set(
            'Unable to load the product.'
          );

          this.loading.set(false);
        }
      });
  }

  save(): void {
    const name = this.product.name.trim();

    if (
      !name ||
      this.product.price <= 0 ||
      this.product.quantity < 0
    ) {
      this.errorMessage.set(
        'Please enter valid product information.'
      );

      return;
    }

    this.saving.set(true);
    this.errorMessage.set('');

    const request: ProductRequest = {
      name,
      price: Number(this.product.price),
      quantity: Number(this.product.quantity)
    };

    if (this.isEditMode) {
      this.updateProduct(request);
    } else {
      this.createProduct(request);
    }
  }

  private createProduct(
    request: ProductRequest
  ): void {
    this.productService
      .create(request)
      .subscribe({
        next: createdProduct => {
          void this.router.navigate([
            '/products',
            createdProduct.id
          ]);
        },
        error: error => {
          console.error(
            'Unable to create product:',
            error
          );

          this.errorMessage.set(
            'Unable to create the product.'
          );

          this.saving.set(false);
        }
      });
  }

  private updateProduct(
    request: ProductRequest
  ): void {
    this.productService
      .update(this.product.id, request)
      .subscribe({
        next: () => {
          void this.router.navigate([
            '/products',
            this.product.id
          ]);
        },
        error: error => {
          console.error(
            'Unable to update product:',
            error
          );

          this.errorMessage.set(
            'Unable to update the product.'
          );

          this.saving.set(false);
        }
      });
  }
}