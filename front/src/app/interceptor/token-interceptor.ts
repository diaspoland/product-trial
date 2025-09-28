import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const token = localStorage.getItem("accessToken");
  const newReq = req.clone({
    setHeaders: {
      Authorization : `Bearer ${token}`
    }
  })
  return next(newReq).pipe(tap(()=>{},
    (err:any) =>{
      if(err instanceof HttpErrorResponse){
        if(err.status !== 401){
          return;
        }
        router.navigate(['login']);
      }
    }

  ));
};
