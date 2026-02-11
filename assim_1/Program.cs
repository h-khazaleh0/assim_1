Console.WriteLine("Enter the invoice amount");
double Amount = Convert.ToDouble(Console.ReadLine());
double Discount ;
double finalTotalAmount;

if (Amount <= 0)
{
       Console.WriteLine($"Invalid amount: {Amount}");

}
else if (Amount >= 500)
{
    Discount = Amount * 0.2;
    finalTotalAmount = Amount - Discount;
    Console.WriteLine($"The discount is {Discount} and the final total amount is {finalTotalAmount}");
}
else if (Amount < 500  && Amount >= 300)
{
    Discount = Amount * 0.1;
    finalTotalAmount = Amount - Discount;
    Console.WriteLine($"The discount is {Discount} and the final total amount is {finalTotalAmount}");
}
else
{ 
    Console.WriteLine($"The final total amount is {Amount}");
}


Console.WriteLine("******************************************************************************");


Console.WriteLine("enter first number");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("enter opertion number");
char operation = Convert.ToChar(Console.ReadLine());
Console.WriteLine("enter second number");
int num2 = Convert.ToInt32(Console.ReadLine());
int result1 = 0;
switch (operation)
{
    case '+':
        result1 = num1 + num2;
        Console.WriteLine($"the result of {operation} for {num1} and {num2} is {result1}");
        break;
    case '-':
        result1 = num1 - num2;
        Console.WriteLine($"the result of {operation} for {num1} and {num2} is {result1}");
        break;
    case '*':
        result1 = num1 * num2;
        Console.WriteLine($"the result of {operation} for {num1} and {num2} is {result1}");
        break;
    case '/':
        result1 = num1 / num2;
        Console.WriteLine($"the result of {operation} for {num1} and {num2} is {result1}");
        break;
    case '%':
        result1 = num1 % num2;
        Console.WriteLine($"the result of {operation} for {num1} and {num2} is {result1}");
        break;
    default:
        Console.WriteLine("invalid operation");
        break;
}

