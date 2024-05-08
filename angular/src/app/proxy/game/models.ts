import type { EntityDto } from '@abp/ng.core';

export interface SelectedWordDto extends EntityDto<string> {
  result?: string;
  word?: string;
  positionCorrect?: boolean;
  syllablesCorrect?: boolean;
}

export interface SymbolDto extends EntityDto<string> {
  characters?: string;
  symbolGroupId?: string;
  symbolGroup: SymbolGroupDto;
  previousSymbolId?: string;
  previousSymbol: SymbolGroupDto;
  symbols: SymbolGroupDto[];
}

export interface SymbolGroupDto extends EntityDto<string> {
  symbols: SymbolGroupDto[];
}

export interface SymbolResultDto extends EntityDto<string> {
  student?: string;
  symbol?: string;
  difficultyLevel?: string;
}

export interface WordDto extends EntityDto<string> {
  textString?: string;
  syllablesCount: number;
  soundFilename?: string;
  pictureFilename?: string;
}
