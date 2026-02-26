// Print Numbers 1 to 50 Write a C# program that prints numbers from 1
//     to 50 using a for loop.
// for (int i = 1; i <= 50; i++)
//         {
//             Console.WriteLine(i);
//         }

// Print Even Numbers from 1 to 100 Display all even numbers between 1
//     and 100.
// for (int i = 1; i <= 100; i++)
//         {
//             if (i % 2 == 0)
//             {
//                 Console.WriteLine(i);
//             }
//         }
// Print Odd Numbers Between Two User Inputs Ask the user for two
//     numbers and print all odd numbers between them.

// Console.Write("Enter the first number: ");
// int firstNumber = int.Parse(Console.ReadLine());
// Console.Write("Enter the second number: ");
// int secondNumber = int.Parse(Console.ReadLine());

// for (int i = firstNumber; i <= secondNumber; i++)
// {
//     if (i % 2 != 0)
//     {
//         Console.WriteLine(i);
//     }
// }

//  Multiplication Table Ask the user to enter a number and print its
//     multiplication table from 1 to 12.

// Console.Write("Enter a number: ");
// int number = int.Parse(Console.ReadLine());
// for (int i = 1; i <= 12; i++)
// {
//     Console.WriteLine(number + " x " + i + " = " + number * i);
// }

//  Sum of First N Natural Numbers Ask the user to enter a number N.
//     Calculate and print the sum from 1 to N.

//   Console.Write("Enter a number: ");
//         int N = int.Parse(Console.ReadLine());
//         int sum = 0;
//         for (int i = 1; i <= N; i++)
//         {
//             sum += i;
//         }

//         Console.WriteLine("The sum from 1 to " + N + " is: " + sum);



//  Factorial Calculator Ask the user to enter a number and calculate
//     its factorial.

//  Console.Write("Enter a number: ");
//  int number = int.Parse(Console.ReadLine());
//  for(int i = number - 1; i > 0; i--)
//  {
//      number *= i;
//  }
//  Console.WriteLine(number);

//  Count Digits in a Number Ask the user to enter a number and count
//     how many digits it has.

// Console.Write("Enter a number: ");
// int number = int.Parse(Console.ReadLine());
// if(number == 0)
// {
//     Console.WriteLine("The number has 0 digit.");
// }
// else
// {
//     Console.WriteLine("The number has " + number.ToString().Length + " digits.");
// }

// Reverse a Number Ask the user to input a number and print it in
//     reverse.

// Console.Write("Enter a number: ");
// int number = int.Parse(Console.ReadLine());
// for(int i = number.ToString().Length - 1; i >= 0; i--)
// {
//     Console.Write(number.ToString()[i]);
// }


//  Check for Palindrome Number Write a program that checks if a number
//     reads the same forward and backward


//  Console.Write("Enter a number: ");
//  int number = int.Parse(Console.ReadLine());
//  char[] defaultNum = number.ToString().ToArray();
//  char[] reverse = defaultNum.Reverse().ToArray();
//  if (defaultNum[0] == reverse[0])
//  {
//      Console.WriteLine($"{number}  is a palindrome.");
//  }
//  else
//  {
// //      Console.WriteLine("The number is not a palindrome.");
//      Console.WriteLine($"{number}  is not a palindrome.");
//  }




//  Print a Right-Angled Triangle Use nested loops to print:

// *
// **
// *
// **
// ***
// Console.Write("Enter the number of rows: ");
// int rows = int.Parse(Console.ReadLine());
// for (int i = 1; i <= rows; i++)
// {
//     for (int j = 1; j <= i; j++)
//     {
//         Console.Write("*");
//     }
//     Console.WriteLine();
// }

// Print an Inverted Triangle ** *** *

// ***
// **
// *
// **
// *

// Console.Write("Enter the number of rows: ");
// int rows = int.Parse(Console.ReadLine());
// for (int i = rows; i >= 1; i--)
// {
//     for (int j = 1; j <= i; j++)
//     {
//         Console.Write("*");
//     }
//     Console.WriteLine();
// }

//  print a Number Pattern
// 1
// 12
// 123
// 1234
// 12345

// Console.Write("Enter the number: ");
// int rows = int.Parse(Console.ReadLine());
// for (int i = 1; i <= rows; i++)
// {
//     for (int j = 1; j <= i; j++)
//     {
//         Console.Write(j);
//     }
//     Console.WriteLine();
// }

//  Find the Largest of 5 Numbers Use a loop to collect 5 numbers from
//     the user and determine the largest.

// int largest = int.MinValue;
// for (int i = 1; i <= 5; i++)
// {
//     Console.Write("Enter number " + i + ": ");
//     int number = int.Parse(Console.ReadLine());
//     if (number > largest)
//     {
//         largest = number;
//     }
// }
// Console.WriteLine("The largest number is: " + largest);


//  Count Positive, Negative, and Zero Ask the user to enter 10 numbers
//     and count:

// -   Positive
// -   Negative
// -   Zero

// int positiveCount = 0;
// int negativeCount = 0;
// int zeroCount = 0;
// for (int i = 1; i <= 10; i++)
// {
//     Console.Write("Enter number " + i + ": ");
//     int number = int.Parse(Console.ReadLine());
//     if (number > 0)
//     {
//         positiveCount++;
//     }
//     else if (number < 0)
//     {
//         negativeCount++;
//     }
//     else
//     {
//         zeroCount++;
//     }
// }
// Console.WriteLine("Positive numbers: " + positiveCount);
// Console.WriteLine("Negative numbers: " + negativeCount);
// Console.WriteLine("Zero numbers: " + zeroCount);


//  Sum Until User Enters 0 Keep asking the user to enter numbers. Stop
//     when they enter 0. Display the total sum. (Use while loop)

// Console.WriteLine("Enter number,");
// int num = int.Parse(Console.ReadLine());
// int sum = 0;
// while (num != 0)
// {
//     sum+= num;
//     Console.WriteLine("Enter number");

//     num = int.Parse(Console.ReadLine());


// }

// Console.WriteLine("The sum is " + sum);


//  Guess the Secret Number Set a secret number (e.g., 7). Keep asking
//     the user to guess until they get it right. Add feedback: “Too High”
//     / “Too Low”

// int guess = 0;
// int secretNumber = 50;
// while (secretNumber != guess)
// {
//     Console.WriteLine("Enter your guess:");
//     guess = int.Parse(Console.ReadLine()!);
    
//     if(guess > secretNumber)
//     {
//         Console.WriteLine("Too High");
//     }
//         else if (guess < secretNumber)
//     {
//          Console.WriteLine("Too Low");
//     }
//     else
//     {
//          Console.WriteLine($"You guessed it correctly the answer is {guess}");

//     }
// }


//  Print Numbers Divisible by 3 and 5 Print numbers between 1 and 100
//     that are divisible by both 3 and 5.

//  for (int i = 1; i <= 100; i++)
//         {
//             if (i % 3 == 0 && i % 5 == 0)
//             {
//                 Console.WriteLine(i);
//             }
//         }


//  Count Vowels in a Word Ask the user to enter a word. Use a loop to
//     count how many vowels it contains.

// Console.Write("Enter a word: ");
// string word = Console.ReadLine();
// int vowelCount = 0;
// foreach (char c in word)
// {
//     if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
//     {
//         vowelCount++;
//     }
// }
// Console.WriteLine("Number of vowels: " + vowelCount);


// .Find and print the largest element in an integer array using a loop and conditional statements

// int[] numbers = { 5, 10, 15, 20, 25 };
// int largest = numbers[0];
// for (int i = 1; i < numbers.Length; i++)
// {
//     if (numbers[i] > largest)
//     {
//         largest = numbers[i];
//     }
// }
// Console.WriteLine("The largest number is: " + largest);



//  ATM Simulation (Loop + Condition) Create a simple ATM menu:

// i. Deposit

// ii Withdraw

// iii. Check Balance

// iv. Exit The program should continue running until the user chooses
//     Exit.


// Console.WriteLine("--- Welcome back ---");

// bool loggedIn = true;
// while (loggedIn)
// {
//     Console.WriteLine("1. Deposit \n2. Withdraw \n3. Check Balance \n4. Exit");
//     int choice = int.Parse(Console.ReadLine());

//     double balance = 0;
//     switch (choice)
//     {
//         case 1:
//             Console.Write("Enter amount to deposit ");
//             double AmountToDeposit = double.Parse(Console.ReadLine());
//             balance += AmountToDeposit;
//             Console.WriteLine($"balance is {balance}");
//             break;
//         case 2:
//             Console.Write("Enter amount to withdraw ");
//             double AmountToWithdraw = double.Parse(Console.ReadLine());
//             if (balance > 0)
//                 balance -= AmountToWithdraw;
//             else
//                 Console.WriteLine("Insufficient balance");
//             break;
//         case 3:
//             Console.WriteLine($"Your balance is {balance}");
//             break;
//         case 4:
//             loggedIn = false;
//             break;
//         default:
//             Console.WriteLine("Invalid input");
//             break;
//     }
// }