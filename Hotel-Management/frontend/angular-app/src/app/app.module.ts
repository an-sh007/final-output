import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';

import { HomeComponent } from './home/home.component';
import { BtnAddClickComponent } from './calendar/btnaddclick.component';

@NgModule({
	declarations: [
		HomeComponent,
		BtnAddClickComponent
	],
	imports: [
		BrowserModule,
		FormsModule,
		HttpClientModule
	],
	providers: [],
	bootstrap: [HomeComponent]
})
export class AppModule { }
