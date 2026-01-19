
import { Component } from '@angular/core';

@Component({
	selector: 'app-home',
	templateUrl: './home.component.html',
	styleUrls: ['./home.component.css']
})
export class HomeComponent {
	showCalendar = false;

	onShowCalendar() {
		this.showCalendar = true;
	}

	onShowOther() {
		this.showCalendar = false;
	}
}
