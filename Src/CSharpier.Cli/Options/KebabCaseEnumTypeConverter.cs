using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace CSharpier.Cli.Options;

internal class KebabCaseEnumTypeConverter : IYamlTypeConverter
{
    public bool Accepts(Type type)
    {
        return type.IsEnum;
    }

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
    {
        var scalar = parser.Consume<Scalar>();
        var value = scalar.Value;

        // Normalize kebab-case to match enum values (e.g., "allow-inline" -> "allowinline")
        var normalizedValue = value.Replace("-", "");

        if (Enum.TryParse(type, normalizedValue, ignoreCase: true, out var result))
        {
            return result;
        }

        throw new YamlException(
            scalar.Start,
            scalar.End,
            $"Unable to parse '{value}' to enum of type {type}."
        );
    }

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
    {
        var enumValue = value?.ToString() ?? string.Empty;
        emitter.Emit(new Scalar(enumValue));
    }
}
