import type { EntityDto } from '@abp/ng.core';

export interface SchoolClassDto extends EntityDto<string> {
  name?: string;
  schoolYear?: string;
}

export interface SchoolYearDto extends EntityDto<string> {
  name?: string;
}

export interface StudentDto extends EntityDto<string> {
  userId?: string;
  qrCodeIdentifier?: string;
  schoolClass?: string;
}

export interface TeacherDto extends EntityDto<string> {
  userId?: string;
  schoolClass?: string;
}
