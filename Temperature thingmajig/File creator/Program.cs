using System;
using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
using System.Xml;

namespace Tempcomp
{
    /*class Program
    {
        enum Type
        {
            C,
            K,
            F
        }

        static void Main(string[] args) 
        {
            while (true)
            {
                Console.WriteLine("Provide temperature value");
                string inputTemp = Console.ReadLine();
                if (double.TryParse(inputTemp, out double Temp))
                {
                    
                }
                    else
                        {
                            Console.WriteLine("The number provided is not a number.");
                    continue;
                        }

                            Console.WriteLine("is it Celsius (C), kelvin (K) or Farenheit (F)?");
                string inputType = Console.ReadLine();
                if (Enum.TryParse(typeof(Type), inputType, true, out var realType))
                {
                    Console.WriteLine("your scale type is: " + realType);
                }
                else
                {
                    Console.WriteLine("The temperature type is inappropiate.");
                    continue;
                }
                    Console.WriteLine("Which scale would you like to convert to");

                string inputConvType = Console.ReadLine();
                if (Enum.TryParse(typeof(Type), inputConvType, true, out var realConvType))
                {
                    Console.WriteLine("selected conversion type is: " + realConvType);
                    Console.WriteLine("You're converting " + realType + " to " + realConvType);
                }
                else
                {
                    Console.WriteLine("The scale is inappropiate");
                    continue;
                }
                string rCT = Convert.ToString(realConvType);
                string rT = Convert.ToString(realType);
                if (rT == rCT)
                {
                    Console.WriteLine("The number is already converted.");
                }
                else
                {
                    switch (rT)
                    {
                        case ("C"):
                            if (rCT == "K")
                            {
                                Console.WriteLine("Conversion result: " + (Temp + 273.15) + " Kelvin");
                                break;
                            }
                            if (rCT == "F")
                            {
                                Console.WriteLine("Conversion result: " + (((Temp * 9)/5)+32) + " Farenheit");
                                break;
                            }
                            break;
                        case ("K"):
                            if (rCT == "C")
                            {
                                Console.WriteLine("Conversion result: " + (Temp - 273.15) + " Celsius");
                                break;
                            }
                            if (rCT == "F")
                            {
                                Console.WriteLine("Conversion result: " + ((((Temp - 273.15) * 9) / 5) + 32) + " Farenheit");
                                break;
                            }
                            break;
                        case ("F"):
                            if (rCT == "C")
                            {
                                Console.WriteLine("Conversion result: " + (((Temp - 32) * 5) / 9) + " Celsius");
                                break;
                            }
                            if (rCT == "K")
                            {
                                Console.WriteLine("Conversion result: " + ((((Temp - 32) * 5) / 9) - 273) + " Kelvin");
                                break;
                            }
                            break;

                    }

                }
                    

            }
        }
    }*/

    class Converter
    {
        public static double TempConvC(double tempInitial, string convUnit)
        {
            if (convUnit == "K")
            {
                return tempInitial + 273.15;
            }
            else
            {
                return ((tempInitial * 9) / 5) + 32;
            }
        }
        public static double TempConvF(double tempInitial, string convUnit)
        {
            if (convUnit == "K")
            {
                return tempInitial + 457.87;
            }
            else
            {
                return (((tempInitial - 32) * 5) / 9);
            }
        }
        public static double TempConvK(double tempInitial, string convUnit)
        {
            if (convUnit == "C")
            {
                return tempInitial - 273.15;
            }
            else
            {
                return tempInitial - 457.87; 
            }
        }


        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Input temperature value");
                string tempPreCon = Console.ReadLine();
                if (!double.TryParse(tempPreCon, out double tempInitial))
                {
                    Console.WriteLine("no");
                    continue;
                }
                Console.WriteLine("Input temperature Unit");
                string initialUnit = Console.ReadLine();

                if (initialUnit != "C" && initialUnit != "K" && initialUnit != "F")
                {
                    Console.WriteLine("NO");
                    continue;
                }

                Console.WriteLine("Input conversion Unit");
                string convUnit = Console.ReadLine();
                if (convUnit != "C" && convUnit != "K" && convUnit != "F")
                {
                    Console.WriteLine("NO");
                    continue;
                }
                else if (convUnit == initialUnit)
                {
                    Console.WriteLine($"Temperature already converted its {tempInitial} degrees {initialUnit}");
                    break;
                }
                double tempFinal = 0;
                switch (initialUnit)
                {
                    case "C":
                        tempFinal = TempConvC(tempInitial, convUnit);
                        break;
                    case "F":
                        tempFinal = TempConvF(tempInitial, convUnit);
                        break;
                    case "K":
                        tempFinal =TempConvK(tempInitial, convUnit);
                        break;
                }
                Console.WriteLine($"Temperature from {initialUnit} to {convUnit} is {tempFinal} degrees {convUnit}");
                break;




            }
        }


    }


































}