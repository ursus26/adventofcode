List<string> ReadLines(string path)
{
    return File.ReadAllLines(path).ToList();
}

bool TestSingleReadableChar(string barcode)
{
    return barcode.Where(c => c != '?').Distinct().Count() <= 1;
}

List<string> SplitIntoGroups(string input, int n)
{
    if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be a positive integer");

    var builders = new System.Text.StringBuilder[n];
    for (int i = 0; i < n; i++)
        builders[i] = new System.Text.StringBuilder();

    for (int i = 0; i < input.Length; i++)
        builders[i % n].Append(input[i]);

    return builders.Select(b => b.ToString()).ToList();
}

int FindCost(string barcode)
{
    for(int n = 1; n <= barcode.Length; n++)
    {
        List<string> groups = SplitIntoGroups(barcode, n);
        bool valid = groups.All(g => TestSingleReadableChar(g));
        if(valid)
            return n;
    }
    return int.MaxValue;
}

List<string> lines = ReadLines("input.txt");
string allLines = string.Concat(lines);

int part1 = 0;
foreach(string barcode in lines)
{
    int result = FindCost(barcode);
    part1 += result;
}
Console.WriteLine($"Day 04 part 1, result: {part1}");

int part2 = FindCost(allLines);
Console.WriteLine($"Day 04 part 2, result: {part2}");