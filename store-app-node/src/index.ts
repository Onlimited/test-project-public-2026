import express from 'express'
import productsRoute from './routes/products.route'
import dotenv from 'dotenv'

dotenv.config()

const app = express()
app.use(express.json())

app.use('/products', productsRoute)

app.listen(5079, () => console.log(`Server running at http://localhost:5079`))
