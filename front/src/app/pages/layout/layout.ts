import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { DashboardMetricsDto } from '../../core/openapi/models';
import { apiAccountMeGet$Json } from '../../core/openapi/functions';
import { HttpClient } from '@angular/common/http';
import { ApiConfiguration } from '../../core/openapi/api-configuration';
import { ToolbarDashboard } from '../../services/toolbar-dashboard';
import { map } from 'rxjs';

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './layout.html',
  styleUrl: './layout.scss'
})
export class Layout {

  router = inject(Router);
  dashboad = signal({firstName:'', numberOfWishProduct:0,numberOfCartProduct:0});

    constructor(private toolbarMe : ToolbarDashboard){
      this.getDasboard();
    }

    getDasboard(){
      this.toolbarMe.getDasboard();
      this.dashboad = this.toolbarMe.dashboad
    }
  

  onBasket(){
    this.router.navigate(["/basket"])
  }

  onWish(){
    this.router.navigate(["/wish"])
  }

  onLogout(){
    this.router.navigate(["/login"]);
  }

  onDashboard(){
    this.router.navigate(["/dashboard"])
  }
}
