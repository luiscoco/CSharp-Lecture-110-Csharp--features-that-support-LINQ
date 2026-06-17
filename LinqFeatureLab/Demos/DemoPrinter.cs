namespace LinqFeatureLab.Demos;

internal static class DemoPrinter
{
    public static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', title.Length));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', title.Length));
    }

    public static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {title} --");
    }
}
