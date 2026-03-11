import java.util.Scanner;

public class Main {
    public static void main() {
        Scanner scanner = new Scanner(System.in);

        System.out.print("Введіть тривалість життя кожного потоку в секундах, розділивши їх пробілами: ");
        String input = scanner.nextLine();

        String[] timeStrings = input.trim().split("\\s+");
        int[] threadDurations = new int[timeStrings.length];

        for (int i = 0; i < timeStrings.length; i++) {
            try {
                threadDurations[i] = Integer.parseInt(timeStrings[i]);
            } catch (NumberFormatException e) {
                System.out.printf("Invalid input detected: '%s'. Defaulting to 1 second.%n", timeStrings[i]);
                threadDurations[i] = 1;
            }
        }

        System.out.print("Введіть крок для числової послідовності: ");
        int sequenceStep;
        
        try {
            sequenceStep = Integer.parseInt(scanner.nextLine());
        } catch (NumberFormatException e) {
            System.out.println("[Warning] Invalid step input. Defaulting to 1.");
            sequenceStep = 1;
        }

        ThreadManager manager = new ThreadManager(sequenceStep, threadDurations);
        manager.startProcessing();

        System.out.println("\nВсі потоки завершили свої завдання.");
        scanner.close();
    }
}