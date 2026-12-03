class Game {
    private static void DisplayHelpCommand() {
        var commands = new (string cmd, string desc)[] {
            ("gå", "Gå til et rum, f.eks. 'gå morgenmad'"),
            ("spis", "Spis et måltid, f.eks. 'spis croissant'"),
            ("saml", "Saml infokort op"),
            ("mad", "Vis spist mad"),
            ("infokort", "Vis opsamlede infokort."),
            ("information", "Vis din profil"),
            ("hjælp", "Vis alle kommandoer"),
            ("afslut", "Afslutter programmet"),
        };

        Console.WriteLine();
        Console.WriteLine("[Kommandoer]");

        foreach (var (cmd, desc) in commands) {
            Console.WriteLine($"{cmd}: {desc}");
        }

        Console.WriteLine();
    }

    private static void Main(string[] args) {
        // enable danish character support (ø, æ, å)
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        World? world = World.Create();

        if (world is null) {
            Console.WriteLine("Kunne ikke indlæse verden.");
            return;
        }

        Console.WriteLine("Velkommen til World of Calorie!");
        Console.WriteLine("For at styre spillet skrives kommandoer og bekræfte med Enter.");
        Console.WriteLine("Eksempel: \"gå registrer\" uden \" tegn og så tryk Enter.");
        Console.WriteLine();

        Console.WriteLine("Hvis du er i tvivl om, hvilke kommandoer der findes, kan du skrive hjælp.");
        Console.WriteLine("Herunder vises alle kommandoer.");
        DisplayHelpCommand();
        
        Context context = new Context(world.GetEntry());
        context.GetCurrent().Welcome();
        context.GetCurrent().ShowExits();

        while (context.IsActive()) {
            Console.WriteLine();
            Console.Write("> ");

            string? line = Console.ReadLine();

            if (line == null) {
                break;
            }

            string[] elements = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (elements.Length == 0) {
                continue;
            }

            string command = elements[0];
            string[] parameters = GetParameters(elements);

            switch (command) {
            case "afslut":
                context.Stop();
                break;

            case "gå":
                if (parameters.Length == 0) {
                    Console.WriteLine("Angiv hvor du vil gå hen, f.eks. 'gå morgenmad'.");
                }
                else {
                    context.Transition(string.Join(" ", parameters));
                }
                break;

            case "hjælp":
                DisplayHelpCommand();
                break;
                
            case "mad":
                context.ShowFood();
                break;

            case "infokort":
                context.ShowCards();
                break;

            case "information":
                context.ShowProfile();
                break;

            case "saml":
                context.PickupCard();
                break;

            case "spis":
                context.EatMeal(parameters.Length > 0 ? string.Join(" ", parameters) : null);
                break;
                
            default:
                Console.WriteLine($"Ukendt kommando: '{command}'");
                break;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Spil afsluttet");
    }

    private static string[] GetParameters(string[] input) {
        string[] output = new string[input.Length - 1];

        for (int i = 0; i < output.Length; i++) {
            output[i] = input[i + 1];
        }

        return output;
    }
}
