\# TrelloApi – Gestión de Tareas Colaborativas (API estilo Trello)



Una API RESTful construida en \*\*ASP.NET Core 8\*\* que permite gestionar tableros, listas y tareas de manera colaborativa, similar a la lógica de Trello.

Actualmente funciona en \*\*memoria local\*\* para pruebas y desarrollo, pero está preparada para conectarse a \*\*SQL Server\*\* usando Entity Framework Core.



\## 🚀 Funcionalidades principales

\- Crear, listar, actualizar y eliminar tareas.

\- Manejar tableros y asociar tareas.

\- Actualizar estados de tareas (ToDo, InProgress, Done).

\- Endpoints seguros con JWT (futuro despliegue).



\## 📂 Estructura

\- `Models/` → Modelos de datos (TaskItem, Board, etc.)

\- `Controllers/` → Controladores con endpoints REST.

\- `Program.cs` → Configuración inicial de la API.

\- `InMemoryStorage/` → Datos simulados en memoria.



\## 🔑 Endpoints principales

\- `GET /api/boards` → Obtener tableros.

\- `POST /api/boards` → Crear tablero.

\- `GET /api/boards/{id}/tasks` → Ver tareas de un tablero.

\- `POST /api/boards/{id}/tasks` → Agregar tarea.

\- `PUT /api/tasks/{id}` → Actualizar tarea.

\- `DELETE /api/tasks/{id}` → Eliminar tarea.



\## ▶️ Cómo ejecutar

1\. Clona este repositorio.

   ```bash

   git clone https://github.com/tuusuario/TrelloApi.git

   cd TrelloApi

