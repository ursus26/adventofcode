char[][] ReadGrid(string path)
{
    var lines = File.ReadAllLines(path);
    var grid = new char[lines.Length][];
    for (var row = 0; row < lines.Length; row++)
    {
        grid[row] = lines[row].ToCharArray();
    }
    return grid;
}

int CountSquares(char[][] grid)
{
    var count = 0;
    for (var y = 0; y < grid.Length; y++)
    {
        for (var x = 0; x < grid[y].Length; x++)
        {
            if (grid[y][x] != '#') continue;

            // '#' is the top left corner; scan right for the top right corner
            for (var len = 1; x + len < grid[y].Length; len++)
            {
                if (grid[y][x + len] != '#') continue;

                var bottom = y + len;
                if (bottom >= grid.Length) break;

                if (grid[bottom][x] == '#' && grid[bottom][x + len] == '#')
                {
                    count++;
                }
            }
        }
    }
    return count;
}

int CountSquares2(char[][] grid)
{
    var count = 0;
    for (var y = 0; y < grid.Length; y++)
    {
        for (var x = 0; x < grid[y].Length; x++)
        {
            if (grid[y][x] != '#') continue;

            // '#' is the top left corner; scan right and down for the top right corner
            for (var ty = y; ty < grid.Length; ty++)
            {
                for (var tx = x + 1; tx < grid[ty].Length; tx++)
                {
                    if (grid[ty][tx] != '#') continue;

                    var a = ty - y; // edge: rows down
                    var b = tx - x; // edge: cols right

                    // bottom corners via the perpendicular edge vector (b, -a)
                    var blY = y + b;
                    var blX = x - a;
                    var brY = y + a + b;
                    var brX = x + b - a;

                    if (blX < 0 || brX < 0 || brY >= grid.Length) continue;
                    if (blX >= grid[blY].Length || brX >= grid[brY].Length) continue;

                    if (grid[blY][blX] == '#' && grid[brY][brX] == '#')
                    {
                        count++;
                    }
                }
            }
        }
    }
    return count;
}

// Part 1
var grid = ReadGrid("input.txt");
var counter = CountSquares(grid);
Console.WriteLine($"Day 03 part 1, result: {counter}");

// Part 2
var counter2 = CountSquares2(grid);
Console.WriteLine($"Day 03 part 2, result: {counter2}");


