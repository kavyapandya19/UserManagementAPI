using UserManagementAPI.Models;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ 1. Error Handling FIRST
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ HTTPS
app.UseHttpsRedirection();

// ✅ 2. Authentication
app.UseMiddleware<AuthenticationMiddleware>();

// ✅ 3. Logging LAST
app.UseMiddleware<RequestResponseLoggingMiddleware>();

// =======================
// DATA
// =======================
var users = new List<User>();
int nextId = 1;

// ✅ Email validation helper
bool IsValidEmail(string email)
{
    return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
}

// =======================
// ENDPOINTS
// =======================

// ✅ GET all users
app.MapGet("/users", () => Results.Ok(users));

// ✅ GET by ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    return user is not null
        ? Results.Ok(user)
        : Results.NotFound(new { message = "User not found" });
});

// ✅ POST
app.MapPost("/users", (User newUser) =>
{
    if (string.IsNullOrWhiteSpace(newUser.Name))
        return Results.BadRequest("Name is required");

    if (string.IsNullOrWhiteSpace(newUser.Email) || !IsValidEmail(newUser.Email))
        return Results.BadRequest("Valid email is required");

    newUser.Id = nextId++;
    users.Add(newUser);

    return Results.Created($"/users/{newUser.Id}", newUser);
});

// ✅ PUT
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user is null)
        return Results.NotFound(new { message = "User not found" });

    if (string.IsNullOrWhiteSpace(updatedUser.Name))
        return Results.BadRequest("Name is required");

    if (string.IsNullOrWhiteSpace(updatedUser.Email) || !IsValidEmail(updatedUser.Email))
        return Results.BadRequest("Valid email is required");

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;

    return Results.Ok(user);
});

// ✅ DELETE
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user is null)
        return Results.NotFound(new { message = "User not found" });

    users.Remove(user);
    return Results.NoContent();
});

app.Run();