public abstract class Machine {
    public static void PrintResults(Human human) {
        uint calorieNeed = human.GetCalorieNeed();
        List<Meal> meals = human.inventory.GetMeals();

        int TotalCalories = 0;
        int TotalPoints = 0;
        int maxPossiblePoints = meals.Count * Meal.MaxPoints;

        Console.WriteLine();
        Console.WriteLine("[Resultater]");

        foreach (Meal meal in meals) {
            int calories = meal.TotalCalories();
            int points = meal.CalculatePoints();

            TotalCalories += calories;
            TotalPoints += points;

            string name = meal.GetName();
            Console.WriteLine($"{name}: {calories} kcal (dit gæt: {meal.GetCalorieGuess()}) | {points}/{Meal.MaxPoints} point");
        }

        Console.WriteLine();
        Console.WriteLine($"Samlet indtag: {TotalCalories} kcal");
        Console.WriteLine($"Dagligt behov: {calorieNeed} kcal");
        Console.WriteLine($"BMR: {(int)(calorieNeed/1.375)} kcal");

        int difference = (int)calorieNeed - TotalCalories;

        if (difference > 0) {
            Console.WriteLine($"Du er {difference} kcal under dit daglige behov.");
        }
        else if (difference < 0) {
            Console.WriteLine($"Du er {Math.Abs(difference)} kcal over dit daglige behov.");
        }
        else {
            Console.WriteLine("Du er præcis på dit daglige behov.");
        }

        Console.WriteLine();
        Console.WriteLine($"Samlet point: {TotalPoints}/{maxPossiblePoints}");

        Console.WriteLine();

        human.PrintProfile();

        Console.WriteLine();

        human.PrintCards();
    }
}