// See https://aka.ms/new-console-template for more information
//Ask the user for their age.

//setting up validInput to false to use in while loop
bool validInput = false;
//initializing age variable
int age = 0;
//Prompting user for their age
Console.WriteLine("Hello, what is your age?");
//Using a while loop to keep asking for input until valid
while (!validInput)
    try
    {
        //Reading user input and converting to integer
        age = Convert.ToInt32(Console.ReadLine());
        //If conversion is successful, print age and set validInput to true, stopping the loop
        Console.WriteLine("You are " + age + " years old.");
        validInput = true;
    }
    //Catching specific exceptions for more accurate error handling
    catch (FormatException ex)
    {
        Console.WriteLine("Please enter a valid number for your age.");
    }//catching all other exceptions
    catch(Exception ex)
    {
        Console.WriteLine("An unexpected error occurred: " + ex.Message);
    }
