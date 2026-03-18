using System.Text.RegularExpressions;

var c = new C();
Console.WriteLine(c.A("hello"));
Console.WriteLine(c.B("world"));
Console.WriteLine(c.D("test"));
Console.WriteLine(c.E("123"));
Console.WriteLine(c.F("abc"));

partial class C
{
    public bool A(string s) => MyRegex().IsMatch(s);

    public bool B(string s) => MyRegex1().IsMatch(s);

    public string D(string s) => MyRegex2().Replace(s, "x");

    public string E(string s) => MyRegex3().Replace(s, "y");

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
}
