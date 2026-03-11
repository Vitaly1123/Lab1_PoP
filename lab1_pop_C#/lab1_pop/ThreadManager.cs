using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using ThreadSharp;

namespace ThreadSharp
{
    public class ThreadManager
    {
        private readonly List<SequenceCalculator> _calculators;
        private readonly int _sequenceStep;
        private readonly int[] _threadDurations;

        public ThreadManager(int sequenceStep, int[] threadDurations)
        {
            _sequenceStep = sequenceStep;
            _threadDurations = threadDurations;
            _calculators = new List<SequenceCalculator>();
        }

        public void StartProcessing()
        {
            Console.WriteLine("\nПотоки запущено. Очікування результатів...\n");

            for (int i = 0; i < _threadDurations.Length; i++)
            {
                var calculator = new SequenceCalculator(i + 1, _sequenceStep, _threadDurations[i]);
                _calculators.Add(calculator);

                Thread workerThread = new Thread(calculator.Calculate);
                workerThread.Start();
            }

            Thread managerThread = new Thread(ManageThreadLifecycles);
            managerThread.Start();

            managerThread.Join();
        }

        private void ManageThreadLifecycles()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            int stoppedThreadsCount = 0;
            int totalThreads = _calculators.Count;

            while (stoppedThreadsCount < totalThreads)
            {
                foreach (var calculator in _calculators)
                {
                    if (!calculator.IsStopped && stopwatch.Elapsed.TotalSeconds >= calculator.TargetDurationSeconds)
                    {
                        calculator.RequestStop();
                        stoppedThreadsCount++;
                    }
                }

                Thread.Sleep(50);
            }

            stopwatch.Stop();
        }
    }
}