import createClient from "openapi-fetch";
import type { paths } from "./schema";

const apiUrl = process.env.NEXT_PUBLIC_API_URL;

if (!apiUrl) {
    throw new Error("NEXT_PUBLIC_API_URL is not defined");
}

export const apiClient = createClient<paths>({
    baseUrl: apiUrl
});