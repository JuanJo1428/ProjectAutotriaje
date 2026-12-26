import { Component } from '@angular/core';

@Component({
  selector: 'ghips-pie',
  template: `&copy; {{ anio }} Sistema GHIPS`,
})
export class Pie {
  protected readonly anio = new Date().getFullYear();
}
