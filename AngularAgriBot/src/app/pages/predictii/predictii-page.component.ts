import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-predictii-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './predictii-page.component.html',
  styleUrls: ['./predictii-page.component.css']
})
export class PredictiiPageComponent implements OnInit {
  crop: string = 'Wheat';
  soil: string = 'Loam';
  area: number = 1;
  season: string = 'Spring';
  result: { yieldEstimate: string; notes: string } | null = null;

  ngOnInit(): void {
    this.calculate();
  }

  calculate(): void {
    // Static placeholder result
    this.result = {
      yieldEstimate: '3.2 t/ha (estimated static result)',
      notes: `Crop: ${this.crop}; Soil: ${this.soil}; Area: ${this.area} ha; Season: ${this.season}`
    };
  }
}
