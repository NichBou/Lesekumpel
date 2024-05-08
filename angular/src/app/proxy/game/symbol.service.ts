import type { SymbolDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SymbolService {
  apiName = 'Default';
  

  create = (input: SymbolDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolDto>({
      method: 'POST',
      url: '/api/app/symbol',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/symbol/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolDto>({
      method: 'GET',
      url: `/api/app/symbol/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<SymbolDto>>({
      method: 'GET',
      url: '/api/app/symbol',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: SymbolDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolDto>({
      method: 'PUT',
      url: `/api/app/symbol/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
