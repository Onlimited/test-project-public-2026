import request from 'supertest'
import express from 'express'
import productsRouter from '../src/routes/products.route'

// Import mocks so they are set up before tests
import './setupMocks'

describe('GET /products', () => {
  let app: express.Express

  beforeAll(() => {
    app = express()
    app.use(express.json())
    app.use('/products', productsRouter)
  })

  afterAll(() => {
    jest.resetModules()
  })

  it('should return a list of products with ingredients', async () => {
    const res = await request(app).get('/products')
    expect(res.status).toBe(200)
    expect(res.body).toEqual([
      {
        id: 1,
        name: 'Test Product',
        ingredients: [
          { id: 10, name: 'Salt' },
          { id: 11, name: 'Sugar' },
        ],
      },
    ])
  })
})
