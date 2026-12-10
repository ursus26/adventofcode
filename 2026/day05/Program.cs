int bksp(int n) => n < 10 ? 0 : n / 10;
int oct(int n) => int.Parse(Convert.ToString(n, 8));
int repl(int n, int from, int to) => int.Parse(n.ToString().Replace(from.ToString(), to.ToString()));
int div(int n, int a) => n / a;
int mul(int n, int a) => n * a;
int app(int n, int d) => n * 10 + d;

List<string> parse(string path) =>
    File.ReadAllText(path)
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(t => t.Trim('[', ']'))
        .ToList();

int execute(int n, string ins) => ins switch
{
    "bksp" => bksp(n),
    "oct" => oct(n),
    _ when ins.Contains("->") => repl(n, ins[0] - '0', ins[3] - '0'),
    _ when ins.StartsWith('/') => div(n, int.Parse(ins[1..])),
    _ when ins.StartsWith('*') => mul(n, int.Parse(ins[1..])),
    _ => app(n, int.Parse(ins)),
};

List<int> solveAll(string path)
{
    var instructions = parse(path);
    var results = new HashSet<int> { 0 };
    var frontier = new List<int> { 0 };
    for (var depth = 1; depth <= 3; depth++)
    {
        var next = new List<int>();
        foreach (var n in frontier)
            foreach (var ins in instructions)
            {
                var m = execute(n, ins);
                if (results.Add(m))
                    next.Add(m);
            }
        frontier = next;
    }
    return results.OrderBy(x => x).ToList();
}

int guard(int input, int output) => output > 9999 ? input : output;
int bksp2(int n) => guard(n, bksp(n));
int oct2(int n) => guard(n, oct(n));
int repl2(int n, int from, int to) => guard(n, repl(n, from, to));
int div2(int n, int a) => guard(n, div(n, a));
int mul2(int n, int a) => guard(n, mul(n, a));
int app2(int n, int d) => guard(n, app(n, d));

int execute2(int n, string ins) => ins switch
{
    "bksp" => bksp2(n),
    "oct" => oct2(n),
    _ when ins.Contains("->") => repl2(n, ins[0] - '0', ins[3] - '0'),
    _ when ins.StartsWith('/') => div2(n, int.Parse(ins[1..])),
    _ when ins.StartsWith('*') => mul2(n, int.Parse(ins[1..])),
    _ => app2(n, int.Parse(ins)),
};

List<int> solveAll2(string path)
{
    var instructions = parse(path);
    var results = new HashSet<int> { 0 };
    var frontier = new List<int> { 0 };
    while (frontier.Count > 0)
    {
        var next = new List<int>();
        foreach (var n in frontier)
            foreach (var ins in instructions)
            {
                var m = execute2(n, ins);
                if (results.Add(m))
                    next.Add(m);
            }
        frontier = next;
    }
    return results.OrderBy(x => x).ToList();
}

var result = solveAll("input.txt");
Console.WriteLine($"Day 05 part 1, result: {result.Sum()}");

var result2 = solveAll2("input.txt");
Console.WriteLine($"Day 05 part 2, result: {result2.Sum()}");