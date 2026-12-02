// METHOD CALLING
Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
Question10();
Question11();
Question12();
Question13();
Question14();
Question15();


// Question 1: Console Output
static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress.\"");
    System.Console.WriteLine("Time to write some code.\n");
}

// Question 2: Variables and Data Types
static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49d;
    bool inStock = true;
    System.Console.WriteLine($"Item: {itemName}");
    System.Console.WriteLine($"Quantity: {quantity}");
    System.Console.WriteLine($"Price: {price}");
    System.Console.WriteLine($"In stock: {inStock}\n");
}

// Question 3: User Input
static void Question3()
{
    System.Console.Write("What is your name? ");
    string userName = Console.ReadLine();

    System.Console.Write("How old are you? ");
    int userAge = int.Parse(Console.ReadLine());

    System.Console.WriteLine($"Hello, {userName}! Next year you will be {userAge + 1}.\n");
}

// Question 4: Arithmetic Operators
static void Question4()
{
    System.Console.Write("First whole number: ");
    int firstNumber = int.Parse(Console.ReadLine());

    System.Console.Write("Second whole number: ");
    int secondNumber = int.Parse(Console.ReadLine());

    System.Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
    System.Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
    System.Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
    System.Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
    System.Console.WriteLine($"{firstNumber} % {secondNumber} = {firstNumber % secondNumber}\n");
}

// Question 5: The Math Class
static void Question5()
{
    System.Console.Write("Radius of the circle: ");
    int circleRadius = int.Parse(Console.ReadLine());

    double area = Math.Round(Math.PI * Math.Pow(circleRadius, 2), 2); 
    System.Console.WriteLine($"Area: {area}\n");
}

// Question 6: if, else if, and else
static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = int.Parse(Console.ReadLine());
    char letterGrade;

    if(score >= 90)
    {
        letterGrade = 'A';
    }
    else if(score >= 80)
    {
        letterGrade = 'B';
    }
    else if(score >= 70)
    {
        letterGrade = 'C';
    }
    else if(score >= 60)
    {
        letterGrade = 'D';
    }
    else
    {
        letterGrade = 'F';
    }

    System.Console.WriteLine($"Your grade is {letterGrade}.\n");
}

// Question 7: Logical Operators
static void Question7()
{
    System.Console.Write("Enter your age: ");
    int age = int.Parse(Console.ReadLine());

    if(age >= 13 && age <= 19)
    {
        System.Console.WriteLine("You are a teenager.");
    }
    else
    {
        System.Console.WriteLine("You are not a teenager.");
    }
    if(age < 12 || age >= 65)
    {
        System.Console.WriteLine("You get the discount ticket price.\n");
    }
    else
    {
        System.Console.WriteLine("You pay the regular ticket price.\n");
    }
}

// Question 8: while Loops
static void Question8()
{
    string magicWord = "please";

    System.Console.Write("Enter the magic word: ");
    string userAnswer = Console.ReadLine();
    int attemptCount = 1;

    while(userAnswer != magicWord)
    {
        System.Console.Write("Try again: ");
        userAnswer = Console.ReadLine();
        attemptCount++;
    }

    System.Console.WriteLine($"Correct! It took you {attemptCount} attempts.\n");
}

// Question 9: for Loops
static void Question9()
{
    System.Console.Write("Enter a positive whole number: ");
    int posWholeNumber = int.Parse(Console.ReadLine());

    int sum = 0;

    for(int i = 1; i <= posWholeNumber; i++)
    {
        sum += i;
    }

    System.Console.WriteLine($"The sum of the numbers from 1 to {posWholeNumber} is {sum}.\n");
}

// Question 10: do while Loops
static void Question10()
{
    char userResponse;
    do
    {
        System.Console.Write("Enter a number: ");
        double userNumber = double.Parse(Console.ReadLine());

        System.Console.WriteLine($"{userNumber} doubled is {userNumber * 2}.");
        System.Console.Write("Go again? (y/n): ");
        userResponse = Console.ReadLine()[0];
    }
    while(userResponse == 'y');

    System.Console.WriteLine("Goodbye!\n");
}

// Question 11: Nested Loops
static void Question11()
{
    System.Console.Write("How many rows? ");
    int rowCount = int.Parse(Console.ReadLine());

    for(int i = 1; i <= rowCount; i++)
    {
        for(int n = 1; n <= i; n++)
        {
            System.Console.Write("*");
        }
        System.Console.WriteLine();
    }
    // NEW LINE
    System.Console.WriteLine();
}

// Question 12: Methods
static void Question12()
{
    System.Console.Write("Temperature in Celsius: ");
    double userTempCelsius = double.Parse(Console.ReadLine());

    double userTempFahrenheit = CelsiusToFahrenheit(userTempCelsius);
    System.Console.WriteLine($"{userTempCelsius} Celsius is {userTempFahrenheit} Fahrenheit.\n");
}

// Question 12 METHOD - Converting Celsius to Fahrenheit
static double CelsiusToFahrenheit(double celsius)
{
    const int CELSIUS_MULT = 9;
    const int CELSIUS_DIV = 5;
    const int CELSIUS_ADD = 32;

    double fahrenheit = (celsius * CELSIUS_MULT / CELSIUS_DIV) + CELSIUS_ADD;

    return fahrenheit;
}

// Question 13: Arrays
static void Question13()
{
    int[] intArray =  new int[5];
    for(int i = 0; i < intArray.Length; i++)
    {
        System.Console.Write($"Enter number {i + 1}: ");
        int userInput = int.Parse(Console.ReadLine());
        intArray[i] = userInput;
    }

    System.Console.WriteLine("In reverse order:");
    for(int i = intArray.Length - 1; i >= 0; i--)
    {
        System.Console.WriteLine(intArray[i]);
    }
    // NEW LINE
    System.Console.WriteLine();
}

// Question 14: Strings
static void Question14()
{
    System.Console.Write("Enter a word: ");
    string userString = Console.ReadLine();

    System.Console.WriteLine($"Length: {userString.Length}");
    System.Console.WriteLine($"Uppercase: {userString.ToUpper()}");
    System.Console.WriteLine($"First Letter: {userString[0]}");
    System.Console.WriteLine($"Last letter: {userString[userString.Length - 1]}\n");
}

// Question 15: File Input and Output
static void Question15()
{
    string projectFolder = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    Directory.SetCurrentDirectory(projectFolder);

    const string FOOD_FILE = "foods.txt";
    string[] favoriteFoods = new string[3];

    for(int i = 0; i < favoriteFoods.Length; i++)
    {
        System.Console.Write($"Favorite food {i + 1}: ");
        favoriteFoods[i] = Console.ReadLine();
    }

    File.WriteAllLines(FOOD_FILE, favoriteFoods);
    System.Console.WriteLine($"Saved to {FOOD_FILE}. Here is what the file contains:");

    string[] foodFileContents = File.ReadAllLines(FOOD_FILE);

    foreach(string food in foodFileContents)
    {
        System.Console.WriteLine(food);
    }
}