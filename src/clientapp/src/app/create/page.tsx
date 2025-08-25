'use client'

import { useEffect, useState } from 'react'
import { ProductService } from '../../services/product'
import { Category, Product } from '../../types/index'
import { CategoryService } from '@/services/category'
import Link from 'next/link'

const productService = new ProductService()
const categoryService = new CategoryService()

export default function CreateProductPage() {
  const [name, setName] = useState('')
  const [price, setPrice] = useState<number | ''>('')
  const [category, setCategory] = useState('')
  const [categories, setCategories] = useState<Category[]>([])
  const [message, setMessage] = useState('')

  useEffect(() => {
    const fetchCategories = async () => {
      try {
        const data = await categoryService.listAll()
        setCategories(data)
      } catch (error) {
        console.error('Erro ao carregar categorias', error)
      }
    }
    fetchCategories()
  }, [])

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()

    if (!name || price === '' || price <= 0) {
      setMessage('Verifique campos com valores inválidos')
      return
    }

    const newProduct: Product = {
      name,
      price: Number(price),
      category
    }

    try {
      await productService.create(newProduct)
      setMessage('Produto criado com sucesso!')
      setName('')
      setPrice('')
      setCategory('')
    } catch (error) {
      setMessage('Erro ao criar produto')
      console.error(error)
    }
  }

  return (
    <div className='min-h-screen flex items-center justify-center bg-gray-100 p-4'>
      <div className='w-full max-w-md bg-white shadow-lg rounded-2xl p-6'>
        <h1 className='text-2xl font-bold mb-4 text-center text-gray-800'>
          Criar Produto
        </h1>

        <form onSubmit={handleSubmit} className='space-y-4'>
          <div>
            <label className='block text-gray-700 font-medium'>Nome</label>
            <input
              type='text'
              value={name}
              onChange={(e) => setName(e.target.value)}
              className='w-full mt-1 p-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 text-black bg-white'
            />
          </div>

          <div>
            <label className='block text-black bg-white font-medium'>Preço</label>
            <input
              type='number'
              value={price}
              min='0'
              onChange={(e) => setPrice(e.target.valueAsNumber || '')}
              className='w-full mt-1 p-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 text-black bg-white'
            />
          </div>

          <div>
            <label className='block text-black bg-white font-medium'>Categoria</label>
            <select
              value={category}
              onChange={(e) => setCategory(e.target.value)}
              className='w-full mt-1 p-2 border border-gray-300 rounded-lg bg-white focus:outline-none focus:ring-2 focus:ring-blue-500 text-black bg-white'
            >
                <option value=''>Selecione...</option>
                {categories.map((cat, index) => (
                  <option key={index} value={cat.name}>
                    {cat.name}
                  </option>
                ))}
            </select>
          </div>

          <button
            type='submit'
            className='w-full bg-blue-600 text-white py-2 rounded-lg hover:bg-blue-700 transition'
          >
            Criar
          </button>
        </form>
        
        <div className='flex justify-center mt-4'>
          <Link
            href='/'
            className='bg-blue-600 text-white px-4 py-2 rounded-lg shadow hover:bg-blue-700 transition text-center'
          >
            Voltar para Lista
          </Link>
        </div>

        {message && (
          <p className='mt-4 text-center font-medium text-black'>{message}</p>
        )}
      </div>
    </div>
  )
}
