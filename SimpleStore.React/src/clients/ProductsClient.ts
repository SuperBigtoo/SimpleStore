import type {
    ProductDetails,
    ProductInput,
    ProductSummary
} from '../models/Product';
import type { Tag } from '../models/Tag';

const baseUrl = '/api';

async function checkResponse(response: Response): Promise<void> {
    if (!response.ok) {
        throw new Error(`Request failed: ${response.status} ${response.statusText}`);
    }
}

// GET: /api/products
export async function getProducts(): Promise<ProductSummary[]> {
    const response = await fetch(`${baseUrl}/products`);
    await checkResponse(response);
    return response.json();
}

// GET: /api/products/{id}
export async function getProduct(id: number): Promise<ProductDetails> {
    const response = await fetch(`${baseUrl}/products/${id}`);
    await checkResponse(response);
    return response.json();
}

// GET: /api/tags
export async function getTags(): Promise<Tag[]> {
    const response = await fetch(`${baseUrl}/tags`);
    await checkResponse(response);
    return response.json();
}

// POST: /api/products
export async function createProduct(product: ProductInput): Promise<void> {
    const response = await fetch(`${baseUrl}/products`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(product)
    });
    await checkResponse(response);
}

// PUT: /api/products/{id}
export async function updateProduct(id: number, product: ProductInput): Promise<void> {
    const response = await fetch(`${baseUrl}/products/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(product)
    });
    await checkResponse(response);
}

export async function deleteProduct(id: number): Promise<void> {
    const response = await fetch(`${baseUrl}/products/${id}`, {
        method: 'DELETE'
    });
    await checkResponse(response);
}