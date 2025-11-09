var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// ✅ Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy.WithOrigins("http://localhost:4200") // Angular dev server
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();      

// ✅ Use CORS
app.UseCors("AllowAngular");                                

// Ser                                                                         
app.UseStaticFiles();

// OPTIONAL: disable HTTPS redirect for easy local testing                                                            
// app.UseHttpsRedirection();

app.MapControllers();

app.Run();
   