export interface ProductSummary {
    id: number;
    name: string;
    price: number;
    tag: string;
    releaseDate: string
}

export interface ProductDetails {
    id: number;
    name: string;
    price: number;
    tagId: number;
    releaseDate: string;
}

export interface ProductInput {
    name: string;
    price: number;
    tagId: number;
    releaseDate: string;
}