import { TestBed } from '@angular/core/testing';
import { MockStore, provideMockStore } from '@ngrx/store/testing';
import { PartsRequestsActions } from '../../store/parts-requests.actions';
import { RequestFormComponent, VIN_PATTERN } from './request-form.component';

describe('RequestFormComponent', () => {
  let store: MockStore;

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [RequestFormComponent], providers: [provideMockStore()] });
    store = TestBed.inject(MockStore);
    spyOn(store, 'dispatch');
  });

  it('accepts valid VINs and rejects I/O/Q', () => {
    expect(VIN_PATTERN.test('1HGCM82633A004352')).toBeTrue();
    expect(VIN_PATTERN.test('1HGCM82633A00435O')).toBeFalse();
    expect(VIN_PATTERN.test('SHORT')).toBeFalse();
  });

  it('does not dispatch when invalid', () => {
    const c = TestBed.createComponent(RequestFormComponent).componentInstance;
    c.submit();
    expect(store.dispatch).not.toHaveBeenCalled();
  });

  it('dispatches create with an upper-cased VIN', () => {
    const c = TestBed.createComponent(RequestFormComponent).componentInstance;
    c.form.setValue({ partNumber: 'BP-100', description: 'Brake pad', quantity: 2, vin: '1hgcm82633a004352', requestedBy: 'Asha' });
    c.submit();
    expect(store.dispatch).toHaveBeenCalledWith(PartsRequestsActions.create({
      request: { partNumber: 'BP-100', description: 'Brake pad', quantity: 2, vin: '1HGCM82633A004352', requestedBy: 'Asha' },
    }));
  });
});
