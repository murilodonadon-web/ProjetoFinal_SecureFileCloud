using System.Diagnostics;
using Microsoft.OpenApi.Models;
using Serilog;

namespace ProjetoFinal_SecureFileCloud;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton<ArquivoService>(); 
        builder.Logging.AddConsole();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("ProjetoFinalCORS", policy =>
            {
                policy.WithOrigins("https://google.com.br")
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Projeto Final", Version = "v1" });

            c.AddSecurityDefinition("ApiKeyAuth", new OpenApiSecurityScheme
            {
                Name = "Token-Acesso",
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Description = "Insira apenas o seu token de acesso."
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference 
                        { 
                            Type = ReferenceType.SecurityScheme, 
                            Id = "ApiKeyAuth"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        Log.Logger = new LoggerConfiguration()
        .WriteTo.Console()
        .WriteTo.File("Logs/log_api-.txt", rollingInterval: RollingInterval.Day) 
        .CreateLogger();

        builder.Host.UseSerilog(); 

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors("ProjetoFinalCORS");

        app.UseHttpsRedirection();

        app.UseAuthorization();
        app.UseSerilogRequestLogging();

        // Radar de Tráfego
        app.Use(async (context, next) =>
        {
            // tamanho da requisição que entra
            long? tamanhoDaRequisicao = context.Request.ContentLength;
            long limiteRequisicao = 5 * 1024 * 1024;

            // se for maior que 5MB, parar a execução
            if (tamanhoDaRequisicao > limiteRequisicao)
            {
                context.Response.StatusCode = 413; // erro "muito grande"
                await context.Response.WriteAsync("Arquivo muito grande, limite de 5MB.");
                return; // Curto-Circuito - corta a execução
            }

            // contagem do tempo
            var relogio = Stopwatch.StartNew();
            await next(context);
            relogio.Stop();

            string metodo = context.Request.Method; // captura o método da requisição
            long tempoGasto = relogio.ElapsedMilliseconds;

            // Registro no console
            Console.WriteLine($"[RadarDeTrafego] Metodo HTTP: {metodo} | Tempo: {tempoGasto}ms");
        });

        app.MapControllers();

        app.Run();
    }
}

