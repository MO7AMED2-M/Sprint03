using Sprint03;
#region sprint_03
#region C# String

#region Q1
//string str1 = "Welcome, W3resource!";

//Console.WriteLine($"The string you entered is : {str1}");


#endregion

#region Q2

//string str2 = "w3resource.com";

//Console.WriteLine($"The length of the string is : {str2.Length}");

#endregion

#region Q3

//string str3 = "w3resource.com";

//for(int i = 0; i < str3.Length; i++)
//{
//    Console.Write($"{str3[i]} ");
//}

#endregion

#region Q4

//string str4 = "w3resource.com";

//for(int i = str4.Length - 1; i >= 0; i--)
//{
//    Console.Write($"{str4[i]} ");
//}

#endregion

#region Q5

//string str5 = "this is w3resource.com";
//int count = 0;

//for (int i = 0; i < str5.Length; i++)
//{
//    if (str5[i] == ' ')
//    {
//        count++;
//    }

//}
//Console.WriteLine(count);

#endregion

#region Q6

//string str6 = "this is first string";
//string str7 = "this is first string";
//bool areEqual = true;

//if (str6.Length == str7.Length)
//{
//    for (int i = 0; i < str6.Length; i++)
//    {
//        if (str6[i] != str7[i])
//        {
//            areEqual = false;
//            break;
//        }
//    }
//    if (areEqual == true)
//    {
//        Console.WriteLine("The length of both strings are equal and \r\nalso, both strings are equal.");
//    }
//}

#endregion

#region Q7

//string str8 = "Welcome to w3resource.com";
//int countLetter = 0;
//int countDigit = 0;      
//int countSpecial = 0;   

//for (int i = 0; i < str8.Length; i++)
//{
//    char c = str8[i];

//    if (char.IsLetter(c))
//    {
//        countLetter++;
//    }
//    else if (char.IsDigit(c))
//    {
//        countDigit++;
//    }
//    else
//    {
//        countSpecial++;
//    }
//}

//Console.WriteLine($"Number of Alphabets in the string is : {countLetter}");
//Console.WriteLine($"Number of Digits in the string is : {countDigit}");
//Console.WriteLine($"Number of Special characters in the string is : {countSpecial}");

#endregion

#region Q8

//string str9 = "This is a string to be copied";
//string str10 = "";
//int count = 0;

//for (int i = 0; i < str9.Length; i++)
//{
//    count++;
//    str10 += str9[i];
//}
//Console.WriteLine($"the first string is : {str9}");
//Console.WriteLine($"the copied is : {str10}");
//Console.WriteLine($"nubmer of char is copied : {count}");


#endregion

#region Q9

//string str11 =  "Welcome to w3resource.com";
//int vowelCount = 0;
//int consonantCount = 0;

//for (int i = 0; i < str11.Length; i++)
//{
//    char c = str11[i];
//    if (str11[i] == 'a' || str11[i] == 'e' || str11[i] == 'i' || str11[i] == 'o' || str11[i] == 'u' ||
//                str11[i] == 'A' || str11[i] == 'E' || str11[i] == 'I' || str11[i] == 'O' || str11[i] == 'U')
//    {
//        vowelCount++; 
//    }
//    else if ((str11[i] >= 'a' && str11[i] <= 'z') || (str11[i] >= 'A' && str11[i] <= 'Z'))
//    {
//        consonantCount++;
//    }
//}
//Console.WriteLine($"The total number of vowel in the string is : {vowelCount}");
//Console.WriteLine($"The total number of consonant in the string is : {consonantCount}");

#endregion

#region Q10

//string str12 = "Welcome to w3resource.com.";
//Console.Write("The Highest frequency of character: ");
//char letter = char.Parse(Console.ReadLine());

//int count = 0;
//for (int i = 0; i < str12.Length; i++)
//{
//    char c = str12[i];
//    if (letter == c ) count++;
//}
//Console.WriteLine($"appears number of times : {count}");

#endregion

#region Q11
//string str13 = "this is a string";
//char[] arr = str13.ToCharArray();
//Array.Sort(arr);
//Console.WriteLine("After sorting the string appears like : ");
//Console.WriteLine(new string(arr));
#endregion

#region Q12
//Console.Write("Input number of strings : ");
//int n = int.Parse(Console.ReadLine());
//string[] arr = new string[n];
//Console.WriteLine("Input {0} strings below :", n);
//for (int i = 0; i < n; i++)
//{
//    arr[i] = Console.ReadLine();
//}

//for (int i = 0; i < n - 1; i++)
//{
//    for (int j = 0; j < n - 1 - i; j++)
//    {
//        if (arr[j].CompareTo(arr[j + 1]) > 0)
//        {
//            string temp = arr[j];
//            arr[j] = arr[j + 1];
//            arr[j + 1] = temp;
//        }
//    }
//}

//Console.WriteLine("After sorting the array appears like : ");
//for (int i = 0; i < n; i++)
//{
//    Console.WriteLine(arr[i]);
//}
#endregion

#region Q13
//Console.Write("Input the string : ");
//string str = Console.ReadLine();
//Console.Write("Input the position to start extraction : ");
//int pos = int.Parse(Console.ReadLine());
//Console.Write("Input the length of substring : ");
//int len = int.Parse(Console.ReadLine());

//string result = "";
//for (int i = pos; i < pos + len; i++)
//{
//    result += str[i];
//}

//Console.WriteLine("The substring retrieve from the string is : " + result);
#endregion

#region Q14
//Console.Write("Input the string : ");
//string str = Console.ReadLine();
//Console.Write("Input the substring to search : ");
//string sub = Console.ReadLine();

//if (str.Contains(sub))
//{
//    Console.WriteLine("The substring exists in the string");
//}
//else
//{
//    Console.WriteLine("The substring does not exist in the string");
//}
#endregion

#region Q15
//Console.Write("Input the string : ");
//string str = Console.ReadLine();
//char[] arr = str.ToCharArray();

//for (int i = 0; i < arr.Length; i++)
//{
//    if (char.IsUpper(arr[i]))
//    {
//        arr[i] = char.ToLower(arr[i]);
//    }
//    else if (char.IsLower(arr[i]))
//    {
//        arr[i] = char.ToUpper(arr[i]);
//    }
//}

//Console.WriteLine("After conversion, the string is : " + new string(arr));
#endregion

#region Q16
//string validUser = "abcd";
//string validPass = "1234";
//string user, pass;

//do
//{
//    Console.Write("Input a username: ");
//    user = Console.ReadLine();
//    Console.Write("Input a password: ");
//    pass = Console.ReadLine();
//} while (user != validUser || pass != validPass);

//Console.WriteLine("Password entered successfully!");
#endregion

#region Q17
//Console.Write("Input a String: ");
//string str = Console.ReadLine();
//Console.Write("Input a substring to be found in the string: ");
//string sub = Console.ReadLine();

//int pos = str.IndexOf(sub);
//Console.WriteLine("Found '{0}' in '{1}' at position {2}", sub, str, pos);
#endregion

#region Q18
//Console.Write("Input a character: ");
//char c = char.Parse(Console.ReadLine());

//if (char.IsLetter(c))
//{
//    if (char.IsUpper(c))
//    {
//        Console.WriteLine("The character is uppercase.");
//    }
//    else
//    {
//        Console.WriteLine("The character is lowercase.");
//    }
//}
//else
//{
//    Console.WriteLine("The character is not an alphabet.");
//}
#endregion

#region Q19
//Console.Write("Input the original string : ");
//string str = Console.ReadLine();
//Console.Write("Input the string to be searched for : ");
//string sub = Console.ReadLine();

//int count = 0;
//int index = 0;

//while ((index = str.IndexOf(sub, index)) != -1)
//{
//    count++;
//    index += sub.Length;
//}

//Console.WriteLine("The string '{0}' occurs {1} times", sub, count);
#endregion

#region Q20
//Console.Write("Input the original string : ");
//string str = Console.ReadLine();
//Console.Write("Input the string to be searched for : ");
//string search = Console.ReadLine();
//Console.Write("Input the string to be inserted : ");
//string insert = Console.ReadLine();

//int pos = str.IndexOf(search);
//if (pos != -1)
//{
//    string modified = str.Insert(pos, insert + " ");
//    Console.WriteLine("The modified string is : " + modified);
//}
//else
//{
//    Console.WriteLine("String not found.");
//}
#endregion


#endregion

#region c# Function 
#region Q1

//Class1.PrintMassage();

#endregion

#region Q2
//string Name;

//Console.Write("Plase input the name: ");
//Name = Console.ReadLine();

//Class1.HelloMassage(Name);


#endregion

#region Q3
//int A;
//int B;

//Console.Write("Enter The First Number: ");
//A = int.Parse(Console.ReadLine());
//Console.Write("Enter the second Number: ");
//B = int.Parse(Console.ReadLine());

//Console.WriteLine($"The sum of two number: {Class1.Add(A, B)}");

#endregion

#region Q4
//Console.Write("Please input a string : ");
//string str4 = Console.ReadLine();
//int spaces = Class1.CountSpaces(str4);
//Console.WriteLine($"\"{str4}\" contains {spaces} spaces");
//Console.WriteLine();
#endregion

#region Q5
//Console.WriteLine("Input 5 elements in the array :");
//int[] arr5 = new int[5];
//for (int i = 0; i < 5; i++)
//{
//    Console.Write($"element - {i} : ");
//    arr5[i] = int.Parse(Console.ReadLine());
//}
//int sum5 = Class1.SumArray(arr5);
//Console.WriteLine($"The sum of the elements of the array is {sum5}");
//Console.WriteLine();
#endregion

#region Q6
//Console.Write("Enter a number: ");
//int num1 = int.Parse(Console.ReadLine());
//Console.Write("Enter another number: ");
//int num2 = int.Parse(Console.ReadLine());
//Class1.SwapNumbers(ref num1, ref num2);
//Console.WriteLine($"Now the 1st number is : {num1} , and the 2nd number is : {num2}");
//Console.WriteLine();
#endregion

#region Q7
//Console.Write("Input Base number: ");
//int baseNum = int.Parse(Console.ReadLine());
//Console.Write("Input the Exponent : ");
//int exp = int.Parse(Console.ReadLine());
//int powerResult = Class1.CalculatePower(baseNum, exp);
//Console.WriteLine($"So, the number {baseNum} ^ (to the power) {exp} = {powerResult}");
//Console.WriteLine();
#endregion

#region Q8
//Console.Write("Input number of Fibonacci Series : ");
//int fibCount = int.Parse(Console.ReadLine());
//Console.WriteLine("The Fibonacci series of " + fibCount + " numbers is :");
//Class1.PrintFibonacci(fibCount);
//Console.WriteLine();
#endregion

#region Q9
//Console.Write("Input a number : ");
//int primeNum = int.Parse(Console.ReadLine());
//bool isPrime = Class1.IsPrime(primeNum);
//if (isPrime)
//{
//    Console.WriteLine($"{primeNum} is a prime number");
//}
//else
//{
//    Console.WriteLine($"{primeNum} is not a prime number");
//}
//Console.WriteLine();
#endregion

#region Q10
//Console.Write("Enter a number: ");
//int digitNum = int.Parse(Console.ReadLine());
//int digitSum = Class1.SumDigits(digitNum);
//Console.WriteLine($"The sum of the digits of the number {digitNum} is : {digitSum}");
//Console.WriteLine();
#endregion


#endregion

#endregion