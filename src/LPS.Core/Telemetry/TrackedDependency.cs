namespace LPS.Core.Telemetry
{
    public class TrackedDependency
    {
        public string Name { get; set; }
        public string Target { get; set; }
        public string Data { get; set; }
        public string Type { get; set; }
        public string Result { get; set; }
        public bool Success { get; set; }
    }
}
