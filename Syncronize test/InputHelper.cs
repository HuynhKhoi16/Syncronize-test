using System;
using System.Collections.Generic;
using System.Text;

namespace Syncronize_test
{
    public class InputHelper
    {
        public static string GetString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string val = Console.ReadLine();
                if (!string.IsNullOrEmpty(val)) return val;
                Console.WriteLine("The input cannot be null or empty");
            }
        }
    }
}
