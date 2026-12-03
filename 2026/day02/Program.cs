List<char> ReadInput(string path)
{
    string content = File.ReadAllText(path);
    string stripped = content.Replace("\r", "").Replace("\n", "").TrimEnd();
    return stripped.ToList();
}

var instructions = ReadInput("input.txt");
var distances = new Dictionary<char, Dictionary<char, int>>
{
    ['r'] = new()
    {
        ['o'] = 1,
        ['y'] = 2,
        ['g'] = 3,
        ['b'] = 4,
        ['v'] = 5,
        ['r'] = 6,
    },
    ['o'] = new()
    {
        ['y'] = 1,
        ['g'] = 2,
        ['b'] = 3,
        ['v'] = 4,
        ['r'] = 5,
        ['o'] = 6,
    },
    ['y'] = new()
    {
        ['g'] = 1,
        ['b'] = 2,
        ['v'] = 3,
        ['r'] = 4,
        ['o'] = 5,
        ['y'] = 6,
    },
    ['g'] = new()
    {
        ['b'] = 1,
        ['v'] = 2,
        ['r'] = 3,
        ['o'] = 4,
        ['y'] = 5,
        ['g'] = 6,
    },
    ['b'] = new()
    {
        ['v'] = 1,
        ['r'] = 2,
        ['o'] = 3,
        ['y'] = 4,
        ['g'] = 5,
        ['b'] = 6,
    },
    ['v'] = new()
    {
        ['r'] = 1,
        ['o'] = 2,
        ['y'] = 3,
        ['g'] = 4,
        ['b'] = 5,
        ['v'] = 6,
    },
};

char position = 'r';
int counter = 0;
foreach (char instruction in instructions)
{
    counter += distances[position][instruction];
    position = instruction;
}
Console.WriteLine($"Day 02 part 1, result: {counter}");

int MaxDistance(List<char> chars)
{
    int WheelIdx(char c) => "oygbvr".IndexOf(c);
    var sorted = chars.OrderByDescending(WheelIdx).ToList();

    char position = 'r';
    int total = 0;
    foreach (char instruction in sorted)
    {
        total += distances[position][instruction];
        position = instruction;
    }
    return total;
}

Console.WriteLine($"Day 02 part 2, result: {MaxDistance(instructions)}");