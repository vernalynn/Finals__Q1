# Todo API - Finals Q1 Backend

This is a .NET 6/7/9 Web API (C#) backend for the Todo Management System. It serves as the backend for the React frontend (Finals_Q2).

## Features

- **In-Memory Storage**: Todos are stored in memory for simplicity (no database required).
- **CORS Configured**: Configured to allow requests from `http://localhost:5173` (React Vite dev server).
- **Validation**: Rejects creation or updates of todos with empty titles.

## API Endpoints

| Method   | Endpoint           | Description                                    | Status Codes                            |
|----------|--------------------|------------------------------------------------|-----------------------------------------|
| `GET`    | `/api/todos`       | Returns the list of all todos                  | `200 OK`                                |
| `POST`   | `/api/todos`       | Creates a new todo                             | `201 Created`, `400 Bad Request`        |
| `PUT`    | `/api/todos/{id}`  | Updates an existing todo                       | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/todos/{id}`  | Removes a todo                                 | `204 No Content`, `404 Not Found`       |

### Example Payloads

**POST /api/todos**
```json
{
  "title": "Buy groceries",
  "completed": false
}
```

**PUT /api/todos/{id}**
```json
{
  "title": "Buy groceries and cook dinner",
  "completed": true
}
```

## Running the API

1. Navigate to the `TodoApi` directory.
2. Run the application using the .NET CLI:
   ```bash
   dotnet run
   ```
3. The API will start and listen for incoming HTTP requests. The specific URL (e.g., `http://localhost:5000`) will be output in your console.
