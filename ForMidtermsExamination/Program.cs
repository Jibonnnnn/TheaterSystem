using ForMidtermsExamination.Entities;
using ForMidtermsExamination.Interfaces;
using ForMidtermsExamination.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//For Output Caching
builder.Services.AddOutputCache
    (
        options =>
        {
            options.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(30);
        }
    );

//For CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500").AllowAnyMethod().AllowAnyHeader();
    });
});

//Implementing the repos in our contaner
builder.Services.AddSingleton<IGenresRepository, InMemoryRepository>();

//For LifeCycleServices
builder.Services.AddTransient<TransientService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddSingleton<SingletonService>();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseOutputCache();
app.UseHttpsRedirection();

app.UseCors();


app.MapControllers();


app.Run();
