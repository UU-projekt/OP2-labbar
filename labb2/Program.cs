// tests from step 1
using System.Diagnostics;

var StepSequenceTestInstance = new StepSequence(5, 5);
Console.WriteLine(StepSequenceTestInstance.Next());
Console.WriteLine(StepSequenceTestInstance.Next());
Console.WriteLine(StepSequenceTestInstance.Next());

// test from step 3
var CycleTestInstance = new Cycle<string>(["ett", "två", "tre"]);

// testa att Next() går över ordentligt
Console.WriteLine(CycleTestInstance.Next());
Console.WriteLine(CycleTestInstance.Next());
Console.WriteLine(CycleTestInstance.Next());
Console.WriteLine(CycleTestInstance.Next()); // bör printa "ett"

// testa last
Console.WriteLine(CycleTestInstance.Last());

// testa first
Console.WriteLine(CycleTestInstance.First());

// Test from step 4


var CycleInstance1 = new Cycle<int>([1, 2, 3]);
var CycleInstance2 = new Cycle<int>([100, 200, 300]);
var CycleInstance3 = new Cycle<int>([1000, 2000, 3000]);

var StepSequence1 = new StepSequence(5, 5);
var StepSequence2 = new StepSequence(10, 3);
var StepSequence3 = new StepSequence(20, 2);

var ISequenceList = new List<ISequence<int>> { StepSequence1, StepSequence2, StepSequence3, CycleInstance1, CycleInstance2, CycleInstance3 };

foreach (var ISequenceItem in ISequenceList)
{
    Console.WriteLine($"Calling Take() on {ISequenceItem.GetType()}");
    var Items = ISequenceItem.Take(5);
    var ItemsAsStringList = string.Join(",", Items);
    Console.WriteLine($"Items: {ItemsAsStringList}");
}

interface ISequence<T>
{
    T Next();

    T[] Take(int n)
    {
        T[] output = new T[n];
        for (int i = 0; i < n; i++)
            output[i] = Next();
        return output;
    }
}

// STEP 1
class StepSequence : ISequence<int>
{
    public int StartingValue { get; }
    public int StepSize { get; }
    private int StepsTaken = 0;
    public StepSequence(int StartingValue, int StepSize)
    {
        this.StartingValue = StartingValue;
        this.StepSize = StepSize;
    }

    public int Next()
    {
        this.StepsTaken += 1;
        int ThisStepValue = this.StepsTaken * this.StepSize;
        return this.StartingValue + ThisStepValue;
    }
}

// STEP 2
interface IFiniteSequence<T> : ISequence<T>
{
    T First();
    T Last();
}

// STEP 3
class Cycle<T> : IFiniteSequence<T>
{
    private T[] Elements;
    private int ElementPointer;
    public Cycle(T[] Elements)
    {
        this.Elements = Elements;
    }

    private T GetCurrentElement()
    => Elements[ElementPointer];

    public T Next()
    {
        ElementPointer = (ElementPointer + 1) % Elements.Length;
        return GetCurrentElement();
    }

    public T First()
    {
        ElementPointer = 0;
        return GetCurrentElement();
    }

    public T Last()
    {
        ElementPointer = Elements.Length - 1;
        return GetCurrentElement();
    }
}

// Advanced
interface IPredicate<T>
{
    bool Check(T item);
}

class FilterSequence<T> : ISequence<T>
{
    private ISequence<T> Values;
    private IPredicate<T> Predicate;

    public FilterSequence(ISequence<T> Values, IPredicate<T> Predicate)
    {
        this.Values = Values;
        this.Predicate = Predicate;
    }

    public T Next()
    {
        // Could run forever if the Predicate finds no items. Should ideally find a way to track position OR set a sanity check number like max 1000 iterations or whatevs
        while (true)
        {
            var ItemValue = Values.Next();
            if (Predicate.Check(ItemValue))
                return ItemValue;
        }
    }
}

class EvenPredicate : IPredicate<int>
{
    public bool Check(int nr)
    => nr % 2 == 0;
}

class StartsWithPredicate : IPredicate<string>
{
    private char CharToCheck;
    public StartsWithPredicate(char Character)
    {
        CharToCheck = Character;
    }

    public bool Check(string Str)
    => Str.StartsWith(CharToCheck);
}

class IsPalindromePredicate : IPredicate<string>
{
    public bool Check(string str)
    => new string(str.Reverse().ToArray()) == str;
}

