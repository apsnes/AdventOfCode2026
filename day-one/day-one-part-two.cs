var input = File.ReadAllLines("day-one-input.csv");

var counts = new int[1000];
var dict = new SortedDictionary<int, List<int>>();

foreach (var line in input)
{
    var currNum = int.Parse(line);
    counts[currNum]++;
}

for (int i = 0; i < 1000; i++)
{
    var curr = counts[i];
    if (curr == 0) continue;
    if (!dict.ContainsKey(curr)) dict[curr] = [];
    dict[curr].Add(i);
}

var ids = new List<int>();

foreach (var kvp in dict)
{
    foreach (var id in kvp.Value)
    {
        ids.Add(id);
        if (ids.Count > 2) break;
    }
    if (ids.Count > 2) break;
}

var res = ids[0] * ids[1] * ids[2];
System.Console.WriteLine(res);