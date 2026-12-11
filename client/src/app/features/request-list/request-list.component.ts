import { AsyncPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { Store } from '@ngrx/store';
import { RequestStatus } from '../../models/parts-request';
import { PartsRequestsActions } from '../../store/parts-requests.actions';
import { partsRequestsFeature } from '../../store/parts-requests.reducer';

/** Allowed next steps in the approval workflow, mirrored from the API rules. */
export const NEXT_STATUSES: Record<RequestStatus, RequestStatus[]> = {
  Pending: ['Approved', 'Rejected'],
  Approved: ['Fulfilled'],
  Rejected: [],
  Fulfilled: [],
};

@Component({
  selector: 'app-request-list',
  standalone: true,
  imports: [AsyncPipe, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './request-list.component.html',
  styleUrl: './request-list.component.scss',
})
export class RequestListComponent implements OnInit {
  private readonly store = inject(Store);
  readonly requests$ = this.store.select(partsRequestsFeature.selectRequests);
  readonly loading$ = this.store.select(partsRequestsFeature.selectLoading);
  readonly error$ = this.store.select(partsRequestsFeature.selectError);
  readonly statuses: RequestStatus[] = ['Pending', 'Approved', 'Rejected', 'Fulfilled'];
  readonly next = NEXT_STATUSES;
  filter: RequestStatus | undefined;

  ngOnInit(): void {
    this.store.dispatch(PartsRequestsActions.load({}));
  }

  onFilter(value: string): void {
    this.filter = (value || undefined) as RequestStatus | undefined;
    this.store.dispatch(PartsRequestsActions.load({ status: this.filter }));
  }

  move(id: number, status: RequestStatus): void {
    this.store.dispatch(PartsRequestsActions.changeStatus({ id, status }));
  }
}
