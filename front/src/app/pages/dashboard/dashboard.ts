import { HttpClient, HttpContext } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { apiBasketPost, apiProductGet$Json, apiWishPost } from '../../core/openapi/functions';
import { ApiConfiguration } from '../../core/openapi/api-configuration';
import { ProductEntity } from '../../core/openapi/models';
import { ToolbarDashboard } from '../../services/toolbar-dashboard';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard {

  http = inject(HttpClient);
  api = inject(ApiConfiguration);
 

  products : ProductEntity[] = [];


  constructor(private toolbarsevice: ToolbarDashboard){
    this.getProducts();
  }

  getProducts(){
    apiProductGet$Json(this.http, this.api.rootUrl).subscribe({
      next: (response) =>{
        this.products = response.body
      }
    });
    /*this.http.get<Product[]>("https://localhost:7005/api/Product")
      .subscribe(
      {
        next: (response)=>{
          this.products =  response;
        },
        error: (error) =>{
        }
      }
    )*/
  }

  addToBasket(productNumber:number){
    apiBasketPost(this.http,this.api.rootUrl, { productId : productNumber, quantity : 1})
    .subscribe((response) =>{
      if(response){
            this.getProducts();
            this.toolbarsevice.getDasboard();
      }
    });
  }

  addToWish(productNumber: number){
    apiWishPost(this.http, this.api.rootUrl, { body : productNumber })
    .subscribe((respone)=>{
          this.getProducts();
          this.toolbarsevice.getDasboard();
    })
  }

}
