int s = 1;
for (int i = 1; i<=9; i++)
{
    for (int j = 1; j<=9; j++)
    {
        s = i * j;
        Console.WriteLine($"{i} * {j} = {s}");
    }
}
