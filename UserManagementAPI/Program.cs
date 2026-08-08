using System.Runtime.CompilerServices;
using UserManagementAPI.Models;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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
