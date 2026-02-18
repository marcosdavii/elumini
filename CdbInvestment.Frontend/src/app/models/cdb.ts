export interface CalculateCdbRequest {
  initialValue: number;
  months: number;
}

export interface CalculateCdbResponse {
  grossValue: number;
  netValue: number;
  taxRate: number;
  taxValue: number;
}
