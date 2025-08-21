import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { DateRangesService } from './date-ranges.service';
import { Chart, ChartConfiguration, ChartType } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';

interface DateRange {
  startDate: string;
  endDate: string;
}

interface DateRangeValidation {
  isValid: boolean;
  message: string;
  summary?: {
    training: { records: number; days: number; range: string };
    testing: { records: number; days: number; range: string };
    simulation: { records: number; days: number; range: string };
  };
  chartData?: {
    labels: string[];
    datasets: any[];
  };
}

@Component({
  selector: 'app-date-ranges',
  standalone: true,
  imports: [CommonModule, FormsModule, BaseChartDirective],
  templateUrl: './date-ranges.component.html',
  styleUrls: ['./date-ranges.component.scss']
})
export class DateRangesComponent implements OnInit {
  currentStep = signal(2);
  totalSteps = 4;
  
  // Date ranges
  trainingPeriod = signal<DateRange>({
    startDate: '2021-01-01',
    endDate: '2021-08-31'
  });
  
  testingPeriod = signal<DateRange>({
    startDate: '2021-09-01',
    endDate: '2021-10-31'
  });
  
  simulationPeriod = signal<DateRange>({
    startDate: '2021-11-01',
    endDate: '2021-12-31'
  });

  // Validation state
  validationResult = signal<DateRangeValidation | null>(null);
  isValidating = signal(false);
  validationError = signal<string | null>(null);

  // Chart configuration
  public barChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    scales: {
      x: {
        title: {
          display: true,
          text: 'Timeline (2021)'
        }
      },
      y: {
        title: {
          display: true,
          text: 'Counts'
        },
        beginAtZero: true
      }
    },
    plugins: {
      legend: {
        display: true,
        position: 'top'
      }
    }
  };

  public barChartType: ChartType = 'bar';
  public barChartData: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: []
  };

  constructor(private dateRangesService: DateRangesService, private router: Router) {}

  ngOnInit() {
    this.loadStoredData();
  }

  getSteps() {
    return [
      { number: 1, title: 'Upload Dataset', active: this.currentStep() === 1 },
      { number: 2, title: 'Date Ranges', active: this.currentStep() === 2 },
      { number: 3, title: 'Model Training', active: this.currentStep() === 3 },
      { number: 4, title: 'Simulation', active: this.currentStep() === 4 }
    ];
  }

  // Helper used from the template so Angular's template typechecker sees a boolean-returning method
  public showChart(): boolean {
    return !!this.validationResult()?.isValid && (this.barChartData.labels?.length ?? 0) > 0;
  }

  onTrainingStartDateChange(event: any) {
    this.trainingPeriod.update(period => ({
      ...period,
      startDate: event.target.value
    }));
    this.clearValidation();
  }

  onTrainingEndDateChange(event: any) {
    this.trainingPeriod.update(period => ({
      ...period,
      endDate: event.target.value
    }));
    this.clearValidation();
  }

  onTestingStartDateChange(event: any) {
    this.testingPeriod.update(period => ({
      ...period,
      startDate: event.target.value
    }));
    this.clearValidation();
  }

  onTestingEndDateChange(event: any) {
    this.testingPeriod.update(period => ({
      ...period,
      endDate: event.target.value
    }));
    this.clearValidation();
  }

  onSimulationStartDateChange(event: any) {
    this.simulationPeriod.update(period => ({
      ...period,
      startDate: event.target.value
    }));
    this.clearValidation();
  }

  onSimulationEndDateChange(event: any) {
    this.simulationPeriod.update(period => ({
      ...period,
      endDate: event.target.value
    }));
    this.clearValidation();
  }

  validateRanges() {
    this.isValidating.set(true);
    this.validationError.set(null);

    const request = {
      trainingPeriod: this.trainingPeriod(),
      testingPeriod: this.testingPeriod(),
      simulationPeriod: this.simulationPeriod()
    };

    this.dateRangesService.validateDateRanges(request).subscribe({
      next: (response) => {
        this.validationResult.set(response);
        this.isValidating.set(false);
        
        if (response.isValid && response.chartData) {
          this.updateChart(response.chartData);
        }
        
        // Store validated data for next steps
        this.storeValidatedData();
      },
      error: (error) => {
        console.error('Validation error:', error);
        this.validationError.set('Failed to validate date ranges. Please try again.');
        this.isValidating.set(false);
      }
    });
  }

  private updateChart(chartData: any) {
    this.barChartData = {
      labels: chartData.labels,
      datasets: chartData.datasets
    };
  }

  private clearValidation() {
    this.validationResult.set(null);
    this.validationError.set(null);
  }

  private loadStoredData() {
    // Load any previously stored date ranges
    const stored = localStorage.getItem('dateRanges');
    if (stored) {
      try {
        const data = JSON.parse(stored);
        this.trainingPeriod.set(data.trainingPeriod || this.trainingPeriod());
        this.testingPeriod.set(data.testingPeriod || this.testingPeriod());
        this.simulationPeriod.set(data.simulationPeriod || this.simulationPeriod());
      } catch (e) {
        console.warn('Failed to load stored date ranges');
      }
    }
  }

  private storeValidatedData() {
    if (this.validationResult()?.isValid) {
      const data = {
        trainingPeriod: this.trainingPeriod(),
        testingPeriod: this.testingPeriod(),
        simulationPeriod: this.simulationPeriod(),
        validationResult: this.validationResult()
      };
      localStorage.setItem('dateRanges', JSON.stringify(data));
    }
  }

  nextStep() {
    if (this.validationResult()?.isValid) {
      this.router.navigate(['/model-training']);
    }
  }

  calculateDays(startDate: string, endDate: string): number {
    const start = new Date(startDate);
    const end = new Date(endDate);
    const diffTime = Math.abs(end.getTime() - start.getTime());
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24)) + 1; // +1 to include both start and end dates
  }
}
