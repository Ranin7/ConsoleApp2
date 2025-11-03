using System;
//Encapsulation
class Encapsulation

{
    class Food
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
    
        public void Open()
        {
            Food fruity = new Food();
            fruity.SetName("Apple");
            Console.WriteLine(fruity.GetName());
        }
}



//Inheritance
class Inheritance
{
    class Food
    {
        public void Fruits() { }
    }

    class Apple : Food
    {
        public void Healthy() { }

    }
   
    
        public void Open()
        {
            Apple apple = new Apple();
            apple.Fruits();
            apple.Healthy();
            Console.WriteLine("Fruits are a type of food. ");
            Console.WriteLine("The Apple is Healthy");


        }
    }




//Polymorphism
class Polymorphism
{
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

    
    
        public void Open()
        {
            Food apple = new Apple();
            Food banan = new Banana();

            apple.Sweet();
            banan.Sweet();
        }
    
}

//Abstraction
class Absraction
{
    abstract class Food
    {
        public abstract void Healthy();
    }

    class Sweety : Food
    {
        public override void Healthy()
        {
            Console.WriteLine("Healthy and Sweety ");
        }
    }
    class Bad : Food
    {
        public override void Healthy()
        {
            Console.WriteLine("Food is Bad");
        }
    }
    
    
        public void Open()
        {
            Food sweety = new Sweety();
            Food bad = new Bad();

            sweety.Healthy();
            bad.Healthy();
        }
    
}
 class MainProgram
{
    static void Main()
    {
        Encapsulation encapsulation = new Encapsulation();
        encapsulation.Open();
        Inheritance inheritance = new Inheritance();
        inheritance.Open();
        Polymorphism polymorphism = new Polymorphism();
        polymorphism.Open();
        Absraction absraction = new Absraction();
        absraction.Open();
    }
}

 