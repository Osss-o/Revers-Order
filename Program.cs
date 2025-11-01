
Console.WriteLine("EnterTheNumber:");
int[] num = new int[5];
for (int x = 0; x < 5; x++)
{
    num[x]=Convert.ToInt32(Console.ReadLine());
}
Array.Reverse(num);
Console.WriteLine("Numbers in reverse order are:");
foreach (var item in num)
{
    Console.WriteLine(item);
}

