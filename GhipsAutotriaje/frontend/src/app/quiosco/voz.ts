import { DestroyRef, Injectable, inject, signal } from '@angular/core';

/**
 * Lee en voz alta las instrucciones. Solo usa voces instaladas en el equipo: las otras envían el texto a internet.
 */
@Injectable()
export class Voz {
  private readonly sintetizador = globalThis.speechSynthesis as SpeechSynthesis | undefined;
  private voz?: SpeechSynthesisVoice;

  readonly disponible = signal(false);
  readonly hablando = signal(false);

  constructor() {
    const buscar = () => {
      const voces =
        this.sintetizador?.getVoices().filter((v) => v.localService && /^es\b/i.test(v.lang)) ?? [];
      this.voz = voces.find((v) => /CO|MX|US|419/.test(v.lang)) ?? voces[0];
      this.disponible.set(!!this.voz);
    };
    buscar();
    this.sintetizador?.addEventListener('voiceschanged', buscar);
    inject(DestroyRef).onDestroy(() => {
      this.sintetizador?.removeEventListener('voiceschanged', buscar);
      this.callar();
    });
  }

  leer(texto: string): void {
    this.callar();
    const lectura = new SpeechSynthesisUtterance(texto);
    lectura.voice = this.voz!;
    lectura.lang = this.voz!.lang;
    lectura.rate = 0.9;
    lectura.onend = lectura.onerror = () => this.hablando.set(false);
    this.hablando.set(true);
    this.sintetizador!.speak(lectura);
  }

  callar(): void {
    this.sintetizador?.cancel();
    this.hablando.set(false);
  }
}
