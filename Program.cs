using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ADD DB CONTEXT
builder.Services.AddDbContext<DataContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


// DEPENDENCY INYECTION
builder.Services.AddScoped<NoteService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// GET NOTES
app.MapGet("/api/notes", (NoteService service) =>
{
    var all = service.GetNotes();

    if (all == null)
    {
        return Results.NotFound();        
    }

    return Results.Ok(all);
    
});

// CREATE NEW NOTE
app.MapPost("/api/notes", (NoteService service, Note note) =>
{
    service.CreateNote(note);

    return Results.Ok(note);
});

// UPDATE EXISTING NOTE
app.MapPut("api/notes/{id}", (NoteService service, int id, Note updatedNote) =>
{
    var updated = service.UpdateNote(id, updatedNote);

    if (updated == null)
    {
        return Results.NotFound();
    }

    return Results.Ok();
});

// DELETE NOTE
app.MapDelete("/api/notes/{id}", (NoteService service, int id) =>
{
    var deleted = service.DeleteNote(id);

    if (deleted == null)
    {
        Results.NotFound();        
    }

    return Results.Ok();
});

app.UseHttpsRedirection();

app.Run();
