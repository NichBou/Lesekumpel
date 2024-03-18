import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'Lesekumpel',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44386/',
    redirectUri: baseUrl,
    clientId: 'Lesekumpel_App',
    responseType: 'code',
    scope: 'offline_access Lesekumpel',
    requireHttps: true,
  },
  apis: {
    default: {
      url: 'https://localhost:44386',
      rootNamespace: 'Lesekumpel',
    },
  },
} as Environment;
