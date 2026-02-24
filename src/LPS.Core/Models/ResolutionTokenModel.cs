namespace LPS.Core.Models
{
    public class ResolutionTokenModel
    {
        public string Name { get; set; }
        public string Value { get; set; }

        public ResolutionTokenModel(string name) : this(name, null) { }

        public ResolutionTokenModel(string name, string value)
        {
            Name = name;
            Value = value;
        }
    }
}
