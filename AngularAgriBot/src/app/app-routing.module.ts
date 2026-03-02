import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomePageComponent } from './pages/home/home-page.component';
import { PredictiiPageComponent } from './pages/predictii/predictii-page.component';
import { HartaPageComponent } from './pages/harta/harta-page.component';
import { ChatbotPageComponent } from './pages/chatbot/chatbot-page.component';
import { AboutPageComponent } from './pages/about/about-page.component';
import { AdminPageComponent } from './pages/admin/admin-page.component';
import { AdminCultureProductListPageComponent } from './pages/admin/cultureproduct/admin-cultureproduct-list-page.component';
import { AdminCultureProductCreateViewComponent } from './pages/admin/cultureproduct/admin-cultureproduct-create-view.component';
import { AdminCultureProductEditPageComponent } from './pages/admin/cultureproduct/admin-cultureproduct-edit-page.component';
import { AdminCropListPageComponent } from './pages/admin/crop/admin-crop-list-page.component';
import { AdminCropCreatePageComponent } from './pages/admin/crop/admin-crop-create-page.component';
import { AdminCropEditViewComponent } from './pages/admin/crop/admin-crop-edit-view.component';
import { AdminLocalityListPageComponent } from './pages/admin/locality/admin-locality-list-page.component';
import { AdminLocalityCreateViewComponent } from './pages/admin/locality/admin-locality-create-view.component';
import { AdminLocalityEditViewComponent } from './pages/admin/locality/admin-locality-edit-view.component';

const routes: Routes = [
  { path: '', component: HomePageComponent, pathMatch: 'full' },
  { path: 'predictii', component: PredictiiPageComponent },
  { path: 'harta', component: HartaPageComponent },
  { path: 'chatbot', component: ChatbotPageComponent },
  { path: 'about', component: AboutPageComponent },
  {
    path: 'admin',
    component: AdminPageComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'cultureproduct' },
      { path: 'cultureproduct', component: AdminCultureProductListPageComponent },
      { path: 'cultureproduct/create', component: AdminCultureProductCreateViewComponent },
      { path: 'cultureproduct/edit/:id', component: AdminCultureProductEditPageComponent },
      { path: 'crop', component: AdminCropListPageComponent },
      { path: 'crop/create', component: AdminCropCreatePageComponent },
      { path: 'crop/edit/:id', component: AdminCropEditViewComponent },
      { path: 'locality', component: AdminLocalityListPageComponent },
      { path: 'locality/create', component: AdminLocalityCreateViewComponent },
      { path: 'locality/edit/:id', component: AdminLocalityEditViewComponent }
    ]
  },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
