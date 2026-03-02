import { Injectable } from '@angular/core';
import { Prediction } from '../models/prediction.model';

@Injectable({ providedIn: 'root' })
export class PredictionService {
  private readonly storageKey = 'agrichat:predictions';
  private predictions: Prediction[] = this.load();

  getPredictions(): Prediction[] {
    return [...this.predictions];
  }

  addPrediction(title: string, result: string): Prediction {
    const prediction: Prediction = {
      id: this.createId(),
      title: title.trim(),
      result: result.trim(),
      updatedAt: new Date().toISOString()
    };

    this.predictions = [...this.predictions, prediction];
    this.persist();
    return prediction;
  }

  updatePrediction(id: string, title: string, result: string): Prediction | null {
    const index = this.predictions.findIndex((prediction) => prediction.id === id);

    if (index === -1) {
      return null;
    }

    const updatedPrediction: Prediction = {
      ...this.predictions[index],
      title: title.trim(),
      result: result.trim(),
      updatedAt: new Date().toISOString()
    };

    this.predictions = this.predictions.map((prediction) => (prediction.id === id ? updatedPrediction : prediction));
    this.persist();
    return updatedPrediction;
  }

  deletePrediction(id: string): boolean {
    const next = this.predictions.filter((prediction) => prediction.id !== id);

    if (next.length === this.predictions.length) {
      return false;
    }

    this.predictions = next;
    this.persist();
    return true;
  }

  predict(input: unknown): Prediction {
    const rawInput = typeof input === 'string' ? input : JSON.stringify(input);
    return this.addPrediction('Auto prediction', `Calculation result: ${rawInput}`);
  }

  private load(): Prediction[] {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return [
        {
          id: this.createId(),
          title: 'Baseline wheat prediction',
          result: '3.2 t/ha at average soil moisture.',
          updatedAt: new Date().toISOString()
        }
      ];
    }

    try {
      const parsed = JSON.parse(raw) as Prediction[];
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private persist(): void {
    localStorage.setItem(this.storageKey, JSON.stringify(this.predictions));
  }

  private createId(): string {
    return `${Date.now()}-${Math.random().toString(36).slice(2, 9)}`;
  }
}
