import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DocumentListComponent } from './document-list/document-list.component';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, DocumentListComponent, MatIconModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'ApprovalSystem.Client';
}
