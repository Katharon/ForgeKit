# Example Slice: Create Customer

## Goal

An authorized user can create a customer.

## Acceptance Criteria

- Customer name is required.
- Customer name must be unique where required by product rules.
- Created customer can be retrieved through the API.
- Frontend displays validation errors.
- Unauthorized users cannot create customers.

## Domain Impact

- Customer entity
- CustomerName value object if needed

## Application Impact

- CreateCustomerCommand
- CreateCustomerService/Handler
- ICustomerRepository

## Infrastructure Impact

- EF Customer mapping
- Repository implementation
- Migration

## API Impact

- POST /api/customers
- 201 Created on success
- ProblemDetails on validation failure

## Frontend Impact

- Create Customer form
- Zod schema
- React Hook Form
- TanStack mutation

## Tests

- Domain tests for CustomerName
- Application tests for create behavior
- Infrastructure repository test
- API integration test
- Frontend component test
- Playwright E2E smoke test if critical
