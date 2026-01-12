# Store App

Simple store application with a REST API, using express, prisma and Docker.

### Features

- REST API for managing products and ingredients
- Prisma for database access
- Docker for containerization

## Prerequisites

- Node.js 22.x
- Docker

## Getting started

Start the database in docker:

```bash
docker compose up db
```

Install packages (if not installed)

```bash
npm install
```

Run the database commands in next section to set it up (only needed once)

Run the api:

```bash
npm run dev
```

## Setup database

Generate Prisma Client

```bash
npm run prisma:generate
```

Push schema to database

```bash
npm run prisma:push
```

To seed the database

```bash
npm run prisma:seed
```

## Endpoints

### Products

| Method | Endpoint       | Description                       |
| ------ | -------------- | --------------------------------- |
| GET    | /products      | List all products                 |
