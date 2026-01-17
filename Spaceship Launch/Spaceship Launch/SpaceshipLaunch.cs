using System; // Includes system namespace for console functionality.
using System.Linq; // Includes LINQ for array operations.

class SpaceshipLaunch
{
    static Random random = new Random(); // Creates a random number generator.
    static int targetDistance = random.Next(100, 500); // Generates a random target distance between 100 and 500 units.

    static void Main()
    {
        // Defines an array of messages to determine the longest string length.
        string[] messages =
        {
            "Welcome to Spaceship Launch Simulator!", // Stores welcome message.
            "Your goal: Launch the spaceship and hit the target.", // Stores objective description.
            $"Current target is {targetDistance} units away.", // Stores current target distance message.
            "Type 'launch' to launch the spaceship or 'new' to set a new target.", // Stores user instructions.
            "Invalid command. Type 'launch' or 'new'.", // Stores invalid command message.
            "Spaceship launched!", // Stores spaceship launch message.
            "Direct hit! Mission successful!", // Stores success message.
            "Missed by X units. Try again!", // Stores missed shot message.
            "New target set X units away." // Stores new target message.
        };

        // Calculates the maximum length of all messages in the array.
        int maxLength = messages.Max(msg => msg.Length);

        maxLength += 8; // Adds padding for "####" borders.

        // Displays the welcome message.
        PrintCentered("Welcome to Spaceship Launch Simulator!", maxLength);
        // Displays the game objective.
        PrintCentered("Your goal: Launch the spaceship and hit the target.", maxLength);
        // Displays the initial target distance.
        PrintCentered($"Current target is {targetDistance} units away.", maxLength);
        // Displays instructions on how to play.
        PrintCentered("Type 'launch' to launch the spaceship or 'new' to set a new target.", maxLength);

        // Starts an infinite loop for user interaction.
        while (true)
        {
            Console.Write("\nEnter command: "); // Prompts the user to enter a command.
            string command = Console.ReadLine()?.ToLower(); // Reads user input and converts it to lowercase.

            // Checks if the user enters "launch" to launch the spaceship.
            if (command == "launch")
            {
                LaunchSpaceship(maxLength); // Calls the spaceship launch function.
            }
            // Checks if the user enters "new" to set a new target.
            else if (command == "new")
            {
                SetNewTarget(maxLength); // Calls the new target function.
            }
            else
            {
                // Displays an error message if the user enters an invalid command.
                PrintCentered("Invalid command. Type 'launch' or 'new'.", maxLength);
            }
        }
    }

    // Creates a function to launch the spaceship.
    static void LaunchSpaceship(int maxLength)
    {
        // Generates a 1 in 3 chance for a perfect hit.
        int perfectChance = random.Next(1, 3);
        // Determines launch distance randomly unless a perfect hit occurs.
        int launchDistance = (perfectChance != 1) ? random.Next(100, 500) : targetDistance;

        // Displays spaceship launch message.
        PrintCentered("Spaceship launched!", maxLength);
        // Displays the actual traveled distance.
        PrintCentered($"It traveled {launchDistance} units.", maxLength);

        // Checks if the spaceship hits the target.
        if (launchDistance == targetDistance)
        {
            // Displays a success message if the target is hit.
            PrintCentered("Direct hit! Mission successful!", maxLength);
            // Automatically sets a new target after a successful hit.
            SetNewTarget(maxLength);
        }
        else
        {
            // Calculates the difference between the launch distance and target.
            int missBy = Math.Abs(launchDistance - targetDistance);
            // Adjusts spacing if the miss value is a single-digit number.
            string missMessage = (missBy < 10) ? $"Missed by  {missBy} units. Try again!" : $"Missed by {missBy} units. Try again!";
            // Displays the miss distance message.
            PrintCentered(missMessage, maxLength);
            // Displays instructions again to prompt user input.
            PrintCentered("Type 'launch' to launch the spaceship or 'new' to set a new target.", maxLength);
        }
    }

    // Creates a function to set a new target.
    static void SetNewTarget(int maxLength)
    {
        // Generates a new random target distance between 50 and 151.
        targetDistance = random.Next(100, 500);
        // Displays the new target distance.
        PrintCentered($"New target set {targetDistance} units away.", maxLength);
        // Displays instructions again to prompt user input.
        PrintCentered("Type 'launch' to launch the spaceship or 'new' to set a new target.", maxLength);
    }

    // Creates a function to print text within borders.
    static void PrintCentered(string text, int maxLength)
    {
        // Ensures text matches maxLength by adding spaces until it aligns.
        while (text.Length < maxLength - 8)
        {
            text += " "; // Adds extra spaces to the right.
        }

        // Displays text within "####" borders.
        Console.WriteLine($"#### {text} ####");
    }
}