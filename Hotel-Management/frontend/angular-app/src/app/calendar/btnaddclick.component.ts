
import { Component, OnInit } from '@angular/core';
import { BtnAddClickService } from './btnaddclick.service';
import { CalendarItem } from './calendaritem.model';

@Component({
  selector: 'app-btnaddclick',
  templateUrl: './btnaddclick.component.html'
})
export class BtnAddClickComponent implements OnInit {
  items: CalendarItem[] = [];

  constructor(private service: BtnAddClickService) {}

  ngOnInit() { this.refresh(); }

  refresh() {
    this.service.getItems().subscribe(data => this.items = data);
  }

  onDelete(index: number) {
    this.service.deleteBooking(index).subscribe(() => this.refresh());
  }
}