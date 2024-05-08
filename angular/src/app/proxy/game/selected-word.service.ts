import type { SelectedWordDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SelectedWordService {
  apiName = 'Default';
  

  create = (input: SelectedWordDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SelectedWordDto>({
      method: 'POST',
      url: '/api/app/selected-word',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/selected-word/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SelectedWordDto>({
      method: 'GET',
      url: `/api/app/selected-word/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<SelectedWordDto>>({
      method: 'GET',
      url: '/api/app/selected-word',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: SelectedWordDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SelectedWordDto>({
      method: 'PUT',
      url: `/api/app/selected-word/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
