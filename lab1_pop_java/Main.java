import java.math.BigInteger;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);

        System.out.println("Введіть крок для зростання послідовності (ціле число):");
        int step = 1;
        try {
            step = Integer.parseInt(scanner.nextLine().trim());
        } catch (NumberFormatException e) {
            System.out.println("Помилка вводу. Буде використано крок за замовчуванням: 1");
        }

        System.out.println("Введіть через пробіл секунди існування для кожного потоку:");
        String input = scanner.nextLine().trim();

        if (input.isEmpty()) {
            System.out.println("Ви не ввели значення.");
            scanner.close();
            return;
        }

        String[] parts = input.split("\\s+");
        int idCounter = 1;

        for (String part : parts) {
            try {
                int seconds = Integer.parseInt(part);
                
                ThreadDemoProcess process = new ThreadDemoProcess(idCounter, seconds, step);
                process.start();
                
                idCounter++;
            } catch (NumberFormatException e) {
                System.out.println("Пропущено некоректне значення: " + part);
            }
        }
        
        scanner.close();
    }
}

class ThreadDemoProcess {
    private final int id;
    private final int seconds;
    private final int step;
    private volatile boolean canStop = false;

    public ThreadDemoProcess(int id, int seconds, int step) {
        this.id = id;
        this.seconds = seconds;
        this.step = step;
    }

    public void start() {
        new Thread(this::calculator).start();
        new Thread(this::stoper).start();
    }

    private void calculator() {
        BigInteger sum = BigInteger.ZERO;
        long count = 0;
        long current = 0;

        do {
            sum = sum.add(BigInteger.valueOf(step));
            count++;
        } while (!canStop);

        System.out.printf("[Потік %d] - Знайдена сума: [%s], Кількість використаних елементів: [%d]%n", 
                          id, sum.toString(), count);
    }

    private void stoper() {
        try {
            Thread.sleep(seconds * 1000L);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
        canStop = true;
    }
}