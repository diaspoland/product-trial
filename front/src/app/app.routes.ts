import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Layout } from './pages/layout/layout';
import { Dashboard } from './pages/dashboard/dashboard';
import { Wish } from './pages/wish/wish';
import { Basket } from './pages/basket/basket';
import { Contact } from './pages/contact/contact';

export const routes: Routes = [
    { 
        path:'',
        redirectTo:'login',
        pathMatch:'full'
    },
    {
        path:'login',
        component:Login
    },
    {
        path:"contact",
        component:Contact
    },
    {
        path:'',
        component: Layout,
        children:[
            {
                path:'dashboard',
                component:Dashboard
            },
            {
                path:"wish",
                component:Wish
            },
            {
                path:"basket",
                component:Basket
            }
        ]
    }
];
