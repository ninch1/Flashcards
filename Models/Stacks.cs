using System;

namespace Flashcards.Models;

public class Stacks // Had to name it Stacks instead of Stack because of built in Stack class
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Stacks(string name)
    {
        Name = name;
    }
    public Stacks(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
