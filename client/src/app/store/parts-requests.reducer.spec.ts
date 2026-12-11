import { PartsRequest } from '../models/parts-request';
import { PartsRequestsActions } from './parts-requests.actions';
import { initialState, partsRequestsFeature } from './parts-requests.reducer';

const make = (id: number, status: PartsRequest['status'] = 'Pending'): PartsRequest => ({
  id, partNumber: `P-${id}`, description: 'Brake pad', quantity: 1, vin: '1HGCM82633A004352',
  requestedBy: 'Asha', status, inStock: true, createdAtUtc: '', updatedAtUtc: '',
});

describe('partsRequests reducer', () => {
  const reducer = partsRequestsFeature.reducer;

  it('sets loading on load', () => {
    expect(reducer(initialState, PartsRequestsActions.load({})).loading).toBeTrue();
  });

  it('stores loaded requests', () => {
    const state = reducer(initialState, PartsRequestsActions.loadSuccess({ requests: [make(1), make(2)] }));
    expect(state.requests.length).toBe(2);
    expect(state.loading).toBeFalse();
  });

  it('replaces an updated request in place', () => {
    const loaded = reducer(initialState, PartsRequestsActions.loadSuccess({ requests: [make(1), make(2)] }));
    const state = reducer(loaded, PartsRequestsActions.changeStatusSuccess({ request: make(2, 'Approved') }));
    expect(state.requests.find(r => r.id === 2)?.status).toBe('Approved');
    expect(state.requests.length).toBe(2);
  });

  it('prepends a created request', () => {
    const loaded = reducer(initialState, PartsRequestsActions.loadSuccess({ requests: [make(1)] }));
    const state = reducer(loaded, PartsRequestsActions.createSuccess({ request: make(5) }));
    expect(state.requests[0].id).toBe(5);
  });

  it('records errors', () => {
    expect(reducer(initialState, PartsRequestsActions.failure({ error: 'boom' })).error).toBe('boom');
  });
});
