using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace derivedClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // create an instance of the derived classes
            DerivedClass1 derivedClass1 = new DerivedClass1();

            // demonstrate the overridden methods of the derived class
            Console.WriteLine("Calling the methods of DerivedClass1...\n");
            Console.WriteLine($"Method1 in the derived class overrides the base class and provides a custom message: {derivedClass1.Method1()}");

            derivedClass1.Method2();

/*Output:
Calling the methods of DerivedClass1...

Method1 in the base class is abstract and can't be called.
Method1 in the derived class overrides the base class and provides a custom message: Message from the overridden Method1 in DerivedClass1

Method2 in the derived class calls base.Method2 (reuses the base class implementation)
Method2 in the base class implements common behavior and returns true/false
Method2 in the derived class accesses base class Property2: Base - Property2

Method2 in the derived class uses base class members to modify and extend functionality
*/

public abstract class BaseClass
        {
            public abstract string Property1 { get; set; }
            public virtual string Property2 { get; set; } = "Base - Property2";

            public abstract string Method1();

            public virtual bool Method2()
            {
                Console.WriteLine("Method2 in the base class implements common behavior and returns true/false");
                return true;
            }
        }

        public class DerivedClass1 : BaseClass
        {
            public override string Property1 { get; set; } = "Derived - Property1";
            public new string Property2 { get; set; } = "Derived - Property2";

            public override string Method1()
            {
                // Method1 of the base class is abstract and can't be called
                Console.WriteLine($"Method1 in the base class is abstract and can't be called.");

                // Return the base.Method1 response additional information specific to DerivedClass1
                return $"Message from the overridden Method1 in DerivedClass1";
            }

            public override bool Method2()
            {
                // Call base class method to implement common behavior
                Console.WriteLine($"\nMethod2 in the derived class calls base.Method2 (reuses the base class implementation)");
                bool baseMethod2Success = base.Method2();

                // Access base class Property2
                string baseProperty2Value = base.Property2;
                Console.WriteLine($"Method2 in the derived class accesses base class Property2: {baseProperty2Value}");

                // implement derived class logic that involves base class information
                if (baseMethod2Success && baseProperty2Value == "Base - Property2")
                {
                    Console.WriteLine("\nMethod2 in the derived class uses base class members to modify and extend functionality");
                    return true;
                }
                else
                {
                    Console.WriteLine("Method2 in the derived class can implement alternate behavior");
                }

                return false;
            }
        }
    }
    }
}
