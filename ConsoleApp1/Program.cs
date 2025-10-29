//class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("Hello, World!");
//        Console.WriteLine("Hello, Africa");
//        Console.WriteLine("\t neyanziza");

//        Console.ReadKey();

//    }
//}


//VARIABLES

// variables steps
// 1. Declaration
// 2. Initialization

//class Program
//{
//    public static void Main(string[] args)
//    {
//        int x; // declaration
//        x = 234;// initialization
//        int y = 34443; // both

//        int z = x + y;
//        Console.WriteLine(z);
//        Console.WriteLine("Your current dollars are " + z);

//        Console.ReadKey();

//    }
//}

// double, bool, char(single character in single quotes), String


// CONSTANTS
// Immutable values that dont change for the life of the program
// we use the const keyword

// Type casting = Converting a value to a different datatype

//class Program
//{
//    public static void Main(string[] args)
//    {
//        double a = 3.145;
//        int b = Convert.ToInt32(a);
//        Console.WriteLine(b);
//        Console.WriteLine(a.GetType());

//        Console.ReadKey();

//    }
//} 


// ACCEPTING THE USER INPUT
class Program
{
     static void Main(string[] args)
    {
        Console.WriteLine("\nEnter your name please?");
        string name = Console.ReadLine();

        Console.WriteLine("\nEnter your age too?");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Hello " + name +", you are "+ age +" years old");


        Console.ReadKey();

    }
}