// int Factorial(int a)
// {
//     if (a<=1) return 1;
//     else
//     {
//         return a * Factorial(a-1);
//     }
// }
// System.Console.WriteLine(Factorial(5));



// int Fibonachi(int n)
// {
//     if ( n<= 1 ) return n;

//     return Fibonachi(n - 1) + Fibonachi(n - 2);
// }

// int fib4 = Fibonachi(6);
// int fib5 = Fibonachi(15);
// int fib6 = Fibonachi(26);

// Console.WriteLine($"6 число Фибоначчи = {fib4}");
// Console.WriteLine($"15 число Фибоначчи = {fib5}");
// Console.WriteLine($"26 число Фибоначчи = {fib6}");


// int Factorial(int a)
// {
//     if (a<=1) return 1;
//     else
//     {
//         return a * Factorial(a-2);
//     }
// }
// System.Console.WriteLine(Factorial(10));


// void PrintNumber( int n )
// {
//     if ( n == 0)
//     return;
//     System.Console.WriteLine(n);
//     PrintNumber(n - 1);   
// }
// int n = Convert.ToInt32(Console.ReadLine());
// PrintNumber(n);




// using System.Data.Common;

// int Sum ( int number)
// {
//     if ( number <= 1 )
//     {
//         return 1;
//     }
//     return number + Sum (number-1);
// }
// System.Console.WriteLine(Sum(10));


// int DigitSum( int n1 )
// {

//     if ( n1 == 0 )

//     { 
//         return 0;
//     }

//     else

//     {
//         return (( n1 % 10) + DigitSum(n1 / 10));
//     }

// }
// int n1 = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(DigitSum(n1));


// int IndNumber( int a )
// {
//     if ( a == 0 )
//     {
//         return 0;
//     }
//     for (int i = 0; i < a; i++)
//     {

//     }
// }
// System.Console.WriteLine(IndNumber(4));
   


   //4
//  void Fact(int n)
// {
//    if(n == 0)
//    {
//        return;
//    }
 
   
//    Fact(n/10);
//    Console.WriteLine(n%10);
// }
// int n = Convert.ToInt32(Console.ReadLine());
//  Fact(n);

// // 5
// int  cnt = 0;
// void Count(int n)
// {
//     if (n <= 0)
//     {
//         return;
//     }
//     Count(n / 10);
//     cnt ++;
// }
// int n = Convert.ToInt32(Console.ReadLine());
// Count(n);
// Console.WriteLine(cnt);




void Even(int a, int b)
{
   
   if(a>b)
   {
       return;
   }
   if(a%2==0)
   {
     System.Console.WriteLine(a + " ");  
   }

  Even(a+1,b);

}
void Odd(int a, int b)
{
   
   if(a>b)
   {
       return;
   }
   if(a%2!=0)
   {
     System.Console.WriteLine(a + " ");  
   }

  Odd(a+1,b);

}

int a = Convert.ToInt32(Console.ReadLine());
int b = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"All even numbers from {a} to {b} are : ");
Even(a, b);
Console.WriteLine($"All odd numbers from {a} to {b} are : ");
Odd(a, b );
