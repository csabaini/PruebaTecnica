import { registerLocaleData } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import localeEs from '@angular/common/locales/es';
import { ApplicationConfig, LOCALE_ID, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding, withInMemoryScrolling } from '@angular/router';
import { routes } from './app.routes';
import { cargaInterceptor } from './core/interceptores/carga.interceptor';
import { erroresInterceptor } from './core/interceptores/errores.interceptor';
import { usuarioInterceptor } from './core/interceptores/usuario.interceptor';

registerLocaleData(localeEs);

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding(), withInMemoryScrolling({ scrollPositionRestoration: 'top' })),
    provideHttpClient(withInterceptors([usuarioInterceptor, cargaInterceptor, erroresInterceptor])),
    { provide: LOCALE_ID, useValue: 'es' },
  ],
};
