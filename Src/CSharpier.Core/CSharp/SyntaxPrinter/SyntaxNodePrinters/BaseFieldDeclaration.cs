using CSharpier.Core.DocTypes;
using CSharpier.Core.Utilities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CSharpier.Core.CSharp.SyntaxPrinter.SyntaxNodePrinters;

internal static class BaseFieldDeclaration
{
    public static Doc Print(BaseFieldDeclarationSyntax node, PrintingContext context)
    {
        // Build the declaration part without attributes
        var declarationDocs = new DocListBuilder(4);
        declarationDocs.Add(Modifiers.PrintSorted(node.Modifiers, context));
        if (node is EventFieldDeclarationSyntax eventFieldDeclarationSyntax)
        {
            declarationDocs.Add(
                Token.PrintWithSuffix(eventFieldDeclarationSyntax.EventKeyword, " ", context)
            );
        }

        declarationDocs.Add(
            VariableDeclaration.Print(node.Declaration, context),
            Token.Print(node.SemicolonToken, context)
        );

        var declarationDoc = Doc.Concat(ref declarationDocs);

        // Use PrintForFieldOrProperty to handle attribute placement
        return AttributeLists.PrintForFieldOrProperty(node.AttributeLists, declarationDoc, context);
    }
}
