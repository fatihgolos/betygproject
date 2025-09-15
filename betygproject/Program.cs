Console.WriteLine("Welcome to the Casino, Enter a number between 1-36");

int guess = Convert.ToInt32(Console.ReadLine());

Random rand = new Random();

int spin = rand.Next(1,36);

if (guess == spin)
{
    Console.WriteLine("Correct, good job.");
} else
{
    
    Console.WriteLine("Wrong the number was " +  spin);
}

