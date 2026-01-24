

using System;
class Program
{
    static void Main()
      
    {

        // STEP 1: Determine the radius of each of the planets of the solar system (in kilometres) and declare a variable for each using an appropriate real number type

        double mercuryRadius = 2439.7;
        double venusRadius = 6051.8;
        double earthRadius = 6371.0;
        double marsRadius = 3389.5;
        double jupiterRadius = 69911.0;
        double saturnRadius = 58232.0;
        double uranusRadius = 25362.0;
        double neptuneRadius = 24622.0;


        // STEP 2: For each of the above variables, declare a new variable to hold the surface area using an appropriate real number type

        double mercuryArea, venusArea, earthArea, marsArea;
        double jupiterArea, saturnArea, uranusArea, neptuneArea;


        /* STEP 3: Set each of the above variables declared in STEP 2 to the surface area using an expression
        * (Hint: The formula for the surface area of a sphere is A=4πr2 (use Math.PI instead of π)
        */

        mercuryArea = 4 * Math.PI * mercuryRadius * mercuryRadius;
        venusArea = 4 * Math.PI * venusRadius * venusRadius;
        earthArea = 4 * Math.PI * earthRadius * earthRadius;
        marsArea = 4 * Math.PI * marsRadius * marsRadius;
        jupiterArea = 4 * Math.PI * jupiterRadius * jupiterRadius;
        saturnArea = 4 * Math.PI * saturnRadius * saturnRadius;
        uranusArea = 4 * Math.PI * uranusRadius * uranusRadius;
        neptuneArea = 4 * Math.PI * neptuneRadius * neptuneRadius;


        // STEP 4: Output a friendly sentence to the console stating the surface area of each of the planets using Console.Write()
        Console.WriteLine("The surface area of Mercury is"  +    mercuryArea +      "square kilometres.");
        Console.WriteLine("The surface area of Venus is"  +      venusArea +        "square kilometres.");
        Console.WriteLine("The surface area of Earth is"  +      earthArea +         "square kilometres.");
        Console.WriteLine("The surface area of Mars is "  +      marsArea +         "square kilometres.");
        Console.WriteLine("The surface area of Jupiter is  " +   jupiterArea +        "square kilometres.");
        Console.WriteLine("The surface area of Saturn is "  +    saturnArea +        "square kilometres.");
        Console.WriteLine("The surface area of Uranus is "  +    uranusArea +        "square kilometres.");
        Console.WriteLine("The surface area of Neptune is "  +   neptuneArea +        "square kilometres.");
        Console.ReadLine();
    }

}