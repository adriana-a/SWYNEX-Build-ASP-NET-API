# Order Service – Task 02

## Project overview

This project was created as part of the .NET Development Internship at Swynex.

It continues the work completed in Task 01 by adding an ASP.NET Core Web API to the existing order model and validation rules.

The API allows users to retrieve all orders, retrieve a specific order and create new orders.

## Input data

The project uses the supplied practice data:

- `practice-data.csv` – original dataset containing 24 synthetic order records.
- `practice-data-working.csv` – working copy used by the application.
- `data-dictionary.csv` – description of the input fields.
- `mock-input.json` – alternative representation of the supplied data.
- `validation-template.csv` – original validation documentation template.

The original dataset remains unchanged. Additional synthetic records are used to test the API.

## Project structure

- `ServiceOrder/Models` – order model and supported order statuses.
- `ServiceOrder/Validation` – validation logic used when loading orders from CSV.
- `ServiceOrder/Data` – CSV loader, input files and in-memory order store.
- `ServiceOrder/Controllers` – HTTP endpoints.
- `ServiceOrder/Evidence` – validation results and screenshots.
- `ServiceOrder/ServiceOrder.http` – example HTTP requests.
- `ServiceOrder.Tests` – unit tests.

## Implementation decisions

- The order model and validation rules from Task 01 were retained.
- Order and customer identifiers are stored as strings to preserve their original format.
- Decimal is used for order totals to support fractional values. No currency is specified in the supplied data.
- DateOnly is used because the supplied records contain dates without a time component.
- Nullable properties preserve missing input values instead of replacing them with defaults.
- Orders are loaded from the working CSV file when the application starts.
- CSV records are converted into strongly typed objects and validated before being stored.
- Orders are stored in memory rather than in a database.
- Dependency Injection is used to provide the order store to the controller.
- The order store is registered as a Singleton so that requests share the same collection.
- Access to the collection is synchronized using a lock.
- JSON property names use snake_case to match the supplied input data.
- Order statuses are represented as strings in JSON.
- Order identifiers are supplied by the client and must be unique.
- Order identifier comparisons are case-sensitive.

These decisions are based on the scope of the simulated service rather than confirmed production requirements.

## Data workflow

The original CSV file is preserved and its working copy is loaded when the application starts.

OrderCsvLoader converts each record into an Order object and validates it using OrderValidator.

Valid orders are stored in OrderStore and made available through OrderController.

New orders received through the API are validated before being added to the in-memory collection. Neither CSV file is modified.

## API endpoints

| Method | Endpoint | Description | Status codes |
|---|---|---|---|
| GET | /api/orders | Retrieve all orders | 200 |
| GET | /api/orders/{id} | Retrieve an order by ID | 200, 404 |
| POST | /api/orders | Create a new order | 201, 400, 409 |

## Validation

The API uses the Data Annotations defined in Task 01.

| Field | Validation rule |
|---|---|
| order_id | Required; ORDER- followed by four ASCII digits. Must be unique. |
| customer_id | Required; CUSTOMER- followed by three ASCII digits. |
| total | Required; greater than zero and within the decimal type range. |
| status | Required; pending, open or closed. |
| created_date | Required; a valid calendar date. |

Invalid CSV records are rejected when the application starts.

ASP.NET Core automatically validates incoming order objects and returns HTTP 400 when validation fails.

Duplicate order identifiers are checked separately and return HTTP 409.

## Run the project

Requirements:

- .NET 11 SDK
- Visual Studio with ASP.NET and web development support (optional)

Clone the repository and open `ServiceOrder/ServiceOrder.slnx` in Visual Studio.

Select ServiceOrder as the startup project and run the application.

Alternatively, open a terminal in the repository root and run:

```bash
cd ServiceOrder
dotnet run
```

Use the localhost address displayed in the console and append `/api/orders` to retrieve all orders.

## Testing

### Unit tests

The five xUnit tests from Task 01 were retained to verify the existing order validation rules.

All five unit tests passed after the API implementation.

To run the tests from the repository root:

```bash
dotnet test ServiceOrder.Tests/ServiceOrder.Tests.csproj
```

### HTTP requests

The `ServiceOrder/ServiceOrder.http` file contains example requests used to test the API.

Start the application and update the host address in the HTTP file if necessary.

Run the requests in the order provided in the file. The valid POST request must be sent before retrieving the newly created order or testing duplicate identifiers.

Restart the application before repeating the complete test sequence to restore the initial dataset of 24 orders.

The following cases were tested:

| Test ID | Test case | Expected status |
|---|---|---|
| T01 | Create a valid order | 201 Created |
| T02 | Missing customer ID | 400 Bad Request |
| T03 | Negative order total | 400 Bad Request |
| T04 | Retrieve all orders | 200 OK |
| T05 | Retrieve an existing order | 200 OK |
| T06 | Retrieve a nonexistent order | 404 Not Found |
| T07 | Retrieve a newly created order | 200 OK |
| T08 | Create an order with a duplicate ID | 409 Conflict |

Expected and observed results are recorded in `ServiceOrder/Evidence/validation-results.csv`.

Screenshots of the HTTP responses and unit test results are stored in `ServiceOrder/Evidence`.

## Limitations

- Orders are stored in memory. Newly created records are lost when the application stops.
- The CSV loader is designed for the supplied dataset and does not support all possible CSV formats.
- The API does not include authentication or authorization.
- Updating and deleting orders are outside the current project scope.
- Validation rules are based on assumptions made from the supplied practice data.
