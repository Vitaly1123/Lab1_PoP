using System;

namespace ThreadSharp
{
    public class SequenceCalculator
    {
        public int ThreadId { get; private set; }
        public int Step { get; private set; }
        public int TargetDurationSeconds { get; private set; }

        public long CalculatedSum { get; private set; }
        public long ElementsUsed { get; private set; }

        private volatile bool _isStopRequested;

        public bool IsStopped => _isStopRequested;

        public SequenceCalculator(int threadId, int step, int targetDurationSeconds)
        {
            ThreadId = threadId;
            Step = step;
            TargetDurationSeconds = targetDurationSeconds;
            CalculatedSum = 0;
            ElementsUsed = 0;
            _isStopRequested = false;
        }

        public void Calculate()
        {
            long currentTerm = 0;

            while (!_isStopRequested)
            {
                CalculatedSum += Step;
                ElementsUsed++;
            }

            Console.WriteLine($"{ThreadId} - {CalculatedSum}, {ElementsUsed}");
        }

        public void RequestStop()
        {
            _isStopRequested = true;
        }
    }
}