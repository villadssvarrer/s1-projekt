class World {
    private const int MinChoices = 2;
    private const int MaxChoices = 5;

    private readonly Space entry;

    private World(Space entry) {
        this.entry = entry;
    }

    public static World? Create() {
        // Info cards
        InfoCard card1 = new("Kalorier",
            "Kalorier (kcal) er den energi, kroppen får fra mad og drikke.\n" +
            "Kvinder forbrænder ca. 1.800-2.200 kcal om dagen, mænd ca. 2.200-2.800 kcal."
        );

        InfoCard card2 = new("BMR",
            "BMR (basalstofskifte) er de kalorier, kroppen forbrænder i total hvile.\n" +
            "Det udgør ca. 60-75 % af den samlede forbrænding."
        );

        InfoCard card3 = new("BMI",
            "BMI (kropsmasseindeks) er vægt (kg) delt med højde (m) i anden.\n" +
            "Mellem 18,5-24 Normalvægt, 25-29,9: overvægt, 30+: svær overvægt.\n" +
            "BMI skelner ikke mellem kroppens sammensætning."
        );

        InfoCard card4 = new("Risiko",
            "Cirka 80% af dem som udvikler type 2 diabetes ses en direkte sammenhæng med overvægt.\n" +
            "Når man er overvægtige er der dobbelt så stor sandsynlighed for at få blodprop.\n" +
            "Overvægt øger risikoen for at udvikle mindst 15 kræftformer."
        );

        // Spaces
        Space start = new("Starten af verden", "start");
        Space registration = new("Registrering", "registrer", SpaceType.Initialize);
        Space kitchen = new("Køkkenet", "køkken", card: card1);
        Space breakfast = new("Morgenmad", "morgenmad", card: card2);
        Space lunch = new("Frokost", "frokost");
        Space pause = new("Pause", "pause", card: card3);
        Space dinner = new("Aftensmad", "aftensmad", card: card4);
        Space machine = new("Maskine", "maskine", SpaceType.Machine);

        registration.Connect(start);
        kitchen.Connect(registration);
        breakfast.Connect(kitchen);
        dinner.Connect(pause);

        if (!AddMealRooms("meals/breakfast.json", breakfast, lunch)) {
            return null;
        }

        if (!AddMealRooms("meals/lunch.json", lunch, pause)) {
            return null;
        }

        if (!AddMealRooms("meals/dinner.json", dinner, machine)) {
            return null;
        }

        return new World(start);
    }

    private static bool AddMealRooms(string path, Space from, Space to) {
        int count = Random.Shared.Next(MinChoices, MaxChoices + 1);
        List<Meal> meals = new MealPool(path).GetRandom(count);

        if (meals.Count < MinChoices) {
            return false;
        }

        foreach (Meal meal in meals) {
            Space room = new(meal);
            room.Connect(from);
            to.Connect(room);
        }

        return true;
    }

    public Space GetEntry() {
        return entry;
    }
}