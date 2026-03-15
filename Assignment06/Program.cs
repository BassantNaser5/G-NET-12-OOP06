using Assignment06.Classes;



namespace Assignment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region part01
            #region Q1
            //Abstraction: is the process of exposing only what the user needs and hiding how it is implemented.
            //Abstraction focus on hiding implementation but Encapsulation focus on hiding data and protect it
            //Example:hiding the information about the customer is Encapsulation(useing privete vars) but hiding how to get his product is Abstraction (using abstract classes and interfaces)
            #endregion
            #region Q2 
            //1-classes may have implemented method but interfaces has only abstract ones
            //2-classes have a variables but there is not fount in interfaces
            //3-A class can have one parent class but have many interfaces
            //4-interfaces can not have instractors
            //-->can use classes when we have a relation between 2 classes
            //-->can use interfaces when we have one method with different implementation

            #endregion
            #region Q3
            //a) Can you write: Appliance a = new Appliance("LG"); ? Why or why not? -> no,becouse there is an abstract class and inherete in more than one class with different implementation methods

            //b) What is the difference between the three methods: PowerConsumption(), Status(), and Label()? Why did the designer make each one abstract, virtual, or concrete?
            // PowerConsumption() : is abstract becouse evry child class has his own vertion of this methood and we do not need an intial value
            //Status() : vertual becouse its have a value and some times we need to exchange the status
            //Label() : we have rules for every class but it dependes on there own data

            //c) If you call Status() on a Toaster object, what will it return? Why?
            // BrandName - PowerConsumption W ,becouse status is not virtual 
            #endregion
            #region Q4
            //a) What is a partial class? Why would a developer split Calculator into two files?
            //A partial class is a class whose definition is divided across multiple files using the partial keyword. The compiler combines all parts into one class during compilation. Developers use partial classes to organize large classes, allow team collaboration, and separate auto-generated code from manually written code.

            //b) What is a partial method? What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            //A partial method is a method that is declared in one part of a partial class and optionally implemented in another part of the same partial class.
            //If the OnCalculated() implementation in Calculator.Logging.cs is deleted the program will compile successfuly but will skip  OnCalculated()

            //c) What is an extension method? What are the three rules for writing one?
            //An Extension Method is a method that allows you to add new functionality to an existing class without modifying the original class.
            //class must be static ,method must be static , write this before the parameter

            //d) Log: result = 20
            //   $20.00


            #endregion

            #endregion

            #region Part02

            Cinema cinema = new Cinema("NewCinema");
            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception",100, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

            t1.Booked();
            t2.Booked();
            t3.Booked();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintTikets();

            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");

            Ticket[] arr = { t1, t2, t3 };

            foreach (Ticket t in arr)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice()}");
            }

            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine(t2.GenerateReceipt());

            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {arr.TotalRevenue()}");

            cinema.CloseCinema();
            #endregion
        }
    }
}
