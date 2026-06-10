using biblioteca.EndPoint;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<biblioteca.BibliotecaContext>();
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGet("/", () => "Biblioteca API funcionando. Acesse /swagger para testar os endpoints.");

app.MapUsuarioEndpoints();
app.MapLivroEndpoints();
app.MapAutorEndpoints();
app.MapCategoriaEndpoints();
app.MapEmprestimoEndpoints();

app.Run();
