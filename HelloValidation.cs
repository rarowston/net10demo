#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.AspNetCore.OpenApi@10.0.2
#:package Scalar.AspNetCore@2.12.32
#:property TargetFramework=net10.0
#:property PublishAot=false
#:property EmitCompilerGeneratedFiles=true
#:property CompilerGeneratedFilesOutputPath=$(BaseIntermediateOutputPath)\Generated
#:project ./classes/classes.csproj

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using Demo.Classes;
using Microsoft.Extensions.Validation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("api");
}

app.UseHttpsRedirection();

// Set up our Endpoints
app.MapGet("/hello", ([FromQuery] string? name) =>
{
    return $"Hello {name ?? "ADNUG"}";
})
.WithName("GetHello");



app.MapPost("/validate", ([FromBody][Required] Data data) =>
{
    return Results.Accepted();
})
.WithName("AttemptValidate");


app.MapPost("/validate/{withPath}", ([FromRoute][StringLength(10, MinimumLength = 2)] string withPath, [FromQuery] [Range(2,20)] int queryNumber, [FromBody] Data data) =>
{
    return Results.Ok("All validated");
})
.WithName("AttemptValidatePath");

app.Run();

#pragma warning disable ASP0029 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
[ValidatableType]
#pragma warning restore ASP0029 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
public class Data
{
    [Required]
    [StringLength(50, MinimumLength = 5)]
    public required string Text { get; set; }

    [RegularExpression("beep|boop|blip|bleep", ErrorMessage = "Must be a computer sound")]
    public string? ComputerSound { get; set; }
    
    [MaxLength(25)]
    [MinLength(2, ErrorMessage ="Must use at least 2 characters, or leave null")]
    public string? OptionalContent { get; set; }

    [Range(10, 99)]
    public int Number { get; set; }

    public required SubData AdditionalData { get; set; }

}

public class SubData
{
    [Range(100, 999, ErrorMessage = "NestedNumber must be 3 digits (Base 10)")]
    public int NestedNumber { get; set; }

    public required DemoClass level3Nesting { get; set; }
}
