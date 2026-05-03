var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// -----------------------------
// In-memory data (command sets)
// -----------------------------
var commandSets = new List<object>
{
    new
    {
        Id = 1,
        Comment = "Basic command set",
        Commands = new object[]
        {
            new { Name = "PLACE", X = 0, Y = 0, Direction = "NORTH" },
            new { Name = "MOVE" },
            new { Name = "RIGHT" },
            new { Name = "MOVE" },
            new { Name = "REPORT" }
        }
    },
    new
    {
        Id = 2,
        Comment = "Test command set",
        Commands = new object[]
        {
            new { Name = "PLACE", X = 1, Y = 1, Direction = "EAST" },
            new { Name = "MOVE" },
            new { Name = "LEFT" },
            new { Name = "REPORT" }
        }
    }
};

// -----------------------------
// GET all command sets
// -----------------------------
app.MapGet("/command-sets", () =>
{
    return Results.Ok(commandSets);
});

// -----------------------------
// GET command set by ID
// -----------------------------
app.MapGet("/command-sets/{id}", (int id) =>
{
    var result = commandSets.FirstOrDefault(x =>
        (int)x.GetType().GetProperty("Id")!.GetValue(x)! == id);

    if (result == null)
        return Results.NotFound();

    return Results.Ok(result);
});

app.Run();