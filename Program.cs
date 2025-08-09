using System;
using System.Collections.Generic

namespace Student_Quiz_Ranker;

public static class Program
{
    public static void Main()
    {

        List<string> names = new List<string>();
        List<int> scores = new List<int>();

        Console.WriteLine("Enter 10 student names and their quiz scores:");

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Enter name of student #{i + 1}: ");
            names.Add(Console.ReadLine());

            int score;
            while (true)
            {
                Console.Write($"Enter score for {names[i]}: ");
                if (int.TryParse(Console.ReadLine(), out score) && score >= 0)
                {
                    scores.Add(score);
                    break;
                }
                Console.WriteLine("Invalid score. Please enter a non-negative integer.");
            }
        }

        // Sort both lists based on scores in descending order
        for (int i = 0; i < scores.Count - 1; i++)
        {
            for (int j = i + 1; j < scores.Count; j++)
            {
                if (scores[j] > scores[i]) // swap if score[j] is higher
                {
                    // swap scores
                    int tempScore = scores[i];
                    scores[i] = scores[j];
                    scores[j] = tempScore;

                    // swap names in sync
                    string tempName = names[i];
                    names[i] = names[j];
                    names[j] = tempName;
                }
            }
        }

        Console.WriteLine("\nTop 3 Performers:");
        for (int i = 0; i < 3 && i < names.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {names[i]} - {scores[i]}");
        }
    }
}