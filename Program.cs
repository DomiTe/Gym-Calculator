using System.Diagnostics;
using code;
using System.Text.Json;
class Program
{
    static void Main(string[] args)
    {
    string[] exercise = ["Benchpress", "Overhead Press", "Deadlift", "Squats"];
    string[] maxWeights = new string[4];
    string fileName = "training_december.json"; 

    List<WeeklyPlan> fullMonthPlan = new List<WeeklyPlan>();

        for(int i = 0; i < 4; i++)
        {
            Console.WriteLine($"Input your 1RM for {exercise[i]}");
            maxWeights[i] = Console.ReadLine();
            
        }
        if (double.TryParse(maxWeights[0], out double maxBench) &&
            double.TryParse(maxWeights[1], out double maxOverhead) &&
            double.TryParse(maxWeights[2], out double maxDeadlift) &&
            double.TryParse(maxWeights[3], out double maxSquat))
        {
            WendlerCalculator calculator = new WendlerCalculator();
            Console.WriteLine($"\nYour Bench Max is: {maxBench * 0.9} kg\n");
            Console.WriteLine($"Your Overhead Press Max is: {maxOverhead * 0.9} kg\n");
            Console.WriteLine($"Your Deadlift Max is: {maxDeadlift * 0.9} kg\n");
            Console.WriteLine($"Your Squat Max is: {maxSquat * 0.9} kg\n");

            for(int week = 1; week < 4; week++)
            {
                Console.WriteLine($" ------- Week {week} ------- ");
                
                List<WorkoutSet> scheduleBench = calculator.CalculateWeight(maxBench, week);
                List<WorkoutSet> scheduleOverhead = calculator.CalculateWeight(maxOverhead, week);
                List<WorkoutSet> scheduleDeadlift = calculator.CalculateWeight(maxDeadlift, week);
                List<WorkoutSet> scheduleSquat = calculator.CalculateWeight(maxSquat, week);

                WeeklyPlan currentWeek = new WeeklyPlan();
                currentWeek.WeekNumber = week;

                Console.WriteLine("--- Benchpress --- ");
                foreach(var set in scheduleBench)
                {   
                    currentWeek.BenchSets.Add(set);       
                    Console.WriteLine(set.ToString());
                }
                
                Console.WriteLine("\n--- Overhead Press --- ");
                foreach(var set in scheduleOverhead)
                {
                    currentWeek.OverheadSets.Add(set);
                    Console.WriteLine(set.ToString());
                }

                Console.WriteLine("\n--- Deadlift --- ");
                foreach(var set in scheduleDeadlift)
                {
                    currentWeek.DeadliftSets.Add(set);
                    Console.WriteLine(set.ToString());
                }

                Console.WriteLine("\n--- Squats --- ");
                foreach(var set in scheduleSquat)
                {
                    currentWeek.SquatSets.Add(set);
                    Console.WriteLine(set.ToString());
                    
                }
                Console.WriteLine();
                fullMonthPlan.Add(currentWeek);

            }
            var options = new JsonSerializerOptions{WriteIndented = true};
            string jsonString = JsonSerializer.Serialize(fullMonthPlan, options);
            File.WriteAllText(fileName, jsonString);
        }
        else
        {
            Console.WriteLine("Please use a valid number!");
            return;
        }
    }
}