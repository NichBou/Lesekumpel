import type { SchoolYearDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SelectedYearService {
  apiName = 'Default';
  

  create = (input: SchoolYearDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SchoolYearDto>({
      method: 'POST',
      url: '/api/app/selected-year',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/selected-year/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SchoolYearDto>({
      method: 'GET',
      url: `/api/app/selected-year/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<SchoolYearDto>>({
      method: 'GET',
      url: '/api/app/selected-year',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: SchoolYearDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SchoolYearDto>({
      method: 'PUT',
      url: `/api/app/selected-year/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
