Project Title:
Simple Payroll Management System (Event-Driven ASP.NET Core)

Description:
This project demonstrates an Event-Driven Architecture using ASP.NET Core Web API. Business actions publish immutable events that are handled asynchronously by multiple decoupled consumers.

Events Implemented:

HoursLoggedEvent

PayrollCalculatedEvent

TaxDeductionAppliedEvent

How to Run:

Clone repository

Run project

Use Swagger to test /api/payroll/log-hours
## Event Flow Diagram

PayrollController
  → PayrollService
  → HoursLoggedEvent
      → PayrollCalculationHandler
      → LoggingHandler
  → PayrollCalculatedEvent
      → TaxDeductionHandler
      → LoggingHandler
  → TaxDeductionAppliedEvent
      → PayslipHandler
      → LoggingHandler
