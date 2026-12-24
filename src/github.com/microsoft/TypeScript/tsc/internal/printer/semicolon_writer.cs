namespace go.github.com.microsoft.TypeScript.tsc.@internal;

using ast = go.github.com.microsoft.TypeScript.tsc.@internal.ast_package;
using core = go.github.com.microsoft.TypeScript.tsc.@internal.core_package;
using go.github.com.microsoft.TypeScript.tsc.@internal;

partial class printer_package {

partial struct trailingSemicolonDeferringWriter {
    internal EmitTextWriter inner;
    internal bool hasPendingSemicolon;
}

internal static EmitTextWriter getTrailingSemicolonDeferringWriter(EmitTextWriter writer) {
    return new trailingSemicolonDeferringWriterжEmitTextWriter(Ꮡ(new trailingSemicolonDeferringWriter(inner: writer)));
}

internal static partial void commitSemicolon⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    if (w.hasPendingSemicolon) {
        w.inner.WriteTrailingSemicolon(";");
        w.hasPendingSemicolon = false;
    }
}

internal static partial void Write⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string s) {
    w.commitSemicolon();
    w.inner.Write(s);
}

internal static void WriteTrailingSemicolon⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string _) {
    w.hasPendingSemicolon = true;
}

internal static partial void WriteComment⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteComment(text);
}

internal static partial void WriteKeyword⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteKeyword(text);
}

internal static partial void WriteOperator⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteOperator(text);
}

internal static partial void WritePunctuation⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WritePunctuation(text);
}

internal static partial void WriteSpace⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteSpace(text);
}

internal static partial void WriteStringLiteral⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteStringLiteral(text);
}

internal static partial void WriteParameter⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteParameter(text);
}

internal static partial void WriteProperty⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text) {
    w.commitSemicolon();
    w.inner.WriteProperty(text);
}

internal static partial void WriteSymbol⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string text, ж<ast.Symbol> symbol) {
    w.commitSemicolon();
    w.inner.WriteSymbol(text, symbol);
}

internal static partial void WriteLine⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    w.commitSemicolon();
    w.inner.WriteLine();
}

internal static partial void WriteLineForce⁔(/*this*/ ref trailingSemicolonDeferringWriter w, bool force) {
    w.commitSemicolon();
    w.inner.WriteLineForce(force);
}

internal static partial void IncreaseIndent⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    w.commitSemicolon();
    w.inner.IncreaseIndent();
}

internal static partial void DecreaseIndent⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    w.commitSemicolon();
    w.inner.DecreaseIndent();
}

internal static partial void Clear⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    w.hasPendingSemicolon = false;
    w.inner.Clear();
}

internal static partial @string String⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.String();
}

internal static partial void RawWrite⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string s) {
    w.commitSemicolon();
    w.inner.RawWrite(s);
}

internal static partial void WriteLiteral⁔(/*this*/ ref trailingSemicolonDeferringWriter w, @string s) {
    w.commitSemicolon();
    w.inner.WriteLiteral(s);
}

internal static partial nint GetTextPos⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.GetTextPos();
}

internal static partial nint GetLine⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.GetLine();
}

internal static partial core.UTF16Offset GetColumn⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.GetColumn();
}

internal static partial nint GetIndent⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.GetIndent();
}

internal static partial bool IsAtStartOfLine⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.IsAtStartOfLine();
}

internal static partial bool HasTrailingComment⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.HasTrailingComment();
}

internal static partial bool HasTrailingWhitespace⁔(/*this*/ ref trailingSemicolonDeferringWriter w) {
    return w.inner.HasTrailingWhitespace();
}

} // end printer_package
