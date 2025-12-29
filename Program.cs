builder.Services.AddControllers();

builder.Services.AddScoped<IEventBus, EventBus>();
builder.Services.AddScoped<IPayrollService, PayrollService>();

builder.Services.AddScoped<IEventHandler<HoursLoggedEvent>, PayrollCalculationHandler>();
builder.Services.AddScoped<IEventHandler<PayrollCalculatedEvent>, TaxDeductionHandler>();
builder.Services.AddScoped<IEventHandler<TaxDeductionAppliedEvent>, PayslipHandler>();

builder.Services.AddScoped<IEventHandler<HoursLoggedEvent>, LoggingHandler>();
builder.Services.AddScoped<IEventHandler<PayrollCalculatedEvent>, LoggingHandler>();
builder.Services.AddScoped<IEventHandler<TaxDeductionAppliedEvent>, LoggingHandler>();
