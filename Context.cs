class Context {
    Space current;
    Human? human;
    bool running = true;

    public Context(Space entry) {
        current = entry;
    }

    public Space GetCurrent() {
        return current;
    }

    public void Transition(string direction) {
        Space? next = current.FollowEdge(direction);

        if (next == null) {
            Console.WriteLine($"Ukendt retning: '{direction}'.");
            return;
        }

        if (next.HasMeal()) {
            Console.WriteLine($"Du kan ikke gå til '{direction}', brug 'spis {direction}' i stedet.");
            return;
        }

        current = next;
        current.Welcome();

        if (current.GetSpaceType() == SpaceType.Initialize && human == null) {
            InitializeHuman();
        }

        PickupMeal(current);

        if (current.GetSpaceType() == SpaceType.Machine) {
            if (human != null) {
                Machine.PrintResults(human);
            }
            
            Stop();
        }
        else {
            current.ShowExits();
        }
    }

    private void PickupMeal(Space current) {
        if (human == null || !current.HasMeal()) {
            return;
        }

        Meal? meal = current.GetMeal();

        if (meal == null) {
            return;
        }

        string MealName = meal.GetName();

        Console.WriteLine($"Du valgte {MealName}");

        string ErrorString = "Du skal indtaste et positivt heltal, prøv igen.";

        while (true) {
            Console.Write("Hvor mange gram vil du spise? ");

            if (!int.TryParse(Console.ReadLine(), out int Grams) || Grams <= 0) {
                Console.WriteLine(ErrorString);
                continue;
            }

            Console.Write("Hvor mange kalorier tror du der er i måltidet? ");
            
            if (!int.TryParse(Console.ReadLine(), out int CalorieGuess) || CalorieGuess <= 0) {
                Console.WriteLine(ErrorString);
                continue;
            }

            meal.AddMealSize(Grams);
            meal.AddCalorieGuess(CalorieGuess);
            human.inventory.AddMeal(meal);
            break;
        }

        Console.WriteLine($"Tilføjede {MealName} til inventar");
    }

    private static uint ReadUint(string prompt) {
        while (true) {
            Console.Write(prompt);

            if (uint.TryParse(Console.ReadLine() ?? "", out uint value) && value > 0) {
                return value;
            }

            Console.WriteLine("Du skal indtaste et positivt heltal, prøv igen.");
        }
    }

    private void InitializeHuman() {
        Console.WriteLine();
        Console.WriteLine("Besvar venligst nogle spørgsmål.");
        Console.WriteLine();

        uint Age = ReadUint("Alder: ");
        uint Height = ReadUint("Højde (cm): ");
        uint Weight = ReadUint("Vægt (kg): ");

        Console.Write("Mand? (j/n): ");
        string Answer = Console.ReadLine() ?? "";
        bool IsMale = Answer.Equals("j", StringComparison.OrdinalIgnoreCase);

        human = new Human(Age, Height, Weight, IsMale);

        double Bmi = human.GetBmi();

        Console.WriteLine($"BMI: {Bmi:F1} - {Human.InterpretBmi(Bmi)}"); // F = fixed-point, 1 = decimal places
        Console.WriteLine();

        Console.WriteLine("Nu skal du forsøge at spise som du ville gøre i løbet af en almindelig dag.");
        Console.WriteLine("Saml infokort op undervejs for at lære mere!");

        if (Human.IsOverweight(Bmi)) {
            Console.WriteLine("Du er overvægtig, vi anbefaler at holde dig under dit daglige kalorieindtag.");
        }
    }

    public void Stop() {
        running = false;
    }

    public bool IsActive() {
        return running;
    }

    public void ShowFood() {
        if (human == null || !human.PrintMeals()) {
            Console.WriteLine("Du har ikke spist endnu");
        }
    }

    public void ShowCards() {
        if (human == null || !human.PrintCards()) {
            Console.WriteLine("Du har endnu ikke samlet et informationskort op");
        }
    }

    public void ShowProfile() {
        if (human == null) {
            Console.WriteLine("Du skal først oprette din profil.");
            return;
        }
    
        human.PrintProfile();
    }

    public void PickupCard() {
        if (human == null) {
            Console.WriteLine("Du skal først oprette din profil.");
            return;
        }

        InfoCard? card = current.TakeCard();

        if (card == null) {
            Console.WriteLine("Der er ingen infokort i dette rum.");
            return;
        }

        human.inventory.AddCard(card);
        Console.WriteLine($"Du har samlet infokortet op: {card.GetTitle()}. Skriv 'infokort' for at læse det.");
    }

    public void EatMeal(string? MealName) {
        if (human == null) {
            Console.WriteLine("Du skal først oprette din profil.");
            return;
        }

        if (MealName == null) {
            Console.WriteLine("Angiv hvad du vil spise, f.eks. 'spis croissant'.");
            return;
        }

        Space? space = current.FollowEdge(MealName);

        if (space == null || !space.HasMeal()) {
            Console.WriteLine($"Der er intet måltid ved navn '{MealName}' her.");
            return;
        }

        PickupMeal(space);
        current = space;
        current.ShowExits();
    }
}