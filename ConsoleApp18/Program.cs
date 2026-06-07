using System;
using System.Linq;

interface IOutput
{
    void Show();
    void Show(string info);
}

interface IMath
{
    int Max();
    int Min();
    float Avg();
    bool Search(int valueToSearch);
}

interface ISort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}

class Array : IOutput, IMath, ISort
{
    private int[] data;

    public Array(int[] arr)
    {
        data = arr;
    }

    public void Show()
    {
        Console.WriteLine("Елементи масиву:");
        Console.WriteLine(string.Join(" ", data));
    }

    public void Show(string info)
    {
        Console.WriteLine(info);
        Console.WriteLine(string.Join(" ", data));
    }

    public int Max()
    {
        return data.Max();
    }

    public int Min()
    {
        return data.Min();
    }

    public float Avg()
    {
        return (float)data.Average();
    }

    public bool Search(int valueToSearch)
    {
        return data.Contains(valueToSearch);
    }

    public void SortAsc()
    {
        System.Array.Sort(data);
    }

    public void SortDesc()
    {
        System.Array.Sort(data);
        System.Array.Reverse(data);
    }

    public void SortByParam(bool isAsc)
    {
        if (isAsc)
            SortAsc();
        else
            SortDesc();
    }
}

class Program
{
    static void Main()
    {
        int[] numbers = { 8, 3, 15, 1, 10, 7 };

        Array arr = new Array(numbers);

        Console.WriteLine("=== Завдання 1 ===");
        arr.Show();
        arr.Show("Виведення масиву з повідомленням:");

        Console.WriteLine("\n=== Завдання 2 ===");
        Console.WriteLine($"Максимум: {arr.Max()}");
        Console.WriteLine($"Мінімум: {arr.Min()}");
        Console.WriteLine($"Середнє арифметичне: {arr.Avg()}");

        int searchValue = 10;
        Console.WriteLine(
            $"Пошук {searchValue}: {arr.Search(searchValue)}");

        Console.WriteLine("\nСортування за зростанням");
        arr.SortAsc();
        arr.Show();

        Console.WriteLine("\nСортування за спаданням");
        arr.SortDesc();
        arr.Show();

        Console.WriteLine("\n SortByParam(true)");
        arr.SortByParam(true);
        arr.Show();

        Console.WriteLine("\nSortByParam(false)");
        arr.SortByParam(false);
        arr.Show();
    }
}