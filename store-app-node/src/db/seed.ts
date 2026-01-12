import { prisma } from './prisma-client'

async function main() {
  if ((await prisma.product.count()) == 0) {
    const product1 = await prisma.product.create({
      data: {
        name: 'Chocolate Cake',
      },
    })
    const product2 = await prisma.product.create({
      data: {
        name: 'Vanilla Ice Cream',
      },
    })
    const product3 = await prisma.product.create({
      data: {
        name: 'Strawberry Smoothie',
      },
    })
    const product4 = await prisma.product.create({
      data: {
        name: 'Fruit Salad',
      },
    })

    console.log({ product1, product2, product3, product4 })
  }
}

main()
  .then(async () => {
    await prisma.$disconnect()
  })
  .catch(async (e) => {
    console.error(e)
    await prisma.$disconnect()
    process.exit(1)
  })
