namespace LPS.Core.Configuration
{
    public class ConfigProperty<T>
    {
        public string Key { get; private set; }
        public T DefaultValue { get; private set; }

        public ConfigProperty(string key, T defaultValue)
        {
            Key = key;
            DefaultValue = defaultValue;
        }
    }
}
