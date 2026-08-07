var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


// 
app.MapGet("/", () => "Hello World!");

// add new user
app.MapPost("/", () => "Hello World!");

// update existing user
app.MapPut("/", () => "Hello World!");

// remove user by id
app.MapDelete("/", () => "Hello World!");

app.Run();
