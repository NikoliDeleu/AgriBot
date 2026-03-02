import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ChatbotService {
  sendMessage(text: string): Promise<string> {
    return Promise.resolve('echo: ' + text);
  }
}
