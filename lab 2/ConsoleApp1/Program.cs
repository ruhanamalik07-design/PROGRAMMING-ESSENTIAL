


using System;
public class Program
{
    public static void Main()
    {
        // Lab 2 - COMP 1030 Programming Fundamentals

        /* STEP 1: Create string variables for each of the following:
        a) Todays weather conditions (i.e. "cloudy", "sunny", "partly-cloudy", "rainy")
        b) Possibility of precipitation (i.e. "40%" or "60%" or whatever)
        c) Wind conditions (i.e. "30 km/h with gusts to 50 km/h")
        d) Daily high temperature (i.e. "18°C")
        e) Daily low temperature (i.e. "7°C")
        f) UV index (i.e. "4 or moderate", "7 or high", or whatever);
        */
        string weatherCondition = "partly cloud";
        string precipitation = "40%";
        string windConditions = "30 km/h with gusts to 50 km/h";
        string dailyHighTemp = "18°C";
        string dailyLowTemp = "7°C";
        string UVIndex = "4 (moderate)"; 

        // STEP 2: Create another string variable that assembles all of the above variables that describes today's weather, using String interpolation or simple concatenation.

        string todayWeather = $"Today's weather is {weatherCondition} with a {precipitation} chance of rain. "+
                                $"Winds are {windConditions}. The high temperature is {dailyHighTemp} "+ 
                                $"and the low temperature is {dailyLowTemp}." +
                                 $" UV index is { UVIndex}.";
        // STEP 3: Output the sentence created in STEP 2 to the console with Console.WriteLine().
        Console.WriteLine(todayWeather);
    }
}