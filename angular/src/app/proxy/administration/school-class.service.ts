import type { SchoolClassDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SchoolClassService {
  apiName = 'Default';
  

  create = (input: SchoolClassDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SchoolClassDto>({
      method: 'POST',
      url: '/api/app/school-class',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/school-class/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SchoolClassDto>({
      method: 'GET',
      url: `/api/app/school-class/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<SchoolClassDto>>({
      method: 'GET',
      url: '/api/app/school-class',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: SchoolClassDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SchoolClassDto>({
      method: 'PUT',
      url: `/api/app/school-class/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
