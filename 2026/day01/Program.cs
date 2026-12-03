List<int> ReadNumbers(string path)
{
    return File.ReadAllLines(path)
        .Select(line => int.Parse(line.Trim()))
        .ToList();
}

Dictionary<int, int> CountOccurrences(List<int> numbers)
{
    var counts = new Dictionary<int, int>();
    foreach (var n in numbers)
    {
        counts[n] = counts.TryGetValue(n, out var c) ? c + 1 : 1;
    }
    return counts;
}

var numbers = ReadNumbers("input.txt");

var counts = CountOccurrences(numbers);

var top3 = counts
    .OrderByDescending(x => x.Value)
    .Take(3)
    .ToList();

var product = top3.Select(x => x.Key).Aggregate(1, (acc, n) => acc * n);
Console.WriteLine($"Day 01 part 1, result: {product}");

var bottom3 = counts
    .OrderBy(x => x.Value)
    .Take(3)
    .ToList();

var product2 = bottom3.Select(x => x.Key).Aggregate(1, (acc, n) => acc * n);
Console.WriteLine($"Day 01 part 2, result: {product2}");
