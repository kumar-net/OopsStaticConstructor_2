namespace OopsStaticConstructor_2
{
    internal class Program
    {
        static void Main(string[] args)
        {//when we start the program the execution starts from main method and it it will check the values inside the main method 
            //if we want create an object it will load the class first and in that class laso it give first priority to static constructor
            Console.WriteLine("constuctor program is running");
            myclass mc1 = new myclass(10);
            mc1.displaydata();
            myclass mc2 = new myclass(10);
            mc2.displaydata();
            Console.ReadLine();
        }
    }
}
