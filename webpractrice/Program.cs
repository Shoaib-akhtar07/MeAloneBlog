//Console.WriteLine("____Add tow Numbar_");
//Console.WriteLine("Put First Number:");

//int a = int.Parse(Console.ReadLine());
//Console.WriteLine("Plese Second Number:");

//int b = int.Parse(Console.ReadLine());
//int sum = a + b;
//Console.WriteLine($" The Sum Result :{sum}");

//Console.WriteLine(" Find The area of the Folllowing Press the value:  ");
//Console.WriteLine(" Triangle  press 1 ");
//Console.WriteLine(" Rectangle press 2");
//Console.WriteLine(" Square   press 3");
//double length, width, result;

//int input = int.Parse(Console.ReadLine());
//if (input == 1)
//{
//    Console.Write("Enter Length: ");
//    length = double.Parse(Console.ReadLine());

//    Console.Write("Enter Base: ");
//    width = double.Parse(Console.ReadLine());
//    result = 0.5 * length * width;   // Triangle
//    Console.WriteLine("Area of Triangle = " + result);
//}
//else if (input==2)
//{
//    Console.Write("Enter Length: ");
//    length = double.Parse(Console.ReadLine());

//    Console.Write("Enter Width: ");
//    width = double.Parse(Console.ReadLine());
//    result =length * width;   // Triangle
//    Console.WriteLine("Area of Triangle = " + result);
//}
//else if(input==3)
//{
//    Console.Write("Enter the side of the square: ");
//    length = double.Parse(Console.ReadLine());

//    result = length * length;

//    Console.WriteLine("Area of Square = " + result);
//}
//else
//{
//    Console.WriteLine(" Choose correct Option that is given below:");
//}
//celsius to fahrenheit

//double fahrenheit, celsius;
//celsius =double.Parse(Console.ReadLine());

//fahrenheit = (9.0 / 5.0) * celsius + 32;
//Console.WriteLine($"Celsius to fahrendeit :{fahrenheit}");
//int a, b;

//Console.Write("Enter first number: ");
//a = int.Parse(Console.ReadLine());

//Console.Write("Enter second number: ");
//b = int.Parse(Console.ReadLine());

//a = a + b;
//b=a-b;
//a = a - b;


//Console.WriteLine("After swapping:");
//Console.WriteLine("First number = " + a);
//Console.WriteLine("Second number = " + b);
//Console.Write("Check the even and odd number: ");
//int a = int.Parse(Console.ReadLine());
//if (a % 2 == 0)
//{
//    Console.WriteLine("even"); 
//}
//else {
//    Console.Write("Odd number: ");
//}
//double num1, num2, result;
//char op;

//Console.Write("Enter first number: ");
//num1 = double.Parse(Console.ReadLine());

//Console.Write("Enter operator (+, -, *, /): ");
//op = char.Parse(Console.ReadLine());

//Console.Write("Enter second number: ");
//num2 = double.Parse(Console.ReadLine());

//if (op == '+')
//{
//    result = num1 + num2;
//    Console.WriteLine("Result = " + result);
//}
//else if (op == '-')
//{
//    result = num1 - num2;
//    Console.WriteLine("Result = " + result);
//}
//else if (op == '*')
//{
//    result = num1 * num2;
//    Console.WriteLine("Result = " + result);
//}
//else if (op == '/')
//{
//    result = num1 / num2;
//    Console.WriteLine("Result = " + result);
//}
//else
//{
//    Console.WriteLine("Invalid Operator");
//}
//int[] arr = [2, 3, 5, 6, 7];
//int largest = arr[0];
//for (int i =0; i<arr.Length; i++)
//{
//    if (arr[i] > largest)
//    {
//        largest = arr[i];
//    }
//}
//Console.WriteLine($"larget number:{largest}");

//int Age = 22;
//string Name = "Shoaib";
//string City = "Rawalpindi";

//Console.WriteLine("                                              " +
//    "" +
//    "" +
//    "" +
//    "" +
//    "" +
//    "" +
//    "" +
//    "----- Student Information -----");

//Console.WriteLine("----- Student Information -----");
//Console.WriteLine($"Name :{Name}");
//Console.WriteLine($"Age  :{Age}");
//Console.WriteLine($"City :{City}");

//int age = 20;

//if (age >= 18)
//{
//    Console.WriteLine("You are eligible to vote.");
//}
//else
//{
//    Console.WriteLine("You are not eligible to vote.");
//}

//int mark = 85;
//if (mark <=50)
//{
//    Console.WriteLine("You are pass C");
//}
//else if (mark <=70)
//{
//    Console.WriteLine("You are pass B");
//}
//else if (mark <= 80)
//{
//    Console.WriteLine("You are pass A");
//}
//else if (mark <= 90)
//{
//    Console.WriteLine("You are pass with A+");
//}
//else if (mark <= 100)
//{
//    Console.WriteLine("You are pass");
//}
//else
//{
//    Console.WriteLine("You are fail");
//}





//for(int i = 1; i <= 10; i++)
//{
////    Console.WriteLine($"10 X {i}  = {10*i}");
////}
//int n = 0;
//while ( n<=4)
//{
//    Console.WriteLine(n);
//    n++;

//int i = 0;
//do
//{
//    Console.WriteLine(i);
//    i++; ;
//}
//while (i <= 5);
//int[] arr = [23, 24, 25, 26];
//for (int i =0; i<=arr.Length; i++)
//{
//    Console.WriteLine(arr[i]);
//}

//using System.Runtime.Serialization.Formatters;

//for (int i = 0; i < 100; i++)
//{
//    if (i % 2 == 0)
//    {
//        int tg = i;
//        Console.WriteLine($"Even  :{i}");
//    }
//    else
//    {
//        int t = i;
//        Console.WriteLine($"Odd :{i}");
//    }

//}
//check positive and negative number
//int num = int.Parse(Console.ReadLine());
//if (num > 0)
//{
//    Console.WriteLine($"Positive Numbers {num}");
//}
//else if (num < 0)
//{
//    Console.WriteLine($"Negative Numbers {num}");
//}
//else
//{
//    Console.WriteLine("zero");
//}
//check positive and negative number
//int num = Convert.ToInt32(Console.ReadLine());
//bool isPrime = true;
//if (num <= 1)
//{
//    isPrime = false;

//}
//else
//{
//    for (int i = 2; i <= num; i++)
//    {
//        if (num% i == 0)
//        {
//            isPrime = false;
//            break;
//        }
//    }
//}
//if (isPrime)
//{
//    Console.WriteLine($"Prie number :{num}");

//}
//else
//{
//    Console.WriteLine("Not prime number");

        Console.Write("Enter the size of the array: ");
        int size = Convert.ToInt32(Console.ReadLine());

        int[] numbers = new int[size];

        Console.WriteLine("Enter the array elements:");

        for (int i = 0; i < size; i++)
        {
            Console.Write("Element " + (i + 1) + ": ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nArray elements are:");

        for (int i = 0; i < size; i++)
        {
            Console.WriteLine(numbers[i]);
        }

