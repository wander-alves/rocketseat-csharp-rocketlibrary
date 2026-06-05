# RocketLibrary

## About
This project is a part of Rocketseat CSharp course, where we must create a library API to register, list, update and delete books.

**Book Model**

- id: GUID (auto generated)
- title: string (min 2, max 120)
- author: string (min 2, max 120)
- genre: string ("ficção", "romance" or "mistério")
- price: decimal (min 0)
- stock: int (min 0)

**Contraints**

- A book with the same author and title cannot be registered.
- Price and stock cannot be negative.
- Genre must be in the mapped list of genres.
- When created, fill the CreatedAt field.
- When a book is updated, fill UpdatedAt field.

---

## Technologies

- CSharp
- DotNET
- Swagger

---

## How to Execute

**Requirements**

- Visual Studio
  - Web API Packages
  - Package Swashbuckle AspNetCore

```powershell
git clone https://github.com/wander-alves/rocketseat-csharp-rocketlibrary ./
dotnet build .\RocketLibrary\
.\RocketLibrary\bin\Debug\net10.0\RocketLibrary.exe

```
