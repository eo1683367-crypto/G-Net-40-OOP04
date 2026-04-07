using System.Numerics;
using System.Xml.Linq;

namespace G_Net_40_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            // Part 01 : Theoretical Questions

            // Q1: What is the difference between static binding and dynamic binding? When does each one happen?     
            // Q2: What is the difference between method overloading and method overriding?      
            // Q3: What keywords are used for Method Overriding? What does each one mean ?

            //---------------------------------------------------------------------------------------------------

            // Answers:Q1):

            // Static Binding (Compile Time):
            // Static binding means the method call is resolved at compile time.
            // Where It Happens :
            // Method overloading - Method hiding (new keyword) - Private methods - Static methods

            // Example of static Binding :

            //class A
            //{
            //public virtual void Show()
            //    => Console.WriteLine("A");
            //}
            //class B : A
            //{
            //    public new void Show()
            //        => Console.WriteLine("B");
            //}
            // A obj = new B();
            // obj.Show();

            // Output: A

            // new hides the method instead of overriding → static binding → reference type A wins

            //----------------------------------------------------------------------------------------------

            // Dynamic Binding (Runtime):
            // Dynamic binding means the method call is resolved at runtime based on the actual object.
            // Where It Happens :
            // Virtual methods - Method overriding - Interface calls

            // Example of dynamic Binding :

            // class A
            // {
            // public virtual void Show() => Console.WriteLine("A");
            // }
            // class B : A
            // {
            //     public override void Show() => Console.WriteLine("B");
            // }
            // A obj = new B();
            // obj.Show();

            // Output: B

            // virtual + override → dynamic binding → runtime checks actual object B

            //--------------------------------------------------------------------------------------------------


            // Answers:Q2):

            // method overloading : Same method name, different parameter lists — within the same class.
            // Resolved at compile time.

            // public class Calculator
            // {
            // public int Add(int a, int b) => a + b;
            // public double Add(double a, double b) => a + b;
            // public int Add(int a, int b, int c) => a + b + c;
            // }

            // -----------------------------------------------------------------------------------------------


            // method overriding :Derived class overrides a virtual method from the base class using the override keyword.

            // public class Animal
            // {
            //    public virtual void Speak()
            //        => Console.WriteLine("Animal makes a sound");
            // } 
            // public class Dog : Animal
            // {
            //    public override void Speak()
            //        => Console.WriteLine("Dog barks");
            // }

            //in program:
            //Dog d = new Dog();
            //d.Speak(); // "Dog barks" ✅ calls the overridden method


            //---------------------------------------------------------------------------------------------------


            // Keywords in Overriding
            // virtual :  Allows a method to be overridden in a derived class
            // override :  Provides a new implementation of a base method
            // new : Hides the base method(not polymorphism)

            #endregion



        }
    }
}
