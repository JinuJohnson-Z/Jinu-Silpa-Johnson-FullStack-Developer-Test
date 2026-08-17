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
  RouterLink
} from '@angular/router';

import {
  Product
} from '../../models/product';

import {
  ProductService
} from '../../services/product.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    CurrencyPipe,
    RouterLink
  ],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList implements OnInit {
  private readonly productService =
    inject(ProductService);

  readonly products = signal<Product[]>([]);
  readonly loading = signal(false);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.productService.getAll().subscribe({
      next: products => {
        console.log(
          'Products received:',
          products
        );

        this.products.set(products);
        this.loading.set(false);
      },
      error: error => {
        console.error(error);

        this.errorMessage.set(
          'Unable to load products. Make sure the API is running.'
        );

        this.loading.set(false);
      }
    });
  }

  deleteProduct(product: Product): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete ${product.name}?`
    );

    if (!confirmed) {
      return;
    }

    this.productService
      .delete(product.id)
      .subscribe({
        next: () => {
          this.products.update(products =>
            products.filter(
              item => item.id !== product.id
            )
          );
        },
        error: error => {
          console.error(error);

          this.errorMessage.set(
            'Unable to delete the product.'
          );
        }
      });
  }
}