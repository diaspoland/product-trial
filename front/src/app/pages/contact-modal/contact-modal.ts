import { Component, model } from '@angular/core';

@Component({
  selector: 'app-contact-modal',
  imports: [],
  templateUrl: './contact-modal.html',
  styleUrl: './contact-modal.scss'
})
export class ContactModal {
    modal = model(true);

    onClose(){
        this.modal.update(cur => false);
    }
    
    onOpen(){
      this.modal.set(true);
    }
}
