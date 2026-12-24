using MongoConsumer.Configuration;
using static MongoConsumer.Constants.Constants;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<KafkaOptions>()
    .BindConfiguration(KafkaOptions.SectionName)
    .Validate(options => options.IsComplete(), SettingsMessages.KafkaSettingsMissing);
builder.Services.AddOptions<MongoOptions>()
    .BindConfiguration(MongoOptions.SectionName)
    .Validate(options => options.IsComplete(), SettingsMessages.MongoSettingsMissing);

using var host = builder.Build();

await host.RunAsync();
