// This file sets up Jest mocks for prisma and DTOs for all tests

jest.mock('../src/db/prisma-client', () => ({
  prisma: {
    product: {
      findMany: jest.fn().mockResolvedValue([
        {
          id: 1,
          name: 'Test Product',
          ingredients: [
            { id: 10, name: 'Salt' },
            { id: 11, name: 'Sugar' },
          ],
        },
      ]),
    },
  },
}))
jest.mock('../src/models/product.model', () => ({
  toProductDto: (products: any) => products,
}))
