using GoGreen.Trees;
using GoGreen.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddUsers();
builder.Services.AddTrees();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();
app.Run();