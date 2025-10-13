# i28511.Hattrick.ApiTrick

A modern, strongly-typed C# client library for the Hattrick CHPP API.

## Status

Core infrastructure complete. File providers to be added.

## Features

- Modern .NET 8+
- Multi-version support
- Type-safe requests/responses
- Dependency Injection
- Async/Await

## Usage

```csharp
services.AddHattrickApiTrick(options =>
{
    options.ConsumerKey = "your-key";
    options.ConsumerSecret = "your-secret";
});
```

## Next Steps

Add file providers for each XML type (matchdetails, achievements, etc.)
