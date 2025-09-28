import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormGroup, FormControl } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {
   
  loginform: FormGroup = new FormGroup({
    email : new FormControl(""),
    password : new FormControl("")
  });

  http = inject(HttpClient);
  router = inject(Router);

  onLogin(){
    const formValue = this.loginform.value;
    this.http.post("https://localhost:7005/api/Account/token", formValue)
              .subscribe({
                next: (response:any)=>{
                  if(response.accessToken)
                  {
                    localStorage.setItem("accessToken",response.accessToken);
                    this.router.navigateByUrl("/dashboard");
                  }
                },
                error: (error) => {
                  alert(error.error);
                }
              })
  }
}
