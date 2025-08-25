import { Category } from '../types/index';
import { API_ROUTES } from '../routes';
import { BASE_URL } from '../config';

export class CategoryService {

  public async listAll(): Promise<Category[]> {
    const res = await fetch(`${BASE_URL}${API_ROUTES.CATEGORIES}`);
    if (!res.ok) throw new Error('Erro ao obter categorias');
    return res.json();
  }
}
