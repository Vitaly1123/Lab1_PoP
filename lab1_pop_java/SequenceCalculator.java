public class SequenceCalculator {
    private final int threadId;
    private final int step;
    private final int targetDurationSeconds;

    private long calculatedSum;
    private long elementsUsed;

    private volatile boolean isStopRequested;

    public SequenceCalculator(int threadId, int step, int targetDurationSeconds) {
        this.threadId = threadId;
        this.step = step;
        this.targetDurationSeconds = targetDurationSeconds;
        this.calculatedSum = 0;
        this.elementsUsed = 0;
        this.isStopRequested = false;
    }

    public void calculate() {

        while (!isStopRequested) {
            calculatedSum += step;
            elementsUsed++;
        }

        System.out.println(threadId + " - " + calculatedSum + ", " + elementsUsed);
    }

    public void requestStop() {
        isStopRequested = true;
    }

    public boolean isStopped() {
        return isStopRequested;
    }

    public int getTargetDurationSeconds() {
        return targetDurationSeconds;
    }
}