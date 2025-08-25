import { Product } from '../types/index'
import { API_ROUTES } from '../routes'
import { BASE_URL } from '../config'

export class ProductService {

  public async listAll(): Promise<Product[]> {
    const res = await fetch(`${BASE_URL}${API_ROUTES.PRODUCTS}`)
    if (!res.ok) throw new Error('Erro ao obter produtos')
    return res.json()
  }

  public async getById(id: string): Promise<Product> {
    const res = await fetch(`${BASE_URL}${API_ROUTES.PRODUCTS}/${id}`)
    if (!res.ok) throw new Error('Produto não encontrado')
    return res.json()
  }

  public async create(product: Product): Promise<Product> {
    const res = await fetch(`${BASE_URL}${API_ROUTES.PRODUCTS}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(product),
    })
    if (!res.ok) throw new Error('Erro ao criar produto')
    return res.json()
  }
}
