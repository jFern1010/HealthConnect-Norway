# HealthConnect Norway: API Documentation

Base URL (local): `http://localhost:5255`

> All data in this project is synthetic. No real patient information is used.

## Patients


### GET /api/patients
Returns all patients.

**Responses**
- `200 OK`: array of patients

```json
[
  {
    "id": 1,
    "firstName": "Kari",
    "lastName": "Nordmann",
    "gender": "female",
    "dateOfBirth": "1985-03-12"
  },
  {
    "id": 2,
    "firstName": "Ola",
    "lastName": "Nordmann",
    "gender": "male",
    "dateOfBirth": "1952-07-30"
  },
  {
    "id": 3,
    "firstName": "Sigrid",
    "lastName": "Hansen",
    "gender": "female",
    "dateOfBirth": "2001-11-05"
  }
]
```

### GET /api/patients/{id}
Returns one patient by id.

**Responses**
- ``200 OK``: the patient
- ``404 Not Found``: no patient with that id


### POST /api/patients
Creates a patient. The server assigns the id; any `id` in the request is ignored.

**Request body**

| Field | Type | Rules |
|---|---|---|
| firstName | string | Required, not blank, max 100 characters |
| lastName | string | Required, not blank, max 100 characters |
| gender | string | Required, one of the FHIR codes: `male`, `female`, `other`, `unknown` |
| dateOfBirth | date (`YYYY-MM-DD`) | Required, not in the future, on or after 1900-01-01 |

**Responses**
- ``201 Created``: the created patient, with a `location` header
- ``400 Bad Request``: validation failed or malformed JSON

## Error responses
All errors use the ProblemDetails format (RFC 9457):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "LastName": [
      "The LastName field is required."
    ]
  },
  "traceId": "00-06082a712e743064e4559928ea7544a4-1d6f37982f8d3160-00"
}
```

Each error includes a `traceId` that matches the server log entry for that request.
Unexpected server errors return a generic ``500`` without internal details.

## Known limitations
- Data is stored in memory and lost on restart (PostgreSQL planned)
- No authentication yet (planned)
- POST is not idempotent, so duplicate patients are possible (planned)