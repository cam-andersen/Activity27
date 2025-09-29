internal class Program
{
    public static void Main(string[] args)
    {
        //Three elements in the coordinates
        double[] dest1 = [3, 7, 9], dest2 = [3, 4, 5];
        // Robot tool destinations

        Console.WriteLine($"Robot tool will move {Distance(dest1):F2} m");

        Console.WriteLine($"Robot tool will move {Distance(dest2):F2} m");
    }

    //We place the Distance function outside of the Main()
    static double Distance(double[] coordinate)
    {
        //We have to change the input in the function to a coordinate
        return Math.Sqrt(Math.Pow(coordinate[0], 2) + Math.Pow(coordinate[1], 2) + Math.Pow(coordinate[2], 2));
    }

    //The argument is the coordinate
    static void CalculateDistanceInformUser(double[] coordinate)

    {

    }

}

