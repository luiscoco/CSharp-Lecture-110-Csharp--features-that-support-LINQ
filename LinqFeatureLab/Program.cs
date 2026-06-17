using LinqFeatureLab.Demos;

var demos = new Dictionary<string, (string Title, Action Run)>
{
    ["1"] = ("Query Expression Demo", QueryExpressionDemo.Run),
    ["2"] = ("Implicit Typing Demo", ImplicitTypingDemo.Run),
    ["3"] = ("Initializer Demo", InitializerDemo.Run),
    ["4"] = ("Anonymous Types Demo", AnonymousTypesDemo.Run),
    ["5"] = ("Lambda Expression Demo", LambdaExpressionDemo.Run),
    ["6"] = ("Extension Methods Demo", ExtensionMethodsDemo.Run),
    ["7"] = ("Deferred Execution Demo", DeferredExecutionDemo.Run),
    ["8"] = ("Query Composability Demo", QueryComposabilityDemo.Run),
    ["9"] = ("Expressions as Data Demo", ExpressionsAsDataDemo.Run),
    ["10"] = ("LINQ Report Demo", LinqReportDemo.Run),
    ["11"] = ("Imperative to LINQ Refactoring Demo", ImperativeToLinqRefactoringDemo.Run),
    ["12"] = ("Student Challenge Solutions", LinqStudentChallenge.ShowSolutions)
};

while (true)
{
    Console.WriteLine();
    Console.WriteLine("LINQ Feature Lab");
    Console.WriteLine("----------------");
    foreach (var demo in demos)
    {
        Console.WriteLine($"{demo.Key}. {demo.Value.Title}");
    }
    Console.WriteLine("0. Exit");
    Console.Write("Choose a demo: ");

    var choice = Console.ReadLine();
    if (choice == "0") break;

    if (choice is not null && demos.TryGetValue(choice, out var selectedDemo))
    {
        selectedDemo.Run();
    }
    else
    {
        Console.WriteLine("Please choose a valid menu option.");
    }
}
