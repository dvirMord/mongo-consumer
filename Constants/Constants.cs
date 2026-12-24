namespace MongoConsumer.Constants;

public static class Constants
{
    public static class SettingsMessages
    {
        public const string KafkaSettingsMissing = "Kafka settings are missing: BootstrapServers, Topic and GroupId are required.";
        public const string MongoSettingsMissing = "Mongo settings are missing: ConnectionString and Database are required.";
    }
}
