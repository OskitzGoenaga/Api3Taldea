using Api3Taldea;
using Api3Taldea.Responses;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

NHibernateHelper.KonexioKatea = builder.Configuration.GetConnectionString("Konexioa")
    ?? throw new InvalidOperationException("Konexioa ez da aurkitu appsettings.json-en.");

// Abiaraztean SessionFactory sortu: SchemaUpdate-k falta diren taulak sortzen ditu
_ = NHibernateHelper.SessionFactory;

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var erroreak = context.ModelState
                .Where(e => e.Value!.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(x => $"{e.Key}: {x.ErrorMessage}"));

            return new BadRequestObjectResult(ApiError.Create(
                400, "VALIDATION_ERROR", "Datuak ez dira egokiak", string.Join(" | ", erroreak)));
        };
    });

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var salbuespena = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (salbuespena != null)
            Console.WriteLine(salbuespena);

        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ApiError.Create(
            500, "SERVER_ERROR", "Espero ez zen akats bat gertatu da zerbitzarian"));
    });
});

app.UseStatusCodePages(async ctx =>
{
    var res = ctx.HttpContext.Response;
    res.ContentType = "application/json";
    var (type, message) = res.StatusCode switch
    {
        401 => ("UNAUTHORIZED", "Ez da autentikatu"),
        403 => ("FORBIDDEN", "Baimenik gabe"),
        404 => ("NOT_FOUND", "Ruta ez da aurkitu"),
        405 => ("METHOD_NOT_ALLOWED", "Metodoa ez da onartzen"),
        _ => ("ERROR", "Errorea")
    };
    await res.WriteAsJsonAsync(ApiError.Create(res.StatusCode, type, message));
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
