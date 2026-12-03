enum SpaceType {
    Default,
    Initialize,
    Machine,
}

class Space : Node {
    readonly Meal? meal;
    InfoCard? card;

    readonly string? alias;
    readonly SpaceType type;

    public Space(
        string name,
        string? alias = null,
        SpaceType type = SpaceType.Default,
        InfoCard? card = null
    ) : base(name) {
        this.alias = alias;
        this.type = type;
        this.card = card;
    }

    public Space(Meal meal) : base(meal.GetName()) {
        this.meal = meal;
    }

    public SpaceType GetSpaceType() {
        return type;
    }

    public Meal? GetMeal() {
        return meal;
    }

    public bool HasMeal() {
        return meal != null;
    }

    public bool HasCard() {
        return card != null;
    }

    public InfoCard? TakeCard() {
        if (card == null) {
            return null;
        }

        InfoCard taken = card;
        card = null;
        return taken;
    }

    public void Connect(Space other) {
        other.AddEdge(alias ?? name.ToLower(), this);
    }

    public void Welcome() {
        Console.WriteLine($"Du er nu ved {name}");

        if (HasCard()) {
            Console.Write("Der er et ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("infokort");
            Console.ResetColor();
            Console.WriteLine(" her. Skriv 'saml' for at samle det op.");
        }
    }

    public void ShowExits() {
        List<string> meals = [];
        List<string> exits = [];

        foreach (var (key, node) in edges) {
            if (node is Space space && space.HasMeal()) {
                meals.Add(key);
            }
            else {
                exits.Add(key);
            }
        }

        PrintList("Måltider (brug 'spis <navn>'):", meals);
        PrintList("Valgmuligheder (brug 'gå <navn>'):", exits);
    }

    private static void PrintList(string header, List<string> items) {
        if (items.Count == 0) {
            return;
        }

        Console.WriteLine();
        Console.WriteLine(header);

        foreach (string item in items) {
            Console.WriteLine($" - {item}");
        }
    }

    public override Space? FollowEdge(string direction) {
        return base.FollowEdge(direction) as Space;
    }
}