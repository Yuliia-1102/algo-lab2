using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

public class BloomFilterWithCounters
{
    private readonly int m;
    private readonly int l;
    private readonly int[] counters;
    public int ElementsAdded { get; private set; }

    public BloomFilterWithCounters(int m, int l)
    {
        this.m = m;
        this.l = l;
        counters = new int[m]; // масив лічильників розміру m
        ElementsAdded = 0; // лічильник доданих елментів
    }

    private int Hash(string item, int seed)
    {
        string data = item + seed;
        byte[] bytes = Encoding.UTF8.GetBytes(data);

        using SHA256 sha = SHA256.Create();
        byte[] hashBytes = sha.ComputeHash(bytes);

        string hex = BitConverter.ToString(hashBytes).Replace("-", "");
        BigInteger big = BigInteger.Parse("0" + hex, System.Globalization.NumberStyles.HexNumber);

        return (int)(big % m);
    }

    public void Add(string item)
    {
        for (int i = 0; i < l; i++)
        {
            int pos = Hash(item, i);
            counters[pos]++;
        }
        ElementsAdded++;
    }

    public bool Check(string item)
    {
        for (int i = 0; i < l; i++)
        {
            int pos = Hash(item, i);
            if (counters[pos] == 0)
                return false;
        }
        return true;
    }

    public void Remove(string item)
    {
        for (int i = 0; i < l; i++)
        {
            int pos = Hash(item, i);
            if (counters[pos] > 0)
                counters[pos]--;
        }
    }
}

public class Program
{
    public static void ProcessFile(string inputFile, string outputFile, int m = 1000000, int l = 7)
    {
        BloomFilterWithCounters bf = new BloomFilterWithCounters(m, l);

        List<double> addTimes = new();
        List<double> checkTimes = new();
        List<double> removeTimes = new();

        HashSet<string> trulyAdded = new();
        List<(string item, bool result, bool trulyInSet)> checkResults = new();
        List<string> results = new();

        foreach (string rawLine in File.ReadLines(inputFile))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line == "#")
                break;

            char operation = line[0];
            string item = line.Length > 2 ? line.Substring(2).Trim() : "";

            Stopwatch sw = new();

            if (operation == '+')
            {
                sw.Start();
                bf.Add(item);
                sw.Stop();
                addTimes.Add(sw.Elapsed.TotalSeconds);
                trulyAdded.Add(item);
            }
            else if (operation == '?')
            {
                sw.Start();
                bool result = bf.Check(item);
                sw.Stop();
                checkTimes.Add(sw.Elapsed.TotalSeconds);

                results.Add(result ? "Y" : "N");
                checkResults.Add((item, result, trulyAdded.Contains(item)));
            }
            else if (operation == '-')
            {
                sw.Start();
                bf.Remove(item);
                sw.Stop();
                removeTimes.Add(sw.Elapsed.TotalSeconds);

                if (trulyAdded.Contains(item))
                    trulyAdded.Remove(item);
            }
        }

        File.WriteAllLines(outputFile, results);

        Console.WriteLine($"Елементів додано: {bf.ElementsAdded}");

        if (addTimes.Count > 0)
        {
            Console.WriteLine($"Загальний час додавання: {Sum(addTimes):F9} сек");
            Console.WriteLine($"Середній час додавання: {Average(addTimes):F9} сек\n");
        }

        if (checkTimes.Count > 0)
        {
            Console.WriteLine($"Загальний час перевірки: {Sum(checkTimes):F9} сек");
            Console.WriteLine($"Середній час перевірки: {Average(checkTimes):F9} сек\n");
        }

        if (removeTimes.Count > 0)
        {
            Console.WriteLine($"Загальний час вилучення: {Sum(removeTimes):F9} сек");
            Console.WriteLine($"Середній час вилучення: {Average(removeTimes):F9} сек\n");
        }

        int falsePositives = 0;
        int trueNegatives = 0;
        int totalChecksNotInSet = 0;

        foreach (var (item, result, trulyInSet) in checkResults)
        {
            if (!trulyInSet)
            {
                totalChecksNotInSet++;
                if (result) falsePositives++;
                else trueNegatives++;
            }
        }

        if (totalChecksNotInSet > 0)
        {
            double fpRate = (double)falsePositives / totalChecksNotInSet;
            Console.WriteLine($"Перевірок елементів не з множини: {totalChecksNotInSet}");
            Console.WriteLine($"Хибнопозитивних: {falsePositives}");
            Console.WriteLine($"Ймовірність хибнопозитивних: {fpRate:F4} ({fpRate * 100:F2}%)");
        }
    }

    private static double Sum(List<double> list)
    {
        double s = 0;
        foreach (double v in list) s += v;
        return s;
    }

    private static double Average(List<double> list)
    {
        return Sum(list) / list.Count;
    }

    public static void Main(string[] args)
    {
        string projectRoot = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;
        string inputFile = Path.Combine(projectRoot, "input.txt");
        string outputFile = Path.Combine(projectRoot, "output.txt");

        ProcessFile(inputFile, outputFile, 1_000_000, 7);
    }
}
