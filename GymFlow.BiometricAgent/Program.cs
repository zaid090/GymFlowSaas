using GymFlow.BiometricAgent;
using GymFlow.BiometricAgent.Config;
using GymFlow.BiometricAgent.Services;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
	.AddOptions<AppSettings>()
	.Bind(builder.Configuration)
	.ValidateDataAnnotations()
	.ValidateOnStart();

builder.Services.AddHttpClient("GymFlowApi", (serviceProvider, client) =>
{
	var settings = serviceProvider.GetRequiredService<IOptions<AppSettings>>().Value;
	client.BaseAddress = new Uri(settings.Api.BaseUrl);
	client.Timeout = TimeSpan.FromSeconds(settings.Api.TimeoutSeconds);
});

builder.Services.AddSingleton<DeviceService>();
builder.Services.AddSingleton<RetryQueueService>();
builder.Services.AddSingleton<SyncService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
