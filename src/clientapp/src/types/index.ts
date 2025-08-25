export interface BaseInterface {
    id?: string
    name: string
}

export interface Product extends BaseInterface{
    price: number
    category: string
}

export interface Category extends BaseInterface {
}