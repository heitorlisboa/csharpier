using CSharpier.Core.CSharp.SyntaxPrinter.SyntaxNodePrinters;
using CSharpier.Core.DocTypes;
using CSharpier.Core.Utilities;
using Microsoft.CodeAnalysis;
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
    /// Prints attributes for fields and properties with support for inline placement.
    /// In AllowInline mode, tries to fit attributes on the same line as the declaration.
    /// If they don't fit, breaks each attribute to its own line.
    /// </summary>
    public static Doc PrintForFieldOrProperty(
        SyntaxList<AttributeListSyntax> attributeLists,
        Doc declarationDoc,
        PrintingContext context
    )
    {
        if (attributeLists.Count == 0)
        {
            return declarationDoc;
        }

        if (context.Options.FieldAttributePlacement == FieldAttributePlacement.SeparateLine)
        {
            // Default behavior: attributes on separate lines with hardline separator
            var docs = new DocListBuilder(3);
            docs.Add(
                Doc.Join(Doc.HardLine, attributeLists.Select(o => AttributeList.Print(o, context)))
            );
            docs.Add(Doc.HardLine);
            docs.Add(declarationDoc);
            return Doc.Concat(ref docs);
        }

        // AllowInline mode: try to fit attributes on the same line
        var printedAttributes = attributeLists.Select(o => AttributeList.Print(o, context));

        // Create a group that tries to fit everything on one line
        // If it fits: [Attr1] [Attr2] declaration
        // If it doesn't fit: [Attr1]
        //                    [Attr2]
        //                    declaration
        return Doc.Group(
            Doc.Join(Doc.Line, printedAttributes),
            Doc.Line,
            declarationDoc
        );
    }
}
