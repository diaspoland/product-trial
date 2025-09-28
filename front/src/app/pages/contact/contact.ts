import { Component, inject, model, OnInit, signal } from '@angular/core';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { apiContactPost } from '../../core/openapi/functions';
import { HttpClient } from '@angular/common/http';
import { ApiConfiguration } from '../../core/openapi/api-configuration';
import { ContactModal } from '../contact-modal/contact-modal';

@Component({
  selector: 'app-contact',
  imports: [ReactiveFormsModule, ContactModal],
  templateUrl: './contact.html',
  styleUrl: './contact.scss'
})
export class Contact implements OnInit {

    http=inject(HttpClient);
    api = inject(ApiConfiguration);

    modal = signal(false);

    messageForm : FormGroup = new FormGroup({
      email : new FormControl("",[Validators.email, Validators.required]),
      message : new FormControl("", [Validators.maxLength(299), Validators.required])
    }); 


    submit(){
      debugger;
      apiContactPost(this.http, this.api.rootUrl, { body: this.messageForm.value })
        .subscribe((response)=>{
          if(response){
            this.modal.set(true);
            this.messageForm.reset();
          }
        });
    }

    ngOnInit(): void {
      
    }
}
