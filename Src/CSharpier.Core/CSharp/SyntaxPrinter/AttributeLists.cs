using CSharpier.Core.CSharp.SyntaxPrinter.SyntaxNodePrinters;
using CSharpier.Core.DocTypes;
using CSharpier.Core.Utilities;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CSharpier.Core.CSharp.SyntaxPrinter;

internal static class AttributeLists
{
    public static Doc Print(
        SyntaxNode node,
        SyntaxList<AttributeListSyntax> attributeLists,
        PrintingContext context
    )
    {
        if (attributeLists.Count == 0)
        {
            return Doc.Null;
        }

        var docs = new DocListBuilder(2);
        Doc separator = node
            is TypeParameterSyntax
                or ParameterSyntax
                or ParenthesizedLambdaExpressionSyntax
                or AccessorDeclarationSyntax
            ? Doc.Line
            : Doc.HardLine;

        docs.Add(Doc.Join(separator, attributeLists.Select(o => AttributeList.Print(o, context))));

        if (node is not (ParameterSyntax or TypeParameterSyntax))
        {
            docs.Add(separator);
        }

        return Doc.Concat(ref docs);
    }

    /// <summary>
    /// Prints attribute lists for field declarations, respecting user intent about line breaks.
    /// If the user had attributes on the same line as the field, they will stay on the same line if they fit.
    /// If the user had attributes on separate lines, they will stay on separate lines.
    /// </summary>
    public static Doc PrintForField(
        SyntaxList<AttributeListSyntax> attributeLists,
        PrintingContext context
    )
    {
        if (attributeLists.Count == 0)
        {
            return Doc.Null;
        }

        var docs = new DocListBuilder(2);

        // Check if the user originally had the attributes on a separate line from the field
        var hasLineBreakAfterAttributes = HasLineBreakAfterLastAttribute(attributeLists);

        // Check if there are line breaks between attribute lists
        var hasLineBreakBetweenAttributes = HasLineBreakBetweenAttributes(attributeLists);

        // Separator between attribute lists:
        // - If user had attributes on same line: use Doc.Line (space if fits, break if not)
        // - If user had attributes on separate lines: use Doc.HardLine
        Doc attributeSeparator = hasLineBreakBetweenAttributes ? Doc.HardLine : Doc.Line;

        docs.Add(
            Doc.Join(
                attributeSeparator,
                attributeLists.Select(o => AttributeList.Print(o, context))
            )
        );

        // Separator between attributes and the field declaration:
        // - If user had attributes on same line: use Doc.Line (space if fits, break if not)
        // - If user had attributes on separate line: use Doc.HardLine
        Doc trailingSeparator = hasLineBreakAfterAttributes ? Doc.HardLine : Doc.Line;
        docs.Add(trailingSeparator);

        return Doc.Group(docs.ToArray());
    }

    private static bool HasLineBreakAfterLastAttribute(
        SyntaxList<AttributeListSyntax> attributeLists
    )
    {
        if (attributeLists.Count == 0)
        {
            return false;
        }

        var lastAttribute = attributeLists.Last();
        return lastAttribute.CloseBracketToken.TrailingTrivia.Any(t =>
            t.RawSyntaxKind() == SyntaxKind.EndOfLineTrivia
        );
    }

    private static bool HasLineBreakBetweenAttributes(
        SyntaxList<AttributeListSyntax> attributeLists
    )
    {
        if (attributeLists.Count <= 1)
        {
            return false;
        }

        // Check all but the last attribute list for line breaks in their trailing trivia
        for (var i = 0; i < attributeLists.Count - 1; i++)
        {
            if (
                attributeLists[i]
                    .CloseBracketToken.TrailingTrivia.Any(t =>
                        t.RawSyntaxKind() == SyntaxKind.EndOfLineTrivia
                    )
            )
            {
                return true;
            }
        }

        return false;
    }
}
