import { AfterViewInit, Component, ElementRef, OnDestroy, ViewChild, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import Chart from 'chart.js/auto';

type QueryStat = {
  queryHash: string;
  sqlText: string;
  tableName: string;
  executionCount: number;
  averageDurationMs: number;
  maxDurationMs: number;
  lastExecutionTime: string;
  usesFullScan: boolean;
};

type TableSize = {
  schemaName: string;
  tableName: string;
  rowCount: number;
  reservedMb: number;
  usedMb: number;
};

type IndexInfo = {
  tableName: string;
  indexName: string;
  isUnique: boolean;
  keyColumns: string[];
  includedColumns: string[];
};

type TuningRecommendation = {
  code: string;
  severity: string;
  title: string;
  detail: string;
  tableName: string;
  queryHash: string | null;
};

type DashboardResponse = {
  topSlowQueries: QueryStat[];
  largestTables: TableSize[];
  indexes: IndexInfo[];
  recommendations: TuningRecommendation[];
};

@Component({
  selector: 'ql-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements AfterViewInit, OnDestroy {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5088';
  private chart: Chart | undefined;

  @ViewChild('durationChart') private readonly durationChart?: ElementRef<HTMLCanvasElement>;

  dashboard: DashboardResponse | null = null;
  loading = true;
  error = '';

  ngAfterViewInit(): void {
    this.loadDashboard();
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  refresh(): void {
    this.loadDashboard();
  }

  trackByHash(_: number, query: QueryStat): string {
    return query.queryHash;
  }

  trackByIndex(_: number, index: IndexInfo): string {
    return `${index.tableName}:${index.indexName}`;
  }

  trackByRecommendation(_: number, recommendation: TuningRecommendation): string {
    return `${recommendation.code}:${recommendation.tableName}:${recommendation.queryHash ?? 'table'}`;
  }

  formatNumber(value: number): string {
    return new Intl.NumberFormat('en-US').format(value);
  }

  private loadDashboard(): void {
    this.loading = true;
    this.error = '';

    this.http.get<DashboardResponse>(`${this.apiBaseUrl}/api/dashboard`).subscribe({
      next: (dashboard) => {
        this.dashboard = dashboard;
        this.loading = false;
        queueMicrotask(() => this.renderChart(dashboard.topSlowQueries));
      },
      error: () => {
        this.error = 'Unable to load QueryLens metrics. Confirm the API is running on port 5088.';
        this.loading = false;
      }
    });
  }

  private renderChart(queries: QueryStat[]): void {
    const canvas = this.durationChart?.nativeElement;

    if (!canvas) {
      return;
    }

    this.chart?.destroy();
    this.chart = new Chart(canvas, {
      type: 'bar',
      data: {
        labels: queries.map((query) => query.queryHash),
        datasets: [
          {
            label: 'Average duration (ms)',
            data: queries.map((query) => query.averageDurationMs),
            backgroundColor: '#0f766e',
            borderRadius: 4
          },
          {
            label: 'Max duration (ms)',
            data: queries.map((query) => query.maxDurationMs),
            backgroundColor: '#b45309',
            borderRadius: 4
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'bottom'
          }
        },
        scales: {
          y: {
            beginAtZero: true
          }
        }
      }
    });
  }
}

