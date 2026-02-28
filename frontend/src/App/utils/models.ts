export interface Place {
  name: string;
  description: string;
  lat: number;
  lon: number;
  displayName?: string;
  address?: {
    road?: string;
    suburb?: string;
    city?: string;
  };
}

export interface Message {
  role: 'user' | 'assistant';
  content: string;
  places?: Place[];
  error?: boolean;
}

export interface Location {
  city: string;
  region: string;
  country: string;
  lat?: number;
  lon?: number;
}