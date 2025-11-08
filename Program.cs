using Microsoft.AspNetCore.Http;
using UserManagementAPI;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// user details
var users = new List<User>
{
    new User { Id = 1, Name = "Alice" },
    new User { Id = 2, Name = "Bob" },
    new User { Id = 3, Name = "Charlie" }
};

// retrieve all users endpint 
app.MapGet("/", () =>
{
    try
    {
        return Results.Ok(users);
    }
    catch (Exception)
    {
        return Results.Problem("An error occurred while retrieving users.");
    }
});

// retreive user by id endpoint 
app.MapGet("/{id}", (int id) =>
{
    try{
        var user = users.FirstOrDefault(u => u.Id == id);
        return user is not null ? Results.Ok(user) : Results.NotFound();    
    }
    catch(Exception)
    {
        return Results.Problem("An error occurred while retrieving the user.");
    }
});

// create usr endpoint
app.MapPost("/", (User user) =>
{
    try
    {
        // validation: check if name is provided
        if (string.IsNullOrWhiteSpace(user.Name))
        {
            return Results.BadRequest("User name is required.");
        }

        // retrive the max id and increment by 1
        int maxId = users.Max(u => u.Id);
        user.Id = maxId + 1;

        // add user to the list
        users.Add(user);

        // return created response
        return Results.Created($"/{user.Id}", user);
    }
    catch (Exception)
    {
        return Results.Problem("An error occurred while creating the user.");
    }
});

// update user endpoint
app.MapPut("/{id}", (int id, User updateUser) =>
{
    try
    {
        // validation: check if name is provided
        if (string.IsNullOrWhiteSpace(updateUser.Name))
        {
            return Results.BadRequest("User name is required.");
        }

        // find user by id
        var user = users.FirstOrDefault(u => u.Id == id);

        // if user not found return not found response
        if (user is null)
        {
            return Results.NotFound();
        }

        // update user details
        user.Name = updateUser.Name;

        // return ok response with updated user
        return Results.Ok(user);
    }
    catch (Exception)
    {
        return Results.Problem("An error occurred while updating the user.");
}
});

// delete user endpoint
app.MapDelete("/{id}", (int id) =>
{
    try
    {
        // find user by id
        var user = users.FirstOrDefault(u => u.Id == id);

        // if user not found return not found response
        if (user is null)
        {
            return Results.NotFound();
        }

        // remove user from the list
        users.Remove(user);

        // return no content response
        return Results.NoContent();
    }
    catch (Exception)
    {
        return Results.Problem("An error occurred while deleting the user.");
    }
});

// middlewar
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.Run();

// user Calass
public class User
{
    public int Id { get; set; }
    required public string Name { get; set; }
}

