import { Injectable } from '@angular/core';
import { Crop } from '../models/crop.model';

@Injectable({ providedIn: 'root' })
export class CropService {
  private readonly storageKey = 'agrichat:crops';
  private crops: Crop[] = this.load();

  getCrops(): Crop[] {
    return [...this.crops];
  }

  addCrop(name: string): Crop {
    const crop: Crop = {
      id: this.createId(),
      name: name.trim()
    };

    this.crops = [...this.crops, crop];
    this.persist();
    return crop;
  }

  updateCrop(id: string, name: string): Crop | null {
    const normalizedName = name.trim();
    const index = this.crops.findIndex((crop) => crop.id === id);

    if (index === -1) {
      return null;
    }

    const updatedCrop: Crop = { ...this.crops[index], name: normalizedName };
    this.crops = this.crops.map((crop) => (crop.id === id ? updatedCrop : crop));
    this.persist();
    return updatedCrop;
  }

  deleteCrop(id: string): boolean {
    const next = this.crops.filter((crop) => crop.id !== id);

    if (next.length === this.crops.length) {
      return false;
    }

    this.crops = next;
    this.persist();
    return true;
  }

  private load(): Crop[] {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return [
        { id: this.createId(), name: 'Wheat' },
        { id: this.createId(), name: 'Corn' },
        { id: this.createId(), name: 'Soy' }
      ];
    }

    try {
      const parsed = JSON.parse(raw) as Crop[];
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private persist(): void {
    localStorage.setItem(this.storageKey, JSON.stringify(this.crops));
  }

  private createId(): string {
    return `${Date.now()}-${Math.random().toString(36).slice(2, 9)}`;
  }
}
