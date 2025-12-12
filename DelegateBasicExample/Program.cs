using System;
using System.IO;

namespace DelegateBasicExample
{
    delegate void LogDel(string text);
    class Program
    {

        static void Main(string[] args)
        {

            Log obj = new Log();


            LogDel logDel1 = new LogDel(obj.LogTextToScreen);
            LogDel logDel2 = new LogDel(obj.LogTextToFile);

            LogDel multi_cast_LogDel = logDel1 + logDel2;

            Console.WriteLine("Enter your name: ");

            var name = Console.ReadLine();

            logDel1(name);
            logDel2(name);
            multi_cast_LogDel(name);
            LogText(multi_cast_LogDel, name);
            LogText(logDel1, name);


            Console.ReadKey();

        }

        static void LogText(LogDel LogDel,string text)
        {
            LogDel(text);
        }

    }

    public class Log
    {
         public void LogTextToScreen(string text)
        {
            Console.WriteLine(text);
        }

         public void LogTextToFile(string text)
        {
            StreamWriter writer = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log.txt"), true);
            try
            {
                writer.WriteLine($"{DateTime.Now}:{text}");
            }
            finally
            {
                if (writer != null)
                    writer.Dispose();
            }

        }




    }



}