var input = File.ReadAllLines("day-two-input.csv")[0];

var dict = new Dictionary<char, int>();

foreach (var c in input)
{
    if (!dict.ContainsKey(c)) dict[c] = 0;
    dict[c]++;
}

var currDistance = dict['r'] * 6;
if (dict.ContainsKey('v')) currDistance += 5;
else currDistance += 4;

if (dict.ContainsKey('v'))
{
    var violetDistance = (dict['v'] - 1) * 6;
    if (dict.ContainsKey('b')) violetDistance += 5;
    else violetDistance += 4;
    currDistance += violetDistance;
}

if (dict.ContainsKey('b'))
{
    var blueDistance = (dict['b'] - 1) * 6;
    if (dict.ContainsKey('g')) blueDistance += 5;
    else blueDistance += 4;
    currDistance += blueDistance;
}

if (dict.ContainsKey('g'))
{
    var greenDistance = (dict['g'] - 1) * 6;
    if (dict.ContainsKey('y')) greenDistance += 5;
    else greenDistance += 4;
    currDistance += greenDistance;
}

if (dict.ContainsKey('y'))
{
    var yellowDistance = (dict['y'] - 1) * 6;
    if (dict.ContainsKey('o')) yellowDistance += 5;
    else yellowDistance += 4;
    currDistance += yellowDistance;
}

if (dict.ContainsKey('o'))
{
    var orangeDistance = (dict['o'] - 1) * 6;
    currDistance += orangeDistance;
}

System.Console.WriteLine(currDistance);