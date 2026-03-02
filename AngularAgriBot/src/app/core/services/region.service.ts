import { Injectable } from '@angular/core';
import { Region } from '../models/region.model';

@Injectable({ providedIn: 'root' })
export class RegionService {
  private readonly storageKey = 'agrichat:regions';
  private regions: Region[] = this.load();

  getRegions(): Region[] {
    return [...this.regions];
  }

  addRegion(name: string): Region {
    const region: Region = {
      id: this.createId(),
      name: name.trim()
    };

    this.regions = [...this.regions, region];
    this.persist();
    return region;
  }

  updateRegion(id: string, name: string): Region | null {
    const normalizedName = name.trim();
    const index = this.regions.findIndex((region) => region.id === id);

    if (index === -1) {
      return null;
    }

    const updatedRegion: Region = { ...this.regions[index], name: normalizedName };
    this.regions = this.regions.map((region) => (region.id === id ? updatedRegion : region));
    this.persist();
    return updatedRegion;
  }

  deleteRegion(id: string): boolean {
    const next = this.regions.filter((region) => region.id !== id);

    if (next.length === this.regions.length) {
      return false;
    }

    this.regions = next;
    this.persist();
    return true;
  }

  private load(): Region[] {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return [
        { id: this.createId(), name: 'Kyiv' },
        { id: this.createId(), name: 'Lviv' },
        { id: this.createId(), name: 'Odesa' }
      ];
    }

    try {
      const parsed = JSON.parse(raw) as Region[];
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private persist(): void {
    localStorage.setItem(this.storageKey, JSON.stringify(this.regions));
  }

  private createId(): string {
    return `${Date.now()}-${Math.random().toString(36).slice(2, 9)}`;
  }
}
