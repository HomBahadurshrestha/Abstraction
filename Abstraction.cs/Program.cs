using System;
namespace Abstraction.cs{
    abstract class AbsClass{
        public abstract void AbstractMethod();
        public void NonAbstractMethod()
        {
            Console.WriteLine("Non Abstract Method");
        }
        class Derived : AbsClass
        {
            public override void AbstractMethod() {
                Console.WriteLine("Overriding AbstractMethod in Derived class");
        }
            class OOPAbstractClass
            {
                static void Main(string[] args)
                {
                    Derived d=new Derived();
                    d.NonAbstractMethod();
                    d.AbstractMethod();
                }
            }
       
        
        }
    }
}
