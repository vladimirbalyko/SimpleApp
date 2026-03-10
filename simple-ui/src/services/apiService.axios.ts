import axios from "axios";
import type { ExternalObject } from "./models/ExternalObject";

class ExternalAxiosApiService {
    private api = axios.create({
        baseURL: "https://localhost:7286/api/v1",
        headers: {
            "Content-Type": "application/json",
        },
    });

    // GET all external objects
    public async getExternalObjects(): Promise<ExternalObject[]> {
        const { data } = await this.api.get<ExternalObject[]>(
            "/external-objects"
        );
        return data;
    }

    public async syncExternalObjects(): Promise<ExternalObject[]> {
        const result = await this.api.post("/external-objects/sync");
        return result.data;
    }

    // POST - Create a new external object
    public async createExternalObject(
        object: ExternalObject
    ): Promise<ExternalObject> {
        const { data } = await this.api.post<ExternalObject>(
            "/external-objects",
            object
        );
        return data;
    }

    // PUT - Update an external object
    public async updateExternalObject(
        id: number,
        object: ExternalObject
    ): Promise<ExternalObject> {
        const { data } = await this.api.put<ExternalObject>(
            `/external-objects/${id}`,
            object
        );
        return data;
    }

    // GET - Get external objects from DB
    public async getExternalObjectsFromDb(): Promise<ExternalObject[]> {
        const { data } = await this.api.get<ExternalObject[]>(
            "/external-objects/db"
        );
        return data;
    }

    // DELETE - Delete an external object from DB
    public async deleteExternalObjectFromDb(id: string): Promise<void> {
        await this.api.delete(`/external-objects/db/${id}`);
    }

    // CREATE - Create an external object in DB
    public async createExternalObjectInDbAsync(object: ExternalObject): Promise<ExternalObject> {
        const { data } = await this.api.post<ExternalObject>(
            "/external-objects/db",
            object
        );
        return data;
    }
}

export const externalApiService = new ExternalAxiosApiService();