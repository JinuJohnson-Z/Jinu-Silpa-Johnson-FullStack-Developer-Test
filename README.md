\# C# and Angular Full-Stack Developer Test



This project demonstrates C# object-oriented programming, data

structures, ASP.NET Core REST API development, Angular development,

routing, dependency injection, route guards, full-stack integration,

and automated API testing.



\## Technologies



\- C#

\- .NET 10

\- ASP.NET Core Web API

\- Angular

\- TypeScript

\- HTML and CSS

\- RxJS

\- xUnit



\## Project Structure



\### OOP\_Test



Demonstrates:



\- Abstraction

\- Encapsulation

\- Inheritance

\- Polymorphism



\### BinarySearchTree



Implements:



\- Insertion

\- Searching

\- Deletion

\- In-order traversal



\### ProductApi



Provides RESTful CRUD endpoints:



\- GET `/api/products`

\- GET `/api/products/{id}`

\- POST `/api/products`

\- PUT `/api/products/{id}`

\- DELETE `/api/products/{id}`



\### ProductApi.Tests



Contains xUnit integration tests covering all Product API CRUD

operations and not-found responses.



\### product-ui



Angular application providing:



\- Login

\- Protected routes

\- Product list

\- Product details

\- Add product

\- Edit product

\- Delete product

\- Angular service and dependency injection



\## Run the Backend



Navigate to the API project:



```powershell

cd Backend\\FullStackDeveloperTest\\ProductApi\\ProductApi

dotnet run