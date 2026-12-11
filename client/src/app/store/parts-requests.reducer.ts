import { createFeature, createReducer, on } from '@ngrx/store';
import { PartsRequest } from '../models/parts-request';
import { PartsRequestsActions } from './parts-requests.actions';

export interface PartsRequestsState {
  requests: PartsRequest[];
  loading: boolean;
  error: string | null;
}

export const initialState: PartsRequestsState = { requests: [], loading: false, error: null };

const upsert = (list: PartsRequest[], item: PartsRequest) =>
  list.some(r => r.id === item.id) ? list.map(r => (r.id === item.id ? item : r)) : [item, ...list];

export const partsRequestsFeature = createFeature({
  name: 'partsRequests',
  reducer: createReducer(
    initialState,
    on(PartsRequestsActions.load, PartsRequestsActions.create, PartsRequestsActions.changeStatus,
      state => ({ ...state, loading: true, error: null })),
    on(PartsRequestsActions.loadSuccess, (state, { requests }) => ({ ...state, requests, loading: false })),
    on(PartsRequestsActions.createSuccess, PartsRequestsActions.changeStatusSuccess,
      (state, { request }) => ({ ...state, requests: upsert(state.requests, request), loading: false })),
    on(PartsRequestsActions.failure, (state, { error }) => ({ ...state, error, loading: false })),
    on(PartsRequestsActions.clearError, state => ({ ...state, error: null })),
  ),
});
