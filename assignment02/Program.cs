using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Globalization;

namespace assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q 1
            //Console.Write("enter number please: ");
            //int.TryParse(Console.ReadLine(),out int number);
            //if (number % 4 == 0 && number % 3 == 0)
            //{
            //    Console.WriteLine("yes");
            //}
            //else 
            //{
            //    Console.WriteLine("no");
            //}
            #endregion

            #region Q 2

            //Console.Write("enter number : ");
            //int.TryParse(Console.ReadLine(),out int number);
            //if (number < 0)
            //{
            //    Console.WriteLine($"({number}) is Negative");
            //}
            //else if (number>0)
            //{
            //    Console.WriteLine($"({number}) is Positive");
            //}
            //else
            //{
            //    Console.WriteLine($"({number}) is Zero");
            //}

            #endregion

            #region Q 3

            //Console.Write("enter 3 values : ");
            //int.TryParse(Console.ReadLine(), out int num1);
            //int.TryParse(Console.ReadLine(), out int num2);
            //int.TryParse(Console.ReadLine(), out int num3);

            //Console.WriteLine($" max value is({ Math.Max(num1, Math.Max(num2, num3))})");  //Max just get two parameters
            //Console.WriteLine($" min value is({Math.Min(num1, Math.Min(num2, num3))})");   //Min just get two parameters
            #endregion

            #region Q 4

            //Console.Write("enter number : ");
            //int.TryParse(Console.ReadLine(),out int num);

            //if(num %2 ==0)
            //{
            //    Console.WriteLine($"the number ({num}) is Even");
            //}
            //else
            //{
            //    Console.WriteLine($"the number ({num}) is Odd");
            //}


            #endregion

            #region Q 5

            //Console.Write("enter char : ");
            //char ch =Convert.ToChar(Console.ReadLine());
            //ch = char.ToLower(ch); //user maybe enter uppercase value


            //if(ch=='a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            //{
            //    Console.WriteLine($"the char ({ch}) is Vowel");//a,e,I,o,u
            //}
            //else
            //{
            //    Console.WriteLine($"the char ({ch}) is Consonant");
            //}

            #endregion

            #region Q 6

            //Console.Write("enter the number : ");
            //int.TryParse(Console.ReadLine(),out int num);
            //for(int i=1;i<=num;i++)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion

            #region Q 7

            //Console.Write("enter the number : ");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 0; i <= 12; i++)
            //{

            //    Console.WriteLine($"{num} * {i} = {num*i}");
            //} 

            #endregion

            #region Q 8

            //Console.Write("enter the number : ");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 0; i <= num; i+=2) //even from 0 to num
            //{
            //    Console.WriteLine(i);
            //}

            #endregion

            #region Q 9

            //Console.Write("enter number : ");
            //int.TryParse(Console.ReadLine(), out var num1);

            //Console.Write("enter power of the number : ");
            //int.TryParse(Console.ReadLine(), out var num2);

            //Console.WriteLine($"{num1} power{num2} = {Math.Pow(num1,num2)}");

            #endregion

            #region Q 10

            //Console.Write("enter the mark01 : ");
            //double.TryParse(Console.ReadLine(), out double mark1);

            //Console.Write("enter the mark02 : ");
            //double.TryParse(Console.ReadLine(), out double mark2);

            //Console.Write("enter the mark03 : ");
            //double.TryParse(Console.ReadLine(), out double mark3);

            //Console.Write("enter the mark04 : ");
            //double.TryParse(Console.ReadLine(), out double mark4);

            //Console.Write("enter the mark05 : ");
            //double.TryParse(Console.ReadLine(), out double mark5);



            //double total,average, Percentage;

            //total = mark1 + mark2 + mark3 + mark4 + mark5;
            //Console.WriteLine($"the total of marks is : {total}");


            //average = total / 5;
            //Console.WriteLine($"the average of marks is : {average}");


            //Percentage=average;
            //Console.WriteLine($"the Percentage  of marks is : {Percentage} %");

            #endregion

            #region Q 11

            //Console.Write("enter the month number : ");
            //int.TryParse(Console.ReadLine(), out var MonthNumber);

            //string message;
            //message = MonthNumber switch
            //{
            //    1 => "31",
            //    2 => "29 or 28",
            //    3 => "31",
            //    4 => "30",
            //    5 => "31",
            //    6 => "30",
            //    7 => "31",
            //    8 => "31",
            //    9 => "30",
            //    10=> "31",
            //    11=> "30",
            //    12=> "31",
            //    _ =>"invaled input"


            //};
            //Console.WriteLine(message);

            #endregion

            #region Q 12

            //Console.Write("enter the 1st number : ");
            //double.TryParse(Console.ReadLine(), out double number1);


            //Console.Write("choose the operation ( + , -, * , / ) : ");
            //string op = Console.ReadLine();


            //Console.Write("enter the 2nd number : ");
            //double.TryParse(Console.ReadLine(), out double number2);

            //string result;
            //result = op switch
            //{ 
            //    "+" =>$"result is ( {number1 + number2} )",
            //    "-" =>$"result is ( {number1 - number2} )",
            //    "*" =>$"result is ( {number1 * number2} )",
            //    "/" =>$"result is ( {number1 / number2} )",
            //};
            //Console.WriteLine(result);



            #endregion

            #region Q 13

            //Console.Write("enter  string value : ");
            //string str = (Console.ReadLine());

            //string rev = "";

            //for (int i = str.Length-1; i >=0 ; i--)
            //{
            //    rev += str[i];
            //}
            //Console.Write(rev);

            #endregion

            #region Q 14

            //Console.Write("enter int number : ");
            //int.TryParse(Console.ReadLine(), out int num);

            //int result = 0;
            //while (num > 0)
            //{
            //    result = result * 10 + num % 10;
            //    num /= 10;
            //}
            //Console.WriteLine(result);

            #endregion

            #region Q 15

            //bool isprime= false;
            //for (int i=1;i<=50;i++)
            //{
            //    if (i ==2)
            //    {
            //        Console.WriteLine(i);

            //    }

            //    if (i%2 != 0)
            //    {
            //        for (int k = 2; k < Math.Sqrt(i); k++)
            //        {
            //            if (i % k == 0)
            //            { 
            //            isprime = false;
            //            break;
            //            }
            //            else
            //            {
            //                isprime = true;
            //            }
            //        }

            //        if(isprime)
            //        {
            //            Console.WriteLine(i);
            //        }
            //    }
            //}


            #endregion

            #region Q 16

            //Console.Write("enter your number : ");
            //int.TryParse(Console.ReadLine(),out int num);

            //string binary="";
            //bool convertion = true;

            //while (convertion)
            //{
            //    if(num%2==0 && num!= 0)
            //    {
            //        binary = binary.Insert(0,"0");
            //        num /= 2;
            //    }

            //    else
            //    {
            //        binary=binary.Insert(0,"1");
            //        num /= 2;
            //    }

            //    if (num == 0)
            //    {
            //        convertion = false;
            //    }
            //}
            //Console.WriteLine($"the binary of ({num}) is :({binary})");



            #endregion

            #region Q 17

            //Console.Write("enter x1 value : ");
            //double.TryParse(Console.ReadLine(), out double x1);

            //Console.Write("enter y1 value : ");
            //double.TryParse(Console.ReadLine(), out double y1);


            //Console.Write("enter x2 value : ");
            //double.TryParse(Console.ReadLine(), out double x2);

            //Console.Write("enter y2 value : ");
            //double.TryParse(Console.ReadLine(), out double y2);


            //Console.Write("enter x3 value : ");
            //double.TryParse(Console.ReadLine(), out double x3);

            //Console.Write("enter y3 value : ");
            //double.TryParse(Console.ReadLine(), out double y3);

            //double slope_1 = (y2-y1) * (x3-x2);
            //double slope_2 = (y3-y2) * (x2-x1);


            //if (slope_1== slope_2)
            //{
            //    Console.WriteLine("lie on a single straight line");
            //}
            //else
            //{
            //    Console.WriteLine(" not lie on a single straight line");
            //}

            #endregion

            #region Q 18

            //Console.Write("enter number of hours : ");
            //int .TryParse(Console.ReadLine(),out int hours);
            //string message;

            //message = hours switch
            //{
            //       >=2 and <=3 => "highly efficient",
            //       >=3 and <=4 => "instructed to increase their speed",
            //       >=4 and <=5 => "provided with training to enhance their speed",
            //       >5 => "required to leave the company",

            //};
            //Console.WriteLine(message);

            #endregion

            #region Q 19

            //int[,] identity = new int[3,3];

            //for(int i=0; i<Math.Sqrt(identity.Length);i++)
            //{
            //    for (int k = 0; k < Math.Sqrt(identity.Length); k++)
            //    {
            //        if (i==k)
            //        {
            //            identity[i,k] = 1;
            //        }
            //        else
            //        {
            //            identity[i,k] = 0;
            //        }
            //    }
            //}

            //for (int i = 0; i < Math.Sqrt(identity.Length); i++)
            //{
            //    for (int k = 0; k < Math.Sqrt(identity.Length); k++)
            //    {
            //        Console.WriteLine(identity[i,k]);
            //    }
            //}

            #endregion

            #region Q 20

            //int[] numbers = {10,20,30,40,50,60 };

            //int sum = 0;
            //foreach (int items in numbers)
            //    sum += items;
            //Console.WriteLine(sum);

            #endregion

            #region Q 21

            //int[] nums01 = {1,2,8,4,5 };
            //int[] nums02 = {7,6,3,9,10};
            //int[] merged_array = new int[nums01.Length + nums02.Length];

            //merged_array = nums01.Concat(nums02).ToArray();

            //Array.Sort(merged_array);

            //foreach (int x in merged_array) Console.WriteLine(x);

            #endregion

            #region Q 22

            //int[] numbers = {1,1,1,1,2,2,2,3,4,5,6,6,6,6};

            //int count = 0;

            //int[] res = new int[numbers.Length];
            //for (int i = 0; i<numbers.Length;i++)
            //{
            //    for(int k=0; k<numbers.Length;k++)
            //    {
            //        if (numbers[i] == numbers[k])
            //        {
            //            count++;
            //        }
            //    }
            //    res[i]= count;
            //    count = 0;
            //}
            //for(int i=0;i<numbers.Length;i++)
            //{
            //    Console.WriteLine($"the number {numbers[i]} and the frec is{res[i]}");
            //}

            #endregion

            #region Q 23

            //int[] nums = {1,2,3,4,5,6,7,8,9,10};
            //Console.WriteLine(nums.Max());
            //Console.WriteLine(nums.Min());

            #endregion

            #region Q 24

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };
            //Console.WriteLine(numbers[numbers.Length - 2]);

            #endregion

            #region Q 25

            //int[] numbers = new int[12];
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"enter the item {i + 1} of array : ");
            //    numbers[i] = int.Parse(Console.ReadLine());
            //}
            //int count = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    for (int k = 0; k < numbers.Length; k++)
            //    {
            //        if (numbers[i] == numbers[k])
            //        {
            //            if (i > k)
            //            {
            //                count = i - k - 1;//-1 for the cells betwwen ,not enclude any one of the equal cells
            //            }
            //            else
            //            {
            //                count = k - i - 1;
            //            }
            //        }
            //    }
            //    Console.WriteLine($"the destance between 2 cells that have {numbers[i]} is {count}");
            //}


            #endregion

            #region Q 26

            //string[] message = new string[3];
            //for (int i = 0; i < message.Length; i++)
            //{
            //    Console.Write($"enter the {i+1} word of the message you want to reverse : ");
            //    message[i] = Console.ReadLine();
            //}
            //Array.Reverse( message );
            //foreach ( string k in message)  Console.WriteLine(k);
           

            #endregion

            #region Q 27

            //int[] nums = {1,2,3,4,5,7,9,11};
            //Array.Reverse(nums);
            //foreach (int i in nums) Console.WriteLine(i);

            #endregion


        }
    }
}
