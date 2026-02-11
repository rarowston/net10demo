# Things to demo

## File Based apps

### Running an app directly from a file

Can just run an arbitrary C# File using SDK (see [docs](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps))

``` powershell
dotnet run --file .\HelloWorld.cs
```

Or can just use the shorthand

``` powershell
dotnet .\HelloWorld.cs
```

### Building file-based apps

Can build and publish file based apps similar to regular projects

``` powershell
dotnet build .\HelloWorld.cs
```

by default these wil output to temp directory, can specify output flag.

``` powershell
dotnet build .\HelloWorld.cs -o out
```

``` powershell
.\out\HelloWorld.exe
```

### Project directives

There are currently 4 types of supported directives

- #:sdk
- #:package
- #:property
- #:project

These map to their equivalents in a csproj file.

Coming Soon - #:include reference to allow for you to add other files. [github link](https://github.com/dotnet/sdk/pull/52347).

See HelloAPI for examples. [API Reference](https://localhost:7196/api) (once running)

``` powershell
dotnet .\HelloAPI.cs
```

### Converting to project file

``` powershell
dotnet project convert ./HelloWorld.cs
```

``` powershell
dotnet project convert ./HelloAPI.cs -o HelloAPI
```

## Validation

Can add ValidationAttributes to classes to apply validation rules.

Key line is

``` csharp
builder.Services.AddValidation();
```

The API will apply validation on models used based on the attributes attached.

This works with minimal APIs, and can also be used for Blazor form validation (though I have not tested this yet).

Example Valid Json:

``` json
{
  "text": "hi there",
  "computerSound": "boop",
  "optionalContent": "Content",
  "number": 69,
  "additionalData": {
    "nestedNumber": 666,
    "level3Nesting": {
      "classLibraryRequirement": "four"
    }
  }
}
```

### Error Types

Be mindful of different error types that can be thrown

- Normal Validation Error (data is in the correct form, but breaches a validation rule)
- BadRequestException (data that fails a validation attribute in teh controller interface)
- Json Serialisation error (Invalid or unexpected JSON)

These do work with .NET 8's AddProblemDetails support which forces a consistent format (Problem Details Format - see [RFC](https://www.rfc-editor.org/rfc/rfc9457))

``` csharp
builder.Services.AddProblemDetails();
```

### Follow-on notes 

Can also work with Source generator based validation, but support is still **experimental**. Can use the ValidatableTypeAttribute to allow the source generator validator.

``` csharp
[ValidatableType]
public class Data
{
    // Content
}
```

Add Validation supports adding additional resolvers for customisation, however this is also experimental only at this stage.

``` csharp
builder.Services.AddValidation(options => 
    {
        options.Resolvers.Add(new CustomValidationResolver())
    });
```

Add Problem details supports adding additional customisation.

``` csharp
builder.Services.AddProblemDetails(options => 
    options.CustomizeProblemDetails = (context) =>
    {
        if (context.ProblemDetails is HttpValidationProblemDetails validationProblem)
        {
            // Do some specific handling
            Log.Warning(string.Join(";",validationProblem.Errors.Values));
        }
    });

```
