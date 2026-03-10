import type { ExternalObject } from "./models/ExternalObject";

class ExternalApiService {
    private baseUrl: string = 'https://localhost:7286/api/v1';

    // GET all external objects
    async getExternalObjects(): Promise<ExternalObject[]> {
        try {
            const response = await fetch(`${this.baseUrl}/external-objects`);
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            const data = await response.json();
            return data;
        } catch (error) {
            console.error('Error fetching external objects:', error);
            throw error;
        }
    }

    // POST - Create a new external object
    async createExternalObject(object: ExternalObject): Promise<ExternalObject> {
        try {
            const response = await fetch(`${this.baseUrl}/external-objects`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(object),
            });
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            const data = await response.json();
            return data;
        } catch (error) {
            console.error('Error creating external object:', error);
            throw error;
        }
    }

    // PUT - Update an external object
    async updateExternalObject(id: number, object: ExternalObject): Promise<ExternalObject> {
        try {
            const response = await fetch(`${this.baseUrl}/external-objects/${id}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(object),
            });
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            const data = await response.json();
            return data;
        } catch (error) {
            console.error('Error updating external object:', error);
            throw error;
        }
    }
}

export const externalApiService = new ExternalApiService();
