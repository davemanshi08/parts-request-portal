import { HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, mergeMap, of, switchMap } from 'rxjs';
import { PartsRequestService } from '../services/parts-request.service';
import { PartsRequestsActions } from './parts-requests.actions';

const toMessage = (e: unknown) =>
  e instanceof HttpErrorResponse ? (e.error?.detail ?? e.message) : 'Unexpected error';

export const load = createEffect(
  (actions$ = inject(Actions), api = inject(PartsRequestService)) =>
    actions$.pipe(
      ofType(PartsRequestsActions.load),
      switchMap(({ status }) => api.getAll(status).pipe(
        map(requests => PartsRequestsActions.loadSuccess({ requests })),
        catchError(e => of(PartsRequestsActions.failure({ error: toMessage(e) }))),
      )),
    ),
  { functional: true },
);

export const create = createEffect(
  (actions$ = inject(Actions), api = inject(PartsRequestService)) =>
    actions$.pipe(
      ofType(PartsRequestsActions.create),
      mergeMap(({ request }) => api.create(request).pipe(
        map(created => PartsRequestsActions.createSuccess({ request: created })),
        catchError(e => of(PartsRequestsActions.failure({ error: toMessage(e) }))),
      )),
    ),
  { functional: true },
);

export const changeStatus = createEffect(
  (actions$ = inject(Actions), api = inject(PartsRequestService)) =>
    actions$.pipe(
      ofType(PartsRequestsActions.changeStatus),
      mergeMap(({ id, status }) => api.changeStatus(id, status).pipe(
        map(request => PartsRequestsActions.changeStatusSuccess({ request })),
        catchError(e => of(PartsRequestsActions.failure({ error: toMessage(e) }))),
      )),
    ),
  { functional: true },
);
