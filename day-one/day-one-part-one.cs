var input = File.ReadAllLines("day-one-input.csv");

var counts = new int[1000];
var pq = new PriorityQueue<int, int>();

foreach (var line in input)
{
    var currNum = int.Parse(line);
    counts[currNum]++;
    pq.Enqueue(currNum, -counts[currNum]);
}

var ids = new List<int>();

while (ids.Count < 3)
{
    var curr = pq.Dequeue();
    if (ids.Contains(curr)) continue;
    ids.Add(curr);
}

var res = ids[0] * ids[1] * ids[2];
System.Console.WriteLine(res);