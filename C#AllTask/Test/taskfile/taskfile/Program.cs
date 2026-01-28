//int m = 4;
//int result = 1;
//for (int i = 1; i <= m; i++)
//    result *= m;
//Console.WriteLine(result);


//int n = 5;
//int m = 10;
//int sum = 0;
//for (int i = n; i <= m; i++)
//{
//    sum += i;
//}
//Console.WriteLine(sum);

//int n = 5;
//int m = 12;
//int Count = 0;
//for (int i = n; i < m; i++)
//{
//    if (i % 2 == 0)
//        Count++;
//}
//Console.WriteLine(Count);


//int n = 2;
//int m = 9;
//int count = 0;
//for (int i = n; i<m; i++)
//{
//    if (i % 2 == 1)
//    count++;
//}
//Console.WriteLine(count);

//int n = 1;
//int m = 10;
//int sum = 0;
//for (int i = n; i < m; i++)
//{
//    if (i % 2 == 1)
//   sum += 1;

//}
//Console.WriteLine(sum);


//int m = 10;
//int result = 1;
//for (int i = 1; i <= m; i++)
//{
//    if (i % 2 == 0)
//        result *= i;
//;
//}
//Console.WriteLine(result);




//static void Sum()
//{
//    int n = 5;
//    int m = 10;
//    int sum = 0;

//    for (int i = n; i <= m; i++)
//    {
//        sum += i;
//    }

//    Console.WriteLine(sum);
//}

//Sum();

//static void sum()
//{
//    int n = 5;
//    int m = 12;
//    int count = 0;

//    for (int i = n; i < m; i++)
//    {
//        if (i % 2 == 0)
//            count++;
//    }

//    Console.WriteLine(count);
//}

//sum();

//static void Result()
//{
//    int n = 2;
//    int m = 9;
//    int count = 0;

//    for (int i = n; i < m; i++)
//    {
//        if (i % 2 == 1)
//            count++;
//    }

//    Console.WriteLine(count);
//}

//Result();

//static void Result()
//{
//    int n = 1;
//    int m = 10;
//    int result = 0;

//    for (int i = n; i < m; i++)
//    {
//        if (i % 2 == 1)
//            result += 1;
//    }

//    Console.WriteLine(result);
//}

//Result();



//static void Result()
//{
//    int m = 10;
//    int result = 1;

//    for (int i = 1; i <= m; i++)
//    {
//        if (i % 2 == 0)
//            result *= i;
//    }

//    Console.WriteLine(result);
//}

//Result();


//void MultiplyNumbers(int m)
//{
//    int multiply = 1;

//    for (int i = 1; i <= m; i++)
//    {
//        multiply *= i;
//    }

//    Console.WriteLine(multiply);
//}

//int number = 6;
//MultiplyNumbers(number);



//void FindNumberSimpleOrComplex(int n)
//{
//    if (n <= 1)
//    {
//        Console.WriteLine("n ne sadedir, ne murekkeb");
//        return;
//    }

//    int count = 0;

//    for (int i = 1; i <= n; i++)
//    {
//        if (n % i == 0)
//        {
//            count++;

//        }
//    }

//    if (count == 2)
//    {
//        Console.WriteLine("sade");
//    }
//    else
//    {
//        Console.WriteLine("murekkeb");
//    }
//}

//FindNumberSimpleOrComplex(4);


//using System.Xml.Linq;






//tap1
//void ShowEvenNumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }
//}

//int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//ShowEvenNumbers(arr);

//tap3
//void PrintMinAndMax(int[] numbers)
//{
//    int min = numbers[0];
//    int max = numbers[0];

//    for (int i = 0; i  numbers.Length; i++)
//    {
//        if (numbers[i]  min)
//        {
//        min = numbers[i];
//    }

//    if (numbers[i]  max)
//        {
//        max = numbers[i];
//    }
//}

//Console.WriteLine($en boyuk element { max}, en kicik element {min});
//}

// int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//PrintMinAndMax(numbers);

//tap4
//int CountPositive(int[] numbers)
//{
//    int count = 0;

//    foreach (int item in numbers)
//    {
//        if (item  0)
//        {
//            count++;
//        }
//    }

//    return count;
//}

//int[] nums = { -3, 5, 2, -1, 7, 0 };

//int result = CountPositive(nums);
//Console.WriteLine(result);

//tap5
//void PrintTimesTwo(int[] numbers)
//{
//    foreach (int item in numbers)
//    {
//        Console.WriteLine(item  2);
//    }
//}

//int[] nums = { 1, 3, 5, 7, 10 };
//PrintTimesTwo(nums);




//tap6
//int ResultOfnumbers(int[] arr)
//{
//    int res = 1;

//    foreach (int item in arr)
//    {
//        res = item;
//    }

//    return res;
//}

//int[] nums = { 2, 3, 4, 5, 10 };

//int res = ResultOfnumbers(nums);
//Console.WriteLine(res);

//tap7 duzeldersen
//int FindMax(int[] numbers)
//{
//    int max = numbers[0];

//    foreach (int item in numbers)
//    {
//        if (item  max)
//        {
//            max = item;
//        }
//    }

//    return max;
//}

//int[] nums = { 2, 3, 4, 5, 10 };

//int max = FindMax(nums);
//Console.WriteLine(nums);



//tap8 duzelt
//static int ResultOfEvenNumbers(int[] arr)
//{
//    int sum = 1;
//    for (int i = 0; i  arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            sum += arr[i];
//        }
//        return sum;
//    }
//;
//}
//int[] arr = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
//int sum = ResultOfEvenNumbers(arr);
//Console.WriteLine(arr);


//tap9
//static int FindMin(int[] arr)
//{
//    int min = arr[0];
//    for (int i = 0; i  arr.Length; i++)
//    {
//        if (arr[i]  min)
//            min = i;
//}
//{
//    return min;
//}

//}
//int[] nums = { 2, 3, 4, 1 };
//int min = FindMin(nums);
//Console.WriteLine(min);


//tap12
//static int FindPositiveNums(int[] arr)
//{
//    int count = 0;
//    for (int i = 0; i  arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            count++
//        }
//    }
//}
//void showpositivenums(int num)
//{
//    Console.WriteLine(num);
//}
//int[] nums = [2, 3, 4, 5, 6, 7, 8];
//showpositivenums(FindPositiveNums(nums));


//task1 tekrarlar
//void ShowEvenNumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }
//}

//int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//ShowEvenNumbers(arr);

//void ShowEvenOfNumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }
//}
//int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 22 };
//ShowEvenOfNumbers(arr);


//void ShowEvenOfnumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//;
//    }
//}
//int[] arr = { 11, 23, 88, 2, 3, 1, 4, 6, 8, 9, 0, };
//ShowEvenOfnumbers(arr);


//tap3 tekrar
//void PrintMinAndMax(int[] numbers)
//{
//    int min = numbers[0];
//    int max = numbers[0];

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < min)
//        {
//            min = numbers[i];
//        }

//        if (numbers[i] > max)
//        {
//            max = numbers[i];
//        }
//    }

//   
//}

//int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//PrintMinAndMax(numbers);

//void ShowEvenNumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//;
//    }
//;
//}
//int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11, 15, 17 };
//ShowEvenNumbers(arr);


//void ShowevenNumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] % 2 == 0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }
//}
//int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11, 12, 13, 15, 19, 22 };
//ShowevenNumbers(arr);



//void ShowMinAndMax(int[] numbers)
//{
//    int min = numbers[0];
//    int max = numbers[0];

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < min)
//            min = numbers[i];

//        if (numbers[i] > max)
//            max = numbers[i];
//    }

//    Console.WriteLine($"En boyuk element: {max}, en kicik element: {min}");
//}

//int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
//ShowMinAndMax(numbers);

//void ShowMinAndMax(int[] numbers)
//{
//    int min = numbers[0];
//    int max = numbers[0];
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < min)
//            min = numbers[i];

//        if (numbers[i] > max)
//            max = numbers[i];
//    }
//    Console.WriteLine($"en boyuk element {max}, en kicik element {min}");
//}

//int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
//ShowMinAndMax(numbers);

//void ShowMinAndMax(int[] numbers)
//{
//    int min = numbers[0];
//    int max = numbers[0];
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] < min)
//            min = numbers[i];

//        if (numbers[i] > max)
//            max = numbers[i];
//    }
//    Console.WriteLine($"en boyuk elemet {max}, en kicik element {min}")
//;
//}
//int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
//ShowMinAndMax(numbers);

//int ResultOfNumbers(int[] arr)
//{
//    int res = 1;
//    foreach (int item in arr)
//    {
//        res *= item;
//    }
//    return res;
//}
//int[] nums = { 2, 3, 4, 5, 8, 9 };
//Console.WriteLine(ResultOfNumbers(nums));

//int ResultOfNumbers(int[] arr)
//{
//    int res = 1;
//    foreach (int item in arr)
//    {
//        res *= item;
//    }
//    return res;
//}
//int[] nums = { 2, 3, 4, 5, 6, 7, 8 };
//Console.WriteLine(ResultOfNumbers(nums));


//int ArraysMaxAndMin(int[] arr, int[] arr2)
//{
//    int max = arr[0];
//    int min = arr2[0];

//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i] > max)
//        {
//            max = arr[i]; 
//        }
//        else
//        if (arr2[i]< min)
//        {
//            min = arr2[i];
//        }
//    }
//    int result = min * max;
//    return result;
//;
//}
//int[] arr = [3, 5, 8, 11];
//int[] arr2 = [2, 5, 7, 12];

//Console.WriteLine(ArraysMaxAndMin(arr, arr2));


//int ArrayMinAndMax(int[] arr, int[] arr2)
//{
//    int max = arr[0];
//    int min = arr2[0];

//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i] > max)
//        {
//            max = arr[i];
//        }
//        else
//        if (arr2[i] < min)
//        {
//            min = arr2[i];
//        }

//    }
//    int result = min * max;
//    return result;
//}
//int[] arr = [6, 7, 8];
//int[] arr2 = [12, 14, 15];

//Console.WriteLine(ArrayMinAndMax(arr, arr2));

//string address = "yusif";
//for (int i = 0; i < address.Length; i++)
//{
//    Console.WriteLine(address[i]);
//}


//string address = "qebelebaki";
//Console.WriteLine(address.Substring(0, 6));


//int[] nums = { 2, 3, 5, 7 };

//Array.Sort(nums);   
//Array.Reverse(nums); 

//foreach (var item in nums)
//{
//    Console.WriteLine(item);
//}

//int[] nums = { 2, 3, 5, 7 };
//Array.Sort(nums);
//Array.Reverse(nums);
//foreach (var item in nums)
//{
//    Console.WriteLine(item);
//}

//static bool checktext(string[] text, string name)
//{
//    foreach (var item in text)
//    {
//        if (item == name)
//        {
//            return true;
//        }
//        return false;
//    }
//}
//string[] text = { "salam", "sagol", "kitab", "yusif" };
//Console.WriteLine(checktext(text, "yusif"));


//int FindEvenArray(int[] arr)
//{
//    int Count = 0;
//    var result = Array.FindAll(arr, i => i % 2 == 0);

//    foreach (var item in result)
//    {
//        Count++;
//    }
//    return Count;
//}

//Console.WriteLine(FindEvenArray([2, 3, 4, 5, 6]));


//int FindOfNumbers(int[] nums)
//{
//    int res= 1;
//    var datas = Array.FindAll(nums, n => n >= 1 && n <= 20);

//    foreach (var item in datas)
//    {
//        res *= item;
//    }
//    return res;
//}
//Console.WriteLine(FindOfNumbers([6, 8, 9, 11, 22, 45]));




//static void ReplaceWordsToUpper(string[] arr)
//{

//    for (int i = 0; i < arr.Length; i++)
//    {
//        arr[i] = arr[i].ToUpper();
//    }

//    foreach (var item in arr)
//    {
//        Console.WriteLine(item);
//    }
//}

//string[] names = ["Yusif", "Ali", "Elcin"];


//ReplaceWordsToUpper(names);

//static void ShowWordForList(string[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i].StartsWith("u"))
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }

//}

//ShowWordForList(["ulduz", "ali", "yusif", "ugur"]);
//static bool checktext(string[] text, string name)
//{
//    foreach (var item in text)
//    {
//        if (item == name)
//        {
//            return true;
//        }
//        return false;
//    }
//}
//string[] text = { "salam", "sagol", "kitab", "yusif" };
//Console.WriteLine(checktext(text, "yusif"));

//9cu tap
//int FindEvenArray(int[] arr)
//{
//    int Count = 0;
//    var result = Array.FindAll(arr, i => i % 2 == 0);

//    foreach (var item in result)
//    {
//        Count++;
//    }
//    return Count;
//}

//Console.WriteLine(FindEvenArray([2, 3, 4, 5, 6]));

//10cu tap
//int FindOfNumbers(int[] nums)
//{
//    int res= 1;
//    var datas = Array.FindAll(nums, n => n >= 1 && n <= 20);

//    foreach (var item in datas)
//    {
//        res *= item;
//    }
//    return res;
//}
//Console.WriteLine(FindOfNumbers([6, 8, 9, 11, 22, 45]));



//1ci tap
//static void ReplaceWordsToUpper(string[] arr)
//{

//    for (int i = 0; i < arr.Length; i++)
//    {
//        arr[i] = arr[i].ToUpper();
//    }

//    foreach (var item in arr)
//    {
//        Console.WriteLine(item);
//    }
//}

//string[] names = ["Yusif", "Ali", "Elvin"];

//ReplaceWordsToUpper(names);

//2ci tap
//static void ShowWordForList(string[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i].StartsWith("u"))
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }

//}

//ShowWordForList(["ulduz", "ali", "yusif", "ugur"]);


//3cu tap
//static string FindLongestWord(string[] arr)
//{
//    string longest = arr[0];

//    foreach (var item in arr)
//    {
//        if (item.Length > longest.Length)
//        {
//            longest = item;
//        }
//    }

//    return longest;
//}

//Console.WriteLine(FindLongestWord(["ali", "yusif", "elchin","azerbaycan"]));


//4cu tap
//static void ReplaceErrorWithSuccess(string[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i].Contains("error"))
//        {
//            arr[i] = arr[i].Replace("error", "success");
//        }
//    }

//    foreach (var item in arr)
//    {
//        Console.WriteLine(item);
//    }
//}
//string[] arr = { "no error", "fatal error", "no problem" };
//ReplaceErrorWithSuccess(arr);

//5ci tap
//static int CountWordsWithE(string[] arr)
//{
//    int count = 0;

//    foreach (var word in arr)
//    {
//        if (word.Contains('e'))  
//        {
//            count++;  
//        }
//    }

//    return count;
//}
//string[] words = { "elvin", "ali", "test", "yusif" };
//Console.WriteLine(CountWordsWithE(words));

//6ci tap;
//static void ShowLongWords(string[] arr)
//{
//    foreach (var word in arr)
//    {
//        if (word.Length > 5)  
//        {
//            Console.WriteLine(word);
//        }
//    }
//}
//string[] words = { "ulvi", "azerbaycan", "kitab", "referendum" };
//ShowLongWords(words);

//tap8
//static void AddExclamation(string[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        arr[i] += "!"; 
//    }

//    foreach (var word in arr)
//    {
//        Console.WriteLine(word);
//    }
//}

//string[] names = { "revan", "yusif", "ulvi" };
//AddExclamation(names);





