import { Routes } from '@angular/router';
import { UploadComponent } from './upload/upload.component';
import { DateRangesComponent } from './date-ranges/date-ranges.component';

export const routes: Routes = [
  { path: '', redirectTo: '/upload', pathMatch: 'full' },
  { path: 'upload', component: UploadComponent },
  { path: 'date-ranges', component: DateRangesComponent }
];
