![ECommerce API Banner](./banner.svg)

# 🛒 ECommerce API

Una **API RESTful** desarrollada en **.NET 8** para la gestión de usuarios, autenticación JWT y operaciones CRUD sobre productos.

---

## 🚀 Características principales

- 🔐 **Autenticación y registro** de usuarios con **JWT (JSON Web Token)**.  
- 👥 Roles de usuario (`Admin`, `Customer`) para control de acceso.  
- 🧱 Arquitectura **limpia** dividida en capas:
  - `ECommerce.API` → Controladores y configuración.
  - `ECommerce.Core` → Entidades, interfaces y modelos.
  - `ECommerce.Infrastructure` → Repositorios, persistencia y dependencias.
- 🧾 **Documentación Swagger** integrada.
- 🗄️ Integración con base de datos relacional mediante **Entity Framework Core**.
- 🌍 **CORS configurado** para desarrollo y acceso desde frontends locales.

---

## ⚙️ Requisitos previos

Asegúrate de tener instalados:

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [SQL Server o SQLite](https://www.microsoft.com/en-us/sql-server)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o VS Code
- Git

---

## 🧩 Instalación y ejecución

```bash
# Clonar el repositorio
git clone https://github.com/LeonardoVS30/ecommerce-api.git

# Entrar en el directorio del proyecto
cd ecommerce-api

# Restaurar dependencias
dotnet restore

# Ejecutar la API
dotnet run --project ECommerce.API
````

Una vez ejecutado, abre tu navegador en:

👉 `https://localhost:7143`
👉 `http://localhost:5143` *(Swagger UI)*

---

## 🔑 Configuración del JWT

En `appsettings.json`, define los valores de autenticación:

```json
"JwtSettings": {
  "Secret": "clave_super_secreta_para_tokens",
  "Issuer": "ECommerceAPI",
  "Audience": "ECommerceClient",
  "ExpirationMinutes": 60
}
```

---

## 🧠 Estructura del proyecto

```
ECommerce.API/
│
├── Controllers/
│   ├── AuthController.cs
│   └── ProductsController.cs
│
├── Program.cs
│
ECommerce.Core/
│   ├── Entities/
│   ├── Interfaces/
│   └── Models/
│
ECommerce.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   └── DependencyInjection.cs
│
└── ECommerce.sln
```

---

## 🧾 Endpoints principales

### Autenticación (`/api/auth`)

| Método | Endpoint    | Descripción                           |
| ------ | ----------- | ------------------------------------- |
| `POST` | `/register` | Registra un nuevo usuario             |
| `POST` | `/login`    | Inicia sesión y devuelve el token JWT |

### Productos (`/api/products`)

| Método   | Endpoint | Descripción                     | Rol requerido |
| -------- | -------- | ------------------------------- | ------------- |
| `GET`    | `/`      | Obtiene todos los productos     | Público       |
| `GET`    | `/{id}`  | Obtiene un producto por ID      | Público       |
| `POST`   | `/`      | Crea un producto nuevo          | Admin         |
| `PUT`    | `/{id}`  | Actualiza un producto existente | Admin         |
| `DELETE` | `/{id}`  | Elimina un producto             | Admin         |

---

## 🧰 Tecnologías utilizadas

* **C# / .NET 8**
* **Entity Framework Core**
* **JWT Authentication**
* **BCrypt.Net** para encriptar contraseñas
* **Swagger / OpenAPI**
* **SQL Server / SQLite** (configurable)

---

## 🧪 Pruebas con Swagger

Una vez corriendo la API, entra en:

➡️ `http://localhost:5143/swagger`

Ahí podrás probar endpoints, autenticación y CRUD de productos.

---

## 🧑‍💻 Autor

**Leonardo Verdesoto**
Estudiante de Ingeniería en Software
📍 Ecuador
🌐 [github.com/LeonardoVS30](https://github.com/LeonardoVS30)

---

## 📄 Licencia

Este proyecto se distribuye bajo la licencia **MIT**.

```
