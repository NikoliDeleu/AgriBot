import { Routes } from '@angular/router';
import { HomePageComponent } from './pages/home/home-page.component';
import { PredictiiPageComponent } from './pages/predictii/predictii-page.component';
import { HartaPageComponent } from './pages/harta/harta-page.component';
import { ChatbotPageComponent } from './pages/chatbot/chatbot-page.component';
import { AboutPageComponent } from './pages/about/about-page.component';
import { AdminPageComponent } from './pages/admin/admin-page.component';
import { AuthPageComponent } from './pages/auth/auth-page.component';
import { AdminCultureProductListPageComponent } from './pages/admin/cultureproduct/admin-cultureproduct-list-page.component';
import { AdminCultureProductCreateViewComponent } from './pages/admin/cultureproduct/admin-cultureproduct-create-view.component';
import { AdminCultureProductEditPageComponent } from './pages/admin/cultureproduct/admin-cultureproduct-edit-page.component';
import { AdminCropListPageComponent } from './pages/admin/crop/admin-crop-list-page.component';
import { AdminCropCreatePageComponent } from './pages/admin/crop/admin-crop-create-page.component';
import { AdminCropEditViewComponent } from './pages/admin/crop/admin-crop-edit-view.component';
import { AdminLocalityListPageComponent } from './pages/admin/locality/admin-locality-list-page.component';
import { AdminLocalityCreateViewComponent } from './pages/admin/locality/admin-locality-create-view.component';
import { AdminLocalityEditViewComponent } from './pages/admin/locality/admin-locality-edit-view.component';
import { ProfilePageComponent } from './pages/profile/profile-page.component';
import { ProfileMapRecommendationsComponent } from './pages/profile/profile-map-recommendations.component';
import { ProfilePredictionsComponent } from './pages/profile/profile-predictions.component';
import { ProfileMessagesComponent } from './pages/profile/profile-messages.component';
import { ProfileOptionsComponent } from './pages/profile/profile-options.component';
import { AlertsPageComponent } from './pages/alerts/alerts-page.component';
import { adminChildGuard, adminGuard, authGuard, guestGuard } from './core/guards/auth.guard';

export const routes: Routes = [
	{ path: '', pathMatch: 'full', redirectTo: 'auth' },
	{ path: 'auth', component: AuthPageComponent, canActivate: [guestGuard] },
	{ path: 'home', component: HomePageComponent, canActivate: [authGuard] },
	{ path: 'predictii', component: PredictiiPageComponent, canActivate: [authGuard] },
	{ path: 'harta', component: HartaPageComponent, canActivate: [authGuard] },
	{ path: 'chatbot', component: ChatbotPageComponent, canActivate: [authGuard] },
	{ path: 'about', component: AboutPageComponent, canActivate: [authGuard] },
	{ path: 'alerts', component: AlertsPageComponent, canActivate: [authGuard] },
	{
		path: 'profile',
		component: ProfilePageComponent,
		canActivate: [authGuard],
		children: [
			{ path: '', pathMatch: 'full', redirectTo: 'map-recommendations' },
			{ path: 'map-recommendations', component: ProfileMapRecommendationsComponent },
			{ path: 'predictions', component: ProfilePredictionsComponent },
			{ path: 'messages', component: ProfileMessagesComponent },
			{ path: 'options', component: ProfileOptionsComponent }
		]
	},
	{
		path: 'admin',
		component: AdminPageComponent,
		canActivate: [adminGuard],
		canActivateChild: [adminChildGuard],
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
	{ path: '**', redirectTo: 'auth' }
];
