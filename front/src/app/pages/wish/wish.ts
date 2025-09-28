import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ApiConfiguration } from '../../core/openapi/api-configuration';
import { ProductEntity } from '../../core/openapi/models';
import { apiBasketDeleteProductFromCartPut, apiBasketGet, apiProductProductsbyIdsPost$Json, apiWishGet } from '../../core/openapi/functions';

@Component({
  selector: 'app-wish',
  imports: [],
  templateUrl: './wish.html',
  styleUrl: './wish.scss'
})
export class Wish {
  http = inject(HttpClient);
  api = inject(ApiConfiguration);
  products : ProductEntity[] = [];

  constructor(){    this.extractWish();
    }
  
    extractWish(){
      apiWishGet(this.http, this.api.rootUrl).subscribe(
        (response: any)=>{
            apiProductProductsbyIdsPost$Json(this.http, this.api.rootUrl, { body :response.body}).
            subscribe((responseids: any)=>{ this.products = responseids.body})
            ;
        }
      )
    }
  
    removeToWish(productId: number){
        apiBasketDeleteProductFromCartPut(this.http, this.api.rootUrl, {productId:productId})
          .subscribe((result:any)=>{
            if(result){
              this.extractWish();
            }
          });
    }

}
