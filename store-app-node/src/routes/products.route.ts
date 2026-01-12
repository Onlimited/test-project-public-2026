import express, { Request, Response } from 'express'
import { prisma } from '../db/prisma-client'
import { toProductDto } from '../models/product.model'

const router = express.Router()

router.get('/', async (_req: Request, res: Response) => {
  const products = await prisma.product.findMany()
  res.json(toProductDto(products))
})

export default router
