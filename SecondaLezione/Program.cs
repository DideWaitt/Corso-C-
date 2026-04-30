var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string sAmbiente = "";
string dbConne = "";
sAmbiente = builder.Configuration.GetSection("Parametri").GetSection("Ambiente").Value.ToString();

if (sAmbiente == "0") { 
    dbConne = builder.Configuration.GetSection("Parametri").GetSection("Connectionstring_svil").Value.ToString();
}
else
{
    dbConne = builder.Configuration.GetSection("Parametri").GetSection("Connectionstring_prod").Value.ToString();
}

// Creo la cartella dei Documenti
/*
string sCartella = builder.Configuration.GetSection("Parametri").GetSection("CartellaDocumenti").Value.ToString();
if (!Directory.Exists(sCartella))
{
    Directory.CreateDirectory(sCartella);
}
*/
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
