using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// --- CREATE employee ---
app.MapPost("/employees", async (Employee emp, AppDbContext db) =>
{
    // Validate Name
    if (string.IsNullOrWhiteSpace(emp.Name))
        return Results.BadRequest(new { error = "Name cannot be empty" });

    // Unique Email Validation
    bool exists = await db.Employees.AnyAsync(e => e.Email == emp.Email);
    if (exists)
        return Results.BadRequest(new { error = "Email already exists" });

    db.Employees.Add(emp);
    await db.SaveChangesAsync();

    return Results.Created($"/employees/{emp.Id}", emp);
});

// --- LIST all employees ---
app.MapGet("/employees", async (AppDbContext db) =>
{
    var employees = await db.Employees.ToListAsync();
    return Results.Ok(employees);
});

// --- GET by ID ---
app.MapGet("/employees/{id}", async (int id, AppDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);

    return employee is not null
        ? Results.Ok(employee)
        : Results.NotFound(new { error = "Employee not found" });
});

app.Run();
