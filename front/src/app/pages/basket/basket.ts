import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ApiConfiguration } from '../../core/openapi/api-configuration';
import { apiBasketDeleteProductFromCartPut, apiBasketGet, apiProductBasketProductsbyIdsPost$Json, apiProductProductsbyIdsPost$Json } from '../../core/openapi/functions';
import { ProductBasketDto } from '../../core/openapi/models';
import { tap } from 'rxjs';
import { ToolbarDashboard } from '../../services/toolbar-dashboard';

@Component({
  selector: 'app-basket',
  imports: [],
  templateUrl: './basket.html',
  styleUrl: './basket.scss'
})
export class Basket {

  http = inject(HttpClient);
  api = inject(ApiConfiguration);
  products : ProductBasketDto[] = [];

  constructor(private toolbarsevice : ToolbarDashboard){
    this.extractBasket();
  }

  extractBasket(){
    apiBasketGet(this.http, this.api.rootUrl).subscribe(
      (response: any)=>{
          apiProductBasketProductsbyIdsPost$Json(this.http, this.api.rootUrl, { body :response.body}).
          subscribe((responseids)=>{ this.products = responseids.body;})
          ;
      }
    )
  }

  removeToBasket(productId: number){
    apiBasketDeleteProductFromCartPut(this.http, this.api.rootUrl, {productId:productId})
        .subscribe((result:any)=>{
          if(result){
            this.extractBasket();
            this.toolbarsevice.getDasboard();
          }
        });
  }

  onReduce(product:ProductBasketDto){
    if(product.quantity === 0 || product.basketQuantity! === 0) return;
    if(product.basketQuantity! === 1)
       apiBasketDeleteProductFromCartPut(this.http, this.api.rootUrl, {productId:product.id!})
        .subscribe((result:any)=>{
          if(result){
            this.extractBasket();
            this.toolbarsevice.getDasboard();
          }
        });
  }

  onIncrease(product:ProductBasketDto){

  }

}
