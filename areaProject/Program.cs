namespace areaProject;

class Program
{

    public static double CircleArea(double radius) // create method to calculate area of a circle, use a parameter of radius of the type double
    {
        Console.WriteLine("Enter the radius of the circle"); // Write a message to the user
        string circleRadius = Console.ReadLine(); // enable user input
        int value = int.Parse(circleRadius); // convert user string to int
        double circleArea = Math.PI * value * value; // assign the logic to a variable to hold the area
        return circleArea; // Return the result of logic
    }
    
    
    
    static void Main(string[] args)
    {
        Console.WriteLine(CircleArea(0)); // call the method 
    }
}