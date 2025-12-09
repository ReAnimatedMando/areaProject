namespace areaProject;

class Program
{

    public static double CircleArea(double radius) // create method to calculate area of a circle, use a parameter of radius of the type double
    {
        Console.WriteLine("Enter the radius of the circle:"); // Write a message to the user
        string circleRadius = Console.ReadLine(); // enable user input
        int value = int.Parse(circleRadius); // convert user string to int
        double circleArea = Math.PI * value * value; // assign the logic to a variable to hold the area
        return circleArea; // Return the result of logic
    }

    public static double TriangleArea(double baseLength, double height) // create method to calculate area of a triangle, use parameters
    {
        Console.WriteLine("Enter the length of the base triangle:"); // message to the user
        string lengthValue = Console.ReadLine(); // enable user input for base length
        int value1 = int.Parse(lengthValue); // convert user string to int
        Console.WriteLine("Enter the height of the triangle:"); // message to the user
        string heightValue = Console.ReadLine(); // enable user input for triangle height
        int value2 = int.Parse(heightValue); // convert user string to int
        double triangleArea = value1 * value2 / 2; // store result of the formula in a variable
        return triangleArea; // return variable result
    }

    public static double RectangleArea(double length, double width) // create method to find the area of a rectangle using parameters of length and width
    {
        Console.WriteLine("Enter the length of the rectangle:"); // message to the user
        string lengthValue = Console.ReadLine(); // enable user input for rectangle length
        int recLength = int.Parse(lengthValue); // convert user string to int
        Console.WriteLine("Enter the width of the rectangle:"); // message to the user
        string widthValue = Console.ReadLine(); // enable user input for rectangle width
        int recWidth = int.Parse(widthValue); // convert user string to int
        double rectangleArea = recLength * recWidth; // store result of formula in a variable
        return rectangleArea; // return the result
    }

    public static double SquareArea(double side) // create a method to find the area of a square using a parameter of side
    {
        Console.WriteLine("Enter the length of the side of the square:"); // message to the user
        string squareSide = Console.ReadLine(); // enable user input for square side 
        int userInput = int.Parse(squareSide); // convert user string to int
        double squareArea = userInput * userInput; // store logic in a variable
        return squareArea; // return result
    }
    
    static void Main(string[] args)
    {
        Console.WriteLine(CircleArea(0)); // call the method 
        Console.WriteLine(TriangleArea(10, 6)); // call the method
        Console.WriteLine(RectangleArea(7, 5)); // call the method
        Console.WriteLine(SquareArea(0)); // call the method
    }
}