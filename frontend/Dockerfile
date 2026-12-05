FROM node:24-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .

ARG VITE_API_URL
ARG VITE_WS_URL

RUN npm run build

FROM devforth/spa-to-http:latest
COPY --from=build /app/dist/ .
