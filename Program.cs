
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

