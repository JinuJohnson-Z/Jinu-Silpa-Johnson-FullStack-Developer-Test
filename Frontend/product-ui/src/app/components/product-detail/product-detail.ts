import {
  Component,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  CurrencyPipe
} from '@angular/common';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import {
  Product
} from '../../models/product';

import {
  ProductService
} from '../../services/product.service';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [
    CurrencyPipe,
    RouterLink
  ],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.css'
})
export class ProductDetail implements OnInit {
  private readonly productService =
    inject(ProductService);

  private readonly route =
    inject(ActivatedRoute);

  private readonly router =
    inject(Router);

  readonly product =
    signal<Product | null>(null);

  readonly loading =
    signal(true);

  readonly errorMessage =
    signal('');

  ngOnInit(): void {
    const id = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!Number.isInteger(id) || id <= 0) {
      this.router.navigate(['/products']);
      return;
    }

    this.loadProduct(id);
  }

  private loadProduct(id: number): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.productService
      .getById(id)
      .subscribe({
        next: product => {
          this.product.set(product);
          this.loading.set(false);
        },
        error: error => {
          console.error(error);

          this.errorMessage.set(
            'Product was not found.'
          );

          this.loading.set(false);
        }
      });
  }
}