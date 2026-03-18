# `dotnet format` FixAll missing blank lines between generated members

## Repro

```
dotnet new console -f net10.0
```

Replace `Program.cs` with:

```csharp
using System.Text.RegularExpressions;

var c = new C();
Console.WriteLine(c.A("hello"));
Console.WriteLine(c.B("world"));
Console.WriteLine(c.D("test"));
Console.WriteLine(c.E("123"));
Console.WriteLine(c.F("abc"));

class C
{
    public bool A(string s) => new Regex("aaa").IsMatch(s);

    public bool B(string s) => new Regex("bbb").IsMatch(s);

    public string D(string s) => new Regex("ccc").Replace(s, "x");

    public string E(string s) => new Regex("ddd").Replace(s, "y");

    public bool F(string s) => new Regex("eee").IsMatch(s);
}
```

Add `.editorconfig`:

```ini
[*.cs]
dotnet_diagnostic.SYSLIB1045.severity = warning
```

Run:

```
dotnet format analyzers --diagnostics SYSLIB1045
```

Repeat until no more changes (took 3 iterations on .NET SDK 10.0.201).

## Expected

Generated members should be separated by blank lines, consistent with the
existing members in the class:

```csharp
    public bool F(string s) => MyRegex4().IsMatch(s);

    [GeneratedRegex("aaa")]
    private static partial Regex MyRegex();

    [GeneratedRegex("bbb")]
    private static partial Regex MyRegex1();
```

## Actual

No blank line between the last existing member and the generated block,
and no blank lines between the generated members themselves:

```csharp
    public bool F(string s) => MyRegex4().IsMatch(s);
    [GeneratedRegex("aaa")]
    private static partial Regex MyRegex();
    [GeneratedRegex("bbb")]
    private static partial Regex MyRegex1();
    [GeneratedRegex("ccc")]
    private static partial Regex MyRegex2();
    [GeneratedRegex("ddd")]
    private static partial Regex MyRegex3();
    [GeneratedRegex("eee")]
    private static partial Regex MyRegex4();
```

## Environment

- .NET SDK 10.0.201
- Windows
- Stock SDK analyzers (no custom analyzer DLLs)
