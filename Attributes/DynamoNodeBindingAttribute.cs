namespace Bimo.Tools.Attributes;

[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public sealed class DynamoNodeBindingAttribute(string nodeGuid) : Attribute
{
    public string NodeGuid { get; } = nodeGuid;
}
