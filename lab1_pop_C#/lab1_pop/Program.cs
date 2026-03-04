using System;
using System.Numerics;
using System.Threading;

namespace threaddemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть крок для зростання послідовності (ціле число):");
            string stepInput = Console.ReadLine();

            if (!int.TryParse(stepInput, out int step))
            {
                Console.WriteLine("Помилка вводу. Буде використано крок за замовчуванням: 1");
                step = 1;
            }

            Console.WriteLine("Введіть через пробіл секунди існування для кожного потоку:");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input)) return;

            string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            int idCounter = 1;
            foreach (string part in parts)
            {
                if (int.TryParse(part, out int seconds))
                {
                    ThreadDemoProcess process = new ThreadDemoProcess(idCounter, seconds, step);
                    process.Start();
                    idCounter++;
                }
            }
        }
    }

    class ThreadDemoProcess
    {
        private int id;
        private int seconds;
        private int step;
        private volatile bool canStop = false;

        public ThreadDemoProcess(int id, int seconds, int step)
        {
            this.id = id;
            this.seconds = seconds;
            this.step = step;
        }

        public void Start()
        {
            (new Thread(Calculator)).Start();
            (new Thread(Stoper)).Start();
        }

        void Calculator()
        {
            BigInteger sum = 0;
            long count = 0;

            do
            {
                sum += step;
                count++;
            } while (!canStop);

            Console.WriteLine($"[Потік {id}] - Знайдена сума: [{sum}], Кількість використаних елементів: [{count}]");
        }

        public void Stoper()
        {
            Thread.Sleep(seconds * 1000);
            canStop = true;
        }
    }
}