import { inject, Injectable, signal } from '@angular/core';
import { ApiConfiguration } from '../core/openapi/api-configuration';
import { map, Observable } from 'rxjs';
import { apiAccountMeGet$Json } from '../core/openapi/functions';
import { HttpClient } from '@angular/common/http';
import { DashboardMetricsDto } from '../core/openapi/models';
import { StrictHttpResponse } from '../core/openapi/strict-http-response';

@Injectable({
  providedIn: 'root'
})
export class ToolbarDashboard {
  
  private http = inject(HttpClient);
  dashboad = signal({firstName:'', numberOfWishProduct:0,numberOfCartProduct:0});

  constructor(private api :ApiConfiguration){
  }

  getDasboard() {
    return apiAccountMeGet$Json(this.http,this.api.rootUrl)
              .pipe(map((db)=>this.dashboad.set({firstName:db.body.firstName!, numberOfWishProduct:db.body.numberOfWishProduct!,numberOfCartProduct:db.body.numberOfCartProduct!})
            )).subscribe();
  }

}
