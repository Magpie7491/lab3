
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml.Serialization;

public class Word
{
    [XmlText]
    public string Value { get; set; }

    public Word() { }

    public Word(string value)
    {
        Value = value;
    }
}

public class Punctuation
{
    [XmlText]
    public string Value { get; set; }

    public Punctuation() { }

    public Punctuation(string value)
    {
        Value = value;
    }
}

public class Sentence
{
    [XmlElement("word", typeof(Word))]
    [XmlElement("punctuation", typeof(Punctuation))]
    public List<object> Tokens { get; set; } = new List<object>();

    public int WordCount()
    {
        int count = 0;

        foreach (var token in Tokens)
        {
            if (token is Word)
                count++;
        }

        return count;
    }

    public override string ToString()
    {
        string result = "";

        foreach (var token in Tokens)
        {
            if (token is Word word)
            {
                if (result.Length > 0 &&
                    !result.EndsWith(" ") &&
                    !result.EndsWith("("))
                    result += " ";

                result += word.Value;
            }
            else if (token is Punctuation punctuation)
            {
                result += punctuation.Value;
            }
        }

        return result;
    }
}

public class Text
{
    [XmlElement("sentence")]
    public List<Sentence> Sentences { get; set; } = new List<Sentence>();

    public void SortByWordCount()
    {
        foreach (var sentence in Sentences.OrderBy(s => s.WordCount()))
        {
            Console.WriteLine(sentence);
        }
    }

    public void SortByLength()
    {
        foreach (var sentence in Sentences.OrderBy(s => s.ToString().Length))
        {
            Console.WriteLine(sentence);
        }
    }

    public void FindWords(int length)
    {
        List<string> words = new List<string>();

        foreach (var sentence in Sentences)
        {
            if (sentence.Tokens.Count > 0 &&
                sentence.Tokens[sentence.Tokens.Count - 1] is Punctuation p &&
                p.Value == "?")
            {
                foreach (var token in sentence.Tokens)
                {
                    if (token is Word word && word.Value.Length == length)
                    {
                        if (!words.Contains(word.Value))
                            words.Add(word.Value);
                    }
                }
            }
        }

        Console.WriteLine("Найденные слова:");

        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
    }

    public void RemoveConsonantWords(int length)
    {
        string vowels = "аеёиоуыэюяaeiou";

        foreach (var sentence in Sentences)
        {
            sentence.Tokens.RemoveAll(token =>
                token is Word word &&
                word.Value.Length > 0 &&
                word.Value.Length == length &&
                char.IsLetter(word.Value[0]) &&
                !vowels.Contains(char.ToLower(word.Value[0])));
        }
    }

    public void ReplaceWords(int sentenceNumber, int length, string replacement)
    {
        if (sentenceNumber < 1 || sentenceNumber > Sentences.Count)
        {
            Console.WriteLine("Такого предложения нет!");
            return;
        }

        Sentence sentence = Sentences[sentenceNumber - 1];

        foreach (var token in sentence.Tokens)
        {
            if (token is Word word && word.Value.Length == length)
            {
                word.Value = replacement;
            }
        }
    }

    public void RemoveStopWords(List<string> stopWords)
    {
        foreach (var sentence in Sentences)
        {
            sentence.Tokens.RemoveAll(token =>
                token is Word word &&
                stopWords.Contains(word.Value.ToLower()));
        }
    }

    public void ExportToXml(string path)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(Text));

        using (FileStream file = new FileStream(path, FileMode.Create))
        {
            serializer.Serialize(file, this);
        }

        Console.WriteLine("XML-файл успешно создан!");
    }
}

public class TextParser
{
    public Text Parse(string text)
    {
        Text result = new Text();
        Sentence sentence = new Sentence();
        string word = "";

        foreach (char c in text)
        {
            if (char.IsLetterOrDigit(c) || c == '\'')
            {
                word += c;
            }
            else
            {
                if (word.Length > 0)
                {
                    sentence.Tokens.Add(new Word(word));
                    word = "";
                }

                if (char.IsPunctuation(c))
                {
                    sentence.Tokens.Add(new Punctuation(c.ToString()));

                    if (c == '.' || c == '!' || c == '?')
                    {
                        result.Sentences.Add(sentence);
                        sentence = new Sentence();
                    }
                }
            }
        }

        if (word.Length > 0)
        {
            sentence.Tokens.Add(new Word(word));
        }

        if (sentence.Tokens.Count > 0)
        {
            result.Sentences.Add(sentence);
        }

        return result;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите текст:");

        string input = Console.ReadLine() ?? "";

        TextParser parser = new TextParser();
        Text text = parser.Parse(input);

        while (true)
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1. Сортировка по количеству слов");
            Console.WriteLine("2. Сортировка по длине предложения");
            Console.WriteLine("3. Поиск слов в вопросительных предложениях");
            Console.WriteLine("4. Удаление слов, начинающихся с согласной");
            Console.WriteLine("5. Замена слов в предложении");
            Console.WriteLine("6. Удаление стоп-слов");
            Console.WriteLine("7. Экспорт в XML");
            Console.WriteLine("8. Показать текущий текст");
            Console.WriteLine("0. Выход");

            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    text.SortByWordCount();
                    break;

                case "2":
                    text.SortByLength();
                    break;

                case "3":
                    Console.Write("Введите длину слова: ");

                    if (int.TryParse(Console.ReadLine(), out int searchLength))
                    {
                        text.FindWords(searchLength);
                    }
                    break;

                case "4":
                    Console.Write("Введите длину слова: ");

                    if (int.TryParse(Console.ReadLine(), out int removeLength))
                    {
                        text.RemoveConsonantWords(removeLength);
                    }
                    break;

                case "5":
                    Console.Write("Номер предложения: ");
                    int.TryParse(Console.ReadLine(), out int number);

                    Console.Write("Длина слова: ");
                    int.TryParse(Console.ReadLine(), out int replaceLength);

                    Console.Write("Строка для замены: ");
                    string replacement = Console.ReadLine() ?? "";

                    text.ReplaceWords(number, replaceLength, replacement);
                    break;

                case "6":
                    string path = "stopwords_ru.txt";

                    if (File.Exists(path))
                    {
                        string[] lines = File.ReadAllLines(path);

                        List<string> stopWords = new List<string>();

                        foreach (string line in lines)
                        {
                            string word = line.Trim().ToLower();

                            if (word != "")
                            {
                                stopWords.Add(word);
                            }
                        }

                        text.RemoveStopWords(stopWords);

                        Console.WriteLine("Русские стоп-слова удалены!");
                    }
                    else
                    {
                        Console.WriteLine("Файл stopwords_ru.txt не найден!");
                    }
                    break;

                case "7":
                    text.ExportToXml("text.xml");
                    break;

                case "8":
                    foreach (var sentence in text.Sentences)
                    {
                        Console.WriteLine(sentence);
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }
        }
    }
}
