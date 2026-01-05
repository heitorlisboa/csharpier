using AwesomeAssertions;
using CSharpier.Cli.Options;
using CSharpier.Core;

namespace CSharpier.Tests.Cli.Options;

public class CSharpierConfigParserTests
{
    [Test]
    public void Should_Parse_Yaml_With_Overrides()
    {
        var options = CSharpierConfigParser.CreateFromContent(
            """
            overrides:
                - files: "*.cst"
                  formatter: "csharp"
                  indentSize: 2
                  useTabs: true
                  printWidth: 10
                  endOfLine: "LF"
            """
        );

        options.Overrides.Should().HaveCount(1);
        options.Overrides.First().Files.Should().Be("*.cst");
        options.Overrides.First().Formatter.Should().Be("csharp");
        options.Overrides.First().IndentSize.Should().Be(2);
        options.Overrides.First().UseTabs.Should().Be(true);
        options.Overrides.First().PrintWidth.Should().Be(10);
        options.Overrides.First().EndOfLine.Should().Be(EndOfLine.LF);
    }

    [Test]
    public void Should_Parse_Json_With_Overrides()
    {
        var options = CSharpierConfigParser.CreateFromContent(
            """
            {
                "overrides": [
                    {
                       "files": "*.cst",
                       "formatter": "csharp",
                       "indentSize": 2,
                       "useTabs": true,
                       "printWidth": 10,
                       "endOfLine": "LF"
                    }
                ]
            }
            """
        );

        options.Overrides.Should().HaveCount(1);
        options.Overrides.First().Files.Should().Be("*.cst");
        options.Overrides.First().Formatter.Should().Be("csharp");
        options.Overrides.First().IndentSize.Should().Be(2);
        options.Overrides.First().UseTabs.Should().Be(true);
        options.Overrides.First().PrintWidth.Should().Be(10);
        options.Overrides.First().EndOfLine.Should().Be(EndOfLine.LF);
    }

    [Test]
    public void Should_Parse_FieldAttributePlacement_With_Yaml()
    {
        var options = CSharpierConfigParser.CreateFromContent(
            """
            fieldAttributePlacement: allow-inline
            """
        );

        options.FieldAttributePlacement.Should().Be(FieldAttributePlacement.AllowInline);
    }

    [Test]
    public void Should_Parse_FieldAttributePlacement_With_Json()
    {
        var options = CSharpierConfigParser.CreateFromContent(
            """
            {
                "fieldAttributePlacement": "allow-inline"
            }
            """
        );

        options.FieldAttributePlacement.Should().Be(FieldAttributePlacement.AllowInline);
    }

    [Test]
    public void Should_Parse_FieldAttributePlacement_In_Override_With_Yaml()
    {
        var options = CSharpierConfigParser.CreateFromContent(
            """
            overrides:
                - files: "*.cs"
                  formatter: "csharp"
                  fieldAttributePlacement: allow-inline
            """
        );

        options.Overrides.Should().HaveCount(1);
        options
            .Overrides.First()
            .FieldAttributePlacement.Should()
            .Be(FieldAttributePlacement.AllowInline);
    }
}
