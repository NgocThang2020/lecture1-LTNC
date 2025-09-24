using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;

class TextProcessor
{
    private string originalText;
    private string normalizedText;
    private int wordCount;
    private int distinctWordCount;
    private Dictionary<string, int> wordFrequency;

    public TextProcessor(string text)
    {
        originalText = text;
        normalizedText = "";
        wordFrequency = new Dictionary<string, int>();
    }

    public string NormalizeText()
    {
        string text = Regex.Replace(originalText.Trim(), @"\s+", " ");
        string[] sentences = Regex.Split(text, @"(?<=[.!?])");
        for (int i = 0; i < sentences.Length; i++)
        {
            string s = sentences[i].Trim();
            if (s.Length > 0)
            {
                sentences[i] = char.ToUpper(s[0]) + s.Substring(1);
            }
        }

        normalizedText = string.Join(" ", sentences).Trim();
        return normalizedText;
    }

    public void AnalyzeText()
    {
        var matches = Regex.Matches(normalizedText.ToLower(), @"\w+");
        List<string> words = matches.Cast<Match>().Select(m => m.Value).ToList();

        wordCount = words.Count;
        distinctWordCount = words.Distinct().Count();

        foreach (var w in words)
        {
            if (wordFrequency.ContainsKey(w))
                wordFrequency[w]++;
            else
                wordFrequency[w] = 1;
        }
    }

    public void DisplayResults()
    {
        Console.WriteLine("Van ban da chuan hoa:");
        Console.WriteLine(normalizedText);

        Console.WriteLine("\nThong ke:");
        Console.WriteLine($"Tong so tu: {wordCount}");
        Console.WriteLine($"So tu khac nhau: {distinctWordCount}");

        Console.WriteLine("\nTan suat tu:");
        foreach (var kv in wordFrequency.OrderBy(k => k.Key))
        {
            Console.WriteLine($"{kv.Key}: {kv.Value}");
        }
    }
}

namespace bai3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap van ban: ");
            string input = Console.ReadLine();

            TextProcessor processor = new TextProcessor(input);
            processor.NormalizeText();
            processor.AnalyzeText();
            processor.DisplayResults();
            Console.ReadKey();
        }
    }
}
