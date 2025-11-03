using System;
//Encapsulation
/*class Food
{
    private string name;

    public void SetName(string newName)
    {
        name = newName;
    }

    public string GetName()
    {
        return name;
    }
}
class Program
{
    static void Main()
    {
        Food fruity = new Food();
        fruity.SetName("Apple");
        Console.WriteLine(fruity.GetName());
    }
}
/*

/*   //Inheritance
class Food
{
    public void Fruits() { }
}

class Apple : Food 
{
    public void Healthy() { }
    
}
class Program
{
    static void Main()
    {
        Apple apple = new Apple();
        apple.Fruits();  
        apple.Healthy();
        Console.WriteLine("Fruits are a type of food. ");
        Console.WriteLine("The Apple is Healthy");


    }
}

*/


/*
 * //Polymorphism
class Food
{
    public virtual void Sweet()
    {
        Console.WriteLine("Food sweety");
    }
}
class Apple : Food
{
    public override void Sweet()
    {
        Console.WriteLine("Green");
    }
}
class Banana : Food
{
    public override void Sweet()
    {
        Console.WriteLine("Yallow");
    }
}

class Program
{
    static void Main()
    {
        Food apple = new Apple();
        Food banan = new Banana();

        apple.Sweet();  
        banan.Sweet();  
    }
}

 */

/*
 //Abstraction
abstract class Food
{
    public abstract void Healthy(); 
}

class Sweety: Food
{
    public override void Healthy()
    {
        Console.WriteLine("Healthy and Sweety ");
    }
}
class  Bad : Food
{
    public override void Healthy()
    {
        Console.WriteLine("Food is Bad");
    }
}
class Program
{
    static void Main()
    {
        Food sweety = new Sweety();
        Food bad = new Bad();

        sweety.Healthy();
        bad.Healthy();
    }
}

 */