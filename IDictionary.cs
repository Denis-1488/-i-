using System;
using System.Collections.Generic;
using System.Text;

public interface IDictionary
{
    void Add(string word, string translation);
    string[] Translate(string word);
}

