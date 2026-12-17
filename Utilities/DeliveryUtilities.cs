using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05.Utilities
{
   
        internal static class DeliveryUtilities
        {
            public static void PrintSeparator()
            {
                PrintSeparator('=');
            }
            public static void PrintSeparator(char symbol)
            {
                Console.WriteLine(new string(symbol, 42));
            }
            public static void PrintSystemTitle()
            {
                PrintSeparator();
                Console.WriteLine("Smart Delivery Management System");
                PrintSeparator();
            }
        }
    }


