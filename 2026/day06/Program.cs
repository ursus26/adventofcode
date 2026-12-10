// Reads the instruction manual: each line "a-b,c,d" means light a is wired to
// lights b, c, d. Connections are undirected, so each wire is added both ways.
// Returns the adjacency map: light ID -> set of connected light IDs.
Dictionary<int, HashSet<int>> ReadConnections(string path)
{
    var adj = new Dictionary<int, HashSet<int>>();
    foreach (var line in File.ReadAllLines(path))
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            continue;
        }
        var parts = line.Split('-');
        var from = int.Parse(parts[0]);
        foreach (var to in parts[1].Split(','))
        {
            var other = int.Parse(to);
            AddEdge(adj, from, other);
            AddEdge(adj, other, from);
        }
    }
    return adj;
}

// Adds one undirected wire between lights a and b to the adjacency map.
void AddEdge(Dictionary<int, HashSet<int>> adj, int a, int b)
{
    if (!adj.TryGetValue(a, out var set))
    {
        set = new HashSet<int>();
        adj[a] = set;
    }
    set.Add(b);
}

// Number of wires a light at cell (x, y) must have in a side x side grid:
// corners have 2, edge (non-corner) lights have 3, interior lights have 4.
int ExpectedDegree(int x, int y, int side)
{
    var onX = x == 0 || x == side - 1;
    var onY = y == 0 || y == side - 1;
    return 4 - (onX ? 1 : 0) - (onY ? 1 : 0);
}

// Rebuilds the square grid from the wire list. Anchors a corner light at (0,0)
// and propagates outward: a light's cell is forced once it is orthogonally
// adjacent to all its placed neighbors, in bounds, unoccupied, and its degree
// matches the cell type. Returns light ID -> grid cell (x, y).
Dictionary<int, (int x, int y)> ReconstructGrid(Dictionary<int, HashSet<int>> adj)
{
    var n = adj.Count;
    var side = (int)Math.Sqrt(n);
    if (side * side != n)
    {
        throw new InvalidDataException($"Node count {n} is not a perfect square");
    }

    var pos = new Dictionary<int, (int x, int y)>();
    var occupied = new HashSet<(int x, int y)>();
    var queue = new Queue<int>();

    // Locks a light into a cell and schedules its neighbors for re-checking.
    void Place(int id, (int x, int y) cell)
    {
        pos[id] = cell;
        occupied.Add(cell);
        foreach (var nb in adj[id]) queue.Enqueue(nb);
    }

    // Anchor a corner (degree 2) at (0,0); its two neighbors are (1,0) and (0,1)
    // (the transposed orientation is an equally valid grid).
    var corner = adj.First(kv => kv.Value.Count == 2).Key;
    var cornerNeighbors = adj[corner].ToList();
    Place(corner, (0, 0));
    Place(cornerNeighbors[0], (1, 0));
    Place(cornerNeighbors[1], (0, 1));

    // Worklist propagation: placing a light only affects its neighbors, so
    // re-check just those. A light is placed once its cell is forced.
    while (queue.Count > 0)
    {
        var v = queue.Dequeue();
        if (pos.ContainsKey(v))
        {
            continue;
        }
        var placedNeighbors = adj[v].Where(pos.ContainsKey).ToList();
        if (placedNeighbors.Count == 0)
        {
            continue;
        }

        // Candidate cells: orthogonally adjacent to every placed neighbor,
        // inside the grid, unoccupied, and matching the light's degree.
        HashSet<(int x, int y)>? candidates = null;
        foreach (var u in placedNeighbors)
        {
            var (ux, uy) = pos[u];
            var here = new HashSet<(int x, int y)>
            {
                (ux + 1, uy), (ux - 1, uy), (ux, uy + 1), (ux, uy - 1)
            };
            candidates = candidates == null ? here : candidates.Intersect(here).ToHashSet();
        }
        var valid = candidates!
            .Where(p => p.x >= 0 && p.x < side && p.y >= 0 && p.y < side)
            .Where(p => !occupied.Contains(p))
            .Where(p => ExpectedDegree(p.x, p.y, side) == adj[v].Count)
            .ToList();

        if (valid.Count == 1)
        {
            Place(v, valid[0]);
        }
    }

    if (pos.Count != n)
    {
        throw new InvalidDataException($"Stuck: {n - pos.Count} lights unplaced");
    }
    return pos;
}

// Converts the light ID -> cell map into a 2D array: grid[y][x] is the light ID
// at cell (x, y).
int[][] BuildGrid(Dictionary<int, (int x, int y)> pos, int side)
{
    var grid = new int[side][];
    for (var y = 0; y < side; y++)
    {
        grid[y] = new int[side];
    }
    foreach (var (id, (x, y)) in pos) grid[y][x] = id;
    return grid;
}

// Returns the light ID in the center cell of the grid. For an odd side length
// the grid has a single center cell.
int CenterLight(int[][] grid) => grid[grid.Length / 2][grid[0].Length / 2];

// Finds the correct orientation of the reconstructed grid. Tries all 8
// symmetries of the square (4 rotations x 2 reflections); the right one maps
// every anchor light to its target coordinate, with the translation fixed by
// the first anchor. Returns the oriented light ID -> coordinate map.
Dictionary<int, (int x, int y)> OrientGrid(
    Dictionary<int, (int x, int y)> pos, int side,
    Dictionary<int, (int x, int y)> anchors)
{
    var s = side - 1;
    for (var rot = 0; rot < 4; rot++)
    {
        foreach (var flip in new[] { false, true })
        {
            (int x, int y) T((int x, int y) p)
            {
                (int x, int y) q = rot switch
                {
                    0 => p,
                    1 => (s - p.y, p.x),
                    2 => (s - p.x, s - p.y),
                    _ => (p.y, s - p.x),
                };
                return flip ? (s - q.x, q.y) : q;
            }

            var first = anchors.First();
            var p1 = T(pos[first.Key]);
            (int x, int y) offset = (first.Value.x - p1.x, first.Value.y - p1.y);

            var matches = anchors.All(a =>
            {
                var q = T(pos[a.Key]);
                return q.x + offset.x == a.Value.x && q.y + offset.y == a.Value.y;
            });
            if (!matches)
            {
                continue;
            }

            return pos.ToDictionary(
                kv => kv.Key,
                kv =>
                {
                    var q = T(kv.Value);
                    return (q.x + offset.x, q.y + offset.y);
                });
        }
    }
    throw new InvalidDataException("No rotation/flip matches the target coordinates");
}

var adj = ReadConnections("input.txt");
var pos = ReconstructGrid(adj);

var side = (int)Math.Sqrt(adj.Count);
var grid = BuildGrid(pos, side);

// Verify: every wire in the manual connects orthogonally adjacent lights,
// and the wire count matches a side x side grid exactly.
var edges = 0;
var allOrthogonal = true;
foreach (var (u, neighbors) in adj)
{
    foreach (var v in neighbors)
    {
        if (u < v)
        {
            edges++;
        }
        var (ux, uy) = pos[u];
        var (vx, vy) = pos[v];
        var dist = Math.Abs(ux - vx) + Math.Abs(uy - vy);
        if (dist != 1)
        {
            allOrthogonal = false;
        }
    }
}
var expectedEdges = 2 * side * (side - 1);
Console.WriteLine($"Grid: {side}x{side}, wires: {edges} (expected {expectedEdges}), all wires orthogonal: {allOrthogonal}");

var anchors = new Dictionary<int, (int x, int y)>
{
    [1] = (47, 30),
    [2] = (29, 59),
    [3] = (56, 35),
};
var oriented = OrientGrid(pos, side, anchors);

Console.WriteLine($"Day 06 part 1, result: {CenterLight(grid)}");
Console.WriteLine($"Day 06 part 2, result: {oriented[2026].x},{oriented[2026].y}");
