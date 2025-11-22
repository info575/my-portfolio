
# Blueprint

## Overview

This document outlines the structure and design of the FurnitureStore application. The application is built using a clean architecture approach with a .NET backend.

## Project Structure

The solution is divided into the following projects:

- **FurnitureStore.Domain:** Contains the core domain entities.
- **FurnitureStore.Application:** Contains application logic and interfaces.
- **FurnitureStore.Infrastructure:** Contains implementations for interfaces defined in the application layer, such as repositories.
- **FurnitureStore.Web:** The main web application project.

## Implemented Features

- **Product Listing:** Displays a list of products with their names and prices.

## Current Plan

- Create a new Razor component to display the product list.
- Inject the `IProductRepository` to fetch product data.
- Style the product list with a modern and clean design.
- Use a card-based layout for each product.
- Add a title to the page.
- Use a color palette that is easy on the eyes.
- Use a clean and readable font.
- Ensure the layout is responsive.

