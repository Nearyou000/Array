Random r = new Random();

int[] arr = new int[1000];
int max2 = -1;
int max7 = -1;
int max14 = -1;
int max = -1;

for (int i = 0; i < arr.Length; i++)
{
    arr[i] = r.Next(0, 10000);
}

for (int i = 0; i < arr.Length; i++)
{
    if(arr[i] > max)
    {
        max = arr[i];
    }

    if (arr[i] > max14 && arr[i] % 14 == 0)
    {
        max14 = arr[i];
    }

    if (arr[i] > max7 && arr[i] % 7 == 0)
    {
        max7 = arr[i];
    }

    if (arr[i] > max2 && arr[i] % 2 == 0)
    {
        max2 = arr[i];
    }
}

if(max2 * max7 > max14 * max)
{
    Console.WriteLine(max2 * max7);
}
else
{
    Console.WriteLine(max14 * max);
} 