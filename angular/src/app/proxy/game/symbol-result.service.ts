import type { SymbolResultDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SymbolResultService {
  apiName = 'Default';
  

  create = (input: SymbolResultDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolResultDto>({
      method: 'POST',
      url: '/api/app/symbol-result',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/symbol-result/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolResultDto>({
      method: 'GET',
      url: `/api/app/symbol-result/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<SymbolResultDto>>({
      method: 'GET',
      url: '/api/app/symbol-result',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: SymbolResultDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolResultDto>({
      method: 'PUT',
      url: `/api/app/symbol-result/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
