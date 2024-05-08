import type { SymbolGroupDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SymbolGroupService {
  apiName = 'Default';
  

  create = (input: SymbolGroupDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolGroupDto>({
      method: 'POST',
      url: '/api/app/symbol-group',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/symbol-group/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolGroupDto>({
      method: 'GET',
      url: `/api/app/symbol-group/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<SymbolGroupDto>>({
      method: 'GET',
      url: '/api/app/symbol-group',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: SymbolGroupDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SymbolGroupDto>({
      method: 'PUT',
      url: `/api/app/symbol-group/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
