using VentasETL_Worker;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IExtractor<SalesData>, CsvExtractor>();
builder.Services.AddSingleton<IExtractor<SalesData>, ApiExtractor>();
builder.Services.AddSingleton<IExtractor<SalesData>, DatabaseExtractor>(); 
builder.Services.AddHostedService<Worker>();