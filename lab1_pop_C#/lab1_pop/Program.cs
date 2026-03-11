using System;

namespace ThreadSharp
{
    class Entry
    {
        static void Main()
        {
            Console.Write("Введіть тривалість життя кожного потоку в секундах, розділивши їх пробілами: ");
            string input = Console.ReadLine();

            string[] timeStrings = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int[] threadDurations = new int[timeStrings.Length];

            for (int i = 0; i < timeStrings.Length; i++)
            {
                if (!int.TryParse(timeStrings[i], out threadDurations[i]))
                {
                    Console.WriteLine($"Виявлено недійсний вхідний параметр: '{timeStrings[i]}'.");
                    threadDurations[i] = 1;
                }
            }

            Console.Write("Введіть крок для числової послідовності: ");
            int sequenceStep;

            if (!int.TryParse(Console.ReadLine(), out sequenceStep))
            {
                Console.WriteLine("Неправильний введений крок.");
                sequenceStep = 1;
            }

            ThreadManager manager = new ThreadManager(sequenceStep, threadDurations);
            manager.StartProcessing();
             
            Console.WriteLine("\nВсі потоки завершили свої завдання. Натисніть будь-яку клавішу, щоб вийти.");
            Console.ReadKey();
        }
    }
}