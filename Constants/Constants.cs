namespace MongoConsumer.Constants;

public static class Constants
{
    public static class ExitCodes
    {
        public const int Success = 0;
        public const int StartupFailed = 1;
    }

    public static class ConnectionCheckConfig
    {
        public const int TimeoutSeconds = 5;
    }

    public static class Collections
    {
        public const string TelemetryPackets = "telemetry_packets";
        public const string RejectedPackets = "rejected_packets";
    }

    public static class SettingsMessages
    {
        public const string KafkaSettingsMissing = "Kafka settings are missing: BootstrapServers, Topic and GroupId are required.";
        public const string MongoSettingsMissing = "Mongo settings are missing: ConnectionString and Database are required.";
        public const string InvalidSettings = "Service stopped, invalid settings: {Reason}";
    }

    public static class ConnectionMessages
    {
        public const string KafkaConnected = "Kafka connected: {Servers}, {Count} broker(s).";
        public const string KafkaFailed = "Kafka connection to {Servers} failed: {Reason}";
        public const string KafkaClientLog = "Kafka client: {Message}";
        public const string MongoConnected = "MongoDB connected: database {Database}.";
        public const string MongoFailed = "MongoDB connection failed, database {Database}: {Error}";
        public const string MongoCollectionMissing = "MongoDB database {Database} has no {Collection} collection. Check the name, or run create-indexes.js.";
    }

    public static class PacketFields
    {
        public const string DroneId = "DroneId";
        public const string KlvTime = "PrecisionTimeStamp";
    }

    public static class TelemetryFields
    {
        // name in Kafka -> name in the archive (the names the engine uses)
        public static readonly Dictionary<string, string> Names = new()
        {
            ["SensorLatitude"] = "SensorLatitude",
            ["SensorLongitude"] = "SensorLongitude",
            ["SensorTrueAltitude"] = "SensorAltitudeMeters",
            ["PlatformHeadingAngle"] = "PlatformHeadingDeg",
            ["PlatformPitchAngle"] = "PlatformPitchDeg",
            ["PlatformRollAngle"] = "PlatformRollDeg",
            ["SensorRelativeAzimuthAngle"] = "GimbalAzimuthDeg",
            ["SensorRelativeElevationAngle"] = "GimbalElevationDeg",
            ["FrameCenterLatitude"] = "FrameCenterLatitude",
            ["FrameCenterLongitude"] = "FrameCenterLongitude",
            ["FrameCenterElevation"] = "FrameCenterElevation",
            ["SensorHorizontalFieldOfView"] = "HorizontalFovDeg",
            ["SensorVerticalFieldOfView"] = "VerticalFovDeg"
        };
    }
}
