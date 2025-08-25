// app/page.tsx
'use client'

import { useEffect, useState } from 'react'
import { useRouter } from 'next/navigation'
import { ProductService } from '@/services/product'
import { Product } from '@/types'
import Link from 'next/link'

const productService = new ProductService()

export default function Home() {
  const [products, setProducts] = useState<Product[]>([])
  const router = useRouter()

  useEffect(() => {
    const fetchProducts = async () => {
      try {
        const data = await productService.listAll()
        setProducts(data)
      } catch (error) {
        console.error('Erro ao carregar produtos', error)
      }
    }
    fetchProducts()
  }, [])

  return (
    <div className='min-h-screen bg-gray-100 p-6'>
      <div className='flex justify-between items-center mb-6'>
        <h1 className='text-2xl font-bold text-black'>Lista de Produtos</h1>
        <Link
          href='/create'
          className='bg-blue-600 text-white px-4 py-2 rounded-lg shadow hover:bg-blue-700 transition'
        >
          Criar Produto
        </Link>
      </div>
      <div className='overflow-x-auto'>
        <table className='w-full border border-gray-300 bg-white rounded-lg shadow-md'>
          <thead>
            <tr className='bg-blue-600 text-white text-left'>
              <th className='p-3 border-b'>Nome</th>
              <th className='p-3 border-b'>Preço</th>
              <th className='p-3 border-b'>Categoria</th>
            </tr>
          </thead>
          <tbody>
            {products.map((p, index) => (
              <tr key={index} className='text-black hover:bg-gray-100'>
                <td className='p-3 border-b'>{p.name}</td>
                <td className='p-3 border-b'>R$ {p.price.toFixed(2)}</td>
                <td className='p-3 border-b'>{p.category}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
