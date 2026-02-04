# Things to demo

## File Based apps

### Running an app directly from a file

Can just run an arbitrary C## File using SDK

```pwsh
dotnet run --file .\HelloWorld.cs
```

Or can just use the shorthand

```pwsh
dotnet .\HelloWorld.cs
```

### Building file-based apps

Can build and publish file based apps similar to regular projects

```pwsh
dotnet build .\HelloWorld.cs
```

by default these wil output to temp directory, can specify output flag.

```pwsh
dotnet build .\HelloWorld.cs -o out
```

```pwsh
.\out\HelloWorld.exe
```

### Converting to project file

```pwsh
dotnet project convert ./HelloWorld.cs
```

### Project directives

There are currently 4 types of supported directives

- #:sdk
- #:package
- #:property
- #:project

These map to their equivalents in a csproj file.

Coming Soon - #:include reference to allow for you to add other files. [github link](https://github.com/dotnet/sdk/pull/52347).

