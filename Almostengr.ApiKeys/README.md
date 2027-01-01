# Almostengr API Keys

Class library for implementing API functionality within C# MVC web applications.

## Program.cs Updates

Below is the code that you will need to add to your Program.cs file. Ideally add it after any database configuration, 
but before any dependent services, such as controllers.

```cs
builder.Services.AddApiKeyServices();
```

## Database Updates

In your ```DbContext``` (usually named ```ApplicationDbContext```), you will need to add the 
below to the class

```csharp
public required Dbset<ApiKey> ApiKeys {get; set;}
```

## Issues and Feature Requests

Any issues, bugs, or feature requests for this library, should be submitted to its Github repository.
When submitting the request, be sure to use the appropriate template. Requests that are not submitted 
using the appropriate template, may be ignored or rejected.
