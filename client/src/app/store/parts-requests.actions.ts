import { createActionGroup, emptyProps, props } from '@ngrx/store';
import { CreatePartsRequest, PartsRequest, RequestStatus } from '../models/parts-request';

export const PartsRequestsActions = createActionGroup({
  source: 'Parts Requests',
  events: {
    'Load': props<{ status?: RequestStatus }>(),
    'Load Success': props<{ requests: PartsRequest[] }>(),
    'Create': props<{ request: CreatePartsRequest }>(),
    'Create Success': props<{ request: PartsRequest }>(),
    'Change Status': props<{ id: number; status: RequestStatus }>(),
    'Change Status Success': props<{ request: PartsRequest }>(),
    'Failure': props<{ error: string }>(),
    'Clear Error': emptyProps(),
  },
});
