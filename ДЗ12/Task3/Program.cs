
MyList<int> numbers = new MyList<int>();

for (int i = 1; i <= 5; i++)
{
    numbers.Add(i * 10);
}

Console.WriteLine($"Size: {numbers.Size}");
Console.WriteLine($"Capacity: {numbers.Capacity}");

for (int i = 0; i < numbers.Size; i++)
{
    Console.Write(numbers[i] + " ");
}
Console.WriteLine();

numbers.Erase(1);

Console.WriteLine("После удаления:");
for (int i = 0; i < numbers.Size; i++)
{
    Console.Write(numbers[i] + " ");
}
Console.WriteLine();

numbers[0] = 100;

Console.WriteLine($"Первый элемент: {numbers[0]}");

numbers.Capacity = 4;

Console.WriteLine($"Size: {numbers.Size}");
Console.WriteLine($"Capacity: {numbers.Capacity}");

MyList<string> names = new MyList<string>();

names.Add("Анна");
names.Add("Мария");

Console.WriteLine(names[0]);
Console.WriteLine(names[1]);

try
{
    Console.WriteLine(numbers[10]);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ошибка: индекс за пределами списка");
}

try
{
    numbers.Capacity = 2;
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ошибка: Capacity не может быть меньше Size");
}

MyList<int> emptyList = new MyList<int>(0);

emptyList.Add(42);

Console.WriteLine($"Size: {emptyList.Size}");
Console.WriteLine($"Capacity: {emptyList.Capacity}");
Console.WriteLine($"Элемент: {emptyList[0]}");
