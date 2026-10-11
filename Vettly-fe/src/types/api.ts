export type ApiError = {
  status: number;
  message: string;
  code?: string;
  fields?: Record<string, string[]>;
};

export type PaginatedResponse<TItem> = {
  data: TItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type ResponseDto<TData> = {
  data: TData;
  validation: {
    code: number;
    message?: string;
    messages?: string[];
    errors?: string[];
  };
};

export type ApiResponse<TData> = ResponseDto<TData>;

export type QueryParams = {
  page?: number;
  pageSize?: number;
  search?: string;
  sort?: string;
};
