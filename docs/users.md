# Users API

Dokumentasi ini untuk modul CRUD users dengan hard delete.

## Base Contract

- Route prefix: `/api/users`
- Content type response: `application/json`
- List users memakai pagination dan sorting stabil `id desc`
- Error response memakai bentuk berikut:

```json
{
  "errors": [
    "The email is required!"
  ]
}
```

## GET `/api/users`

Headers:

```text
Accept: application/json
```

Query params:

- `page` default `1`
- `limit` default `10`, minimum `1`, maximum `100`

Response `200`:

```json
{
  "items": [
    {
      "id": 1,
      "name": "Ardi",
      "email": "ardi@example.com",
      "created_at": "2026-06-30T10:00:00Z",
      "updated_at": "2026-06-30T10:00:00Z"
    }
  ],
  "page": 1,
  "limit": 10,
  "total_items": 1,
  "total_pages": 1
}
```

## GET `/api/users/{id}`

Headers:

```text
Accept: application/json
```

Response `200`:

```json
{
  "id": 1,
  "name": "Ardi",
  "email": "ardi@example.com",
  "created_at": "2026-06-30T10:00:00Z",
  "updated_at": "2026-06-30T10:00:00Z"
}
```

Response `404`:

```json
{
  "errors": [
    "User not found."
  ]
}
```

## POST `/api/users`

Headers:

```text
Accept: application/json
Content-Type: application/json
```

Request body:

```json
{
  "name": "Ardi",
  "email": "ardi@example.com"
}
```

Response `201`:

```json
{
  "id": 1,
  "name": "Ardi",
  "email": "ardi@example.com",
  "created_at": "2026-06-30T10:00:00Z",
  "updated_at": "2026-06-30T10:00:00Z"
}
```

Kemungkinan error `400`:

- `The name is required!`
- `The email is required!`
- `The email format is invalid!`
- `The email already exists!`

## PUT `/api/users/{id}`

Headers:

```text
Accept: application/json
Content-Type: application/json
```

Request body:

```json
{
  "name": "Ardi Updated",
  "email": "ardi.updated@example.com"
}
```

Response `200`:

```json
{
  "id": 1,
  "name": "Ardi Updated",
  "email": "ardi.updated@example.com",
  "created_at": "2026-06-30T10:00:00Z",
  "updated_at": "2026-06-30T11:00:00Z"
}
```

## DELETE `/api/users/{id}`

Headers:

```text
Accept: application/json
```

Response `200`:

```json
{
  "message": "User deleted successfully."
}
```

Delete di endpoint ini adalah hard delete.
