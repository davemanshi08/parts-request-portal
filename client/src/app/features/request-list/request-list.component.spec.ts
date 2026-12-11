import { NEXT_STATUSES } from './request-list.component';

describe('approval workflow', () => {
  it('only lets pending requests be approved or rejected', () => {
    expect(NEXT_STATUSES.Pending).toEqual(['Approved', 'Rejected']);
    expect(NEXT_STATUSES.Approved).toEqual(['Fulfilled']);
    expect(NEXT_STATUSES.Rejected).toEqual([]);
    expect(NEXT_STATUSES.Fulfilled).toEqual([]);
  });
});
