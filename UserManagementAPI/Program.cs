using System.Runtime.CompilerServices;
using UserManagementAPI.Models;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// exception handling middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");

        context.Response.StatusCode = 500;

        await context.Response.WriteAsync("\"error\": \"unexpected server error.\"");
    }
});

// validation middleware
// if the request doesn't include a query parameter thingy then we'll say it's invalid
app.Use(async (context, next) =>
{
    var valid = context.Request.Query["validated"] == "true";
    if (!valid)
    {
        Console.WriteLine("unauthorized request.");
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("validation required");
        return; // short circuit if invalid
    }
    await next();
});

// logging middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.Now}]: \n\tRequest Method: {context.Request.Method}" +
                                         $"\n\tRequest Path: {context.Request.Path}");
    await next();
    Console.WriteLine($"\n\tResponse Status Code: {context.Response.StatusCode}");
});

// mock user data
var users = User.SampleUsers;

app.MapGet("/", () => "root");

// retrieve all users
app.MapGet("/users", () => users);

// retrieve user by id
// how to use typed results??
app.MapGet("/users/{id:int?}", (int id = 1) =>
{
    var temp = users.FirstOrDefault(u => u.ID == id, null);
    if (temp is null) return Results.NotFound();
    else return Results.Ok(temp);
});

// add new user
app.MapPost("/users", (User user) =>
{
    users.Add(user);
    return TypedResults.Created($"/users/{users.Count-1}, user");
});

// update existing user
app.MapPut("/users/{id:int?}", (User user, int id = 1) =>
{
    var temp = users.FirstOrDefault(u => u.ID == id, null);
    if (temp is null) return Results.NotFound();
    else 
    {
        var replacedUserPosition = users.FindIndex(u => u.ID == id);
        users[replacedUserPosition] = user;
        return Results.Ok(users[replacedUserPosition]);
    }
});

// remove user by id
// update existing user
app.MapDelete("/users/{id:int}", (int id) =>
{
    var temp = users.FirstOrDefault(u => u.ID == id, null);
    if (temp is null) return Results.NotFound();
    else 
    {
        users.Remove(temp);
        return Results.NoContent();
    }
});

app.Run();
