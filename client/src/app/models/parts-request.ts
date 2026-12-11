export type RequestStatus = 'Pending' | 'Approved' | 'Rejected' | 'Fulfilled';

export interface PartsRequest {
  id: number;
  partNumber: string;
  description: string;
  quantity: number;
  vin: string;
  requestedBy: string;
  status: RequestStatus;
  inStock: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface CreatePartsRequest {
  partNumber: string;
  description: string;
  quantity: number;
  vin: string;
  requestedBy: string;
}
