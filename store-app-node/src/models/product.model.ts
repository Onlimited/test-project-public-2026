import { Product } from '../../generated/prisma'

export interface ProductDto {
  id: number
  name: string
  available: boolean
}

type ProductWithIngredientsDto = Product

export function toProductDto(
  product: ProductWithIngredientsDto | ProductWithIngredientsDto[],
): ProductDto | ProductDto[] {
  if (Array.isArray(product)) return product.map((p) => toProductDto(p) as ProductDto)

  return {
    id: product.id,
    name: product.name,
    available: false,
  }
}
