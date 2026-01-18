using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using static System.Net.Mime.MediaTypeNames;

namespace Reverse_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            int[] nums = [1, 2, 3, 1];
            //int[] nums = [1, 2, 3, 4];
            IsContainsDuplicate(nums);
            */

            /*
            string[] words = ["Hello", "Alaska", "Dad", "Peace"];
            PrintWordsFromKayboardRow(words);
            */

            /*
            int[] nums1 = [6, 5, 5]; //[1, 2, 3, 2, 2, 0];
            MajorityElement(nums1);
            */

            /*
            int[] nums1 = [1, 2, 3, 0, 0, 0];
            int m = 3;
            int[] nums2 = [2, 5, 6];
            int n = 3;
            Mergesortedarray(nums1, m, nums2, n);
            */

            /*
            Reverse_Sentence("Hello World Program");
           */

            /*
            string str = "Hello";
            ReverseString(str);

            */

            /*
            int[] nums = [1, 2, 0, 4, 5];
            MissingNumber(nums);
            */

            /* int[] nums = [1, 2, 2, 3, 4, 4, 5];
            Removeduplicate(nums); */


            /*  int[] nums = [1, 2, 4, 5];
            SecondHighestNo(nums); */


            /* FibonacciSeries(6);*/


            /* Palindrom("nitin"); */


            /* int[] nums = [1, 2, 4, 5];
            SumIndex(nums);*/


            /*  int[] nums = [1, 2, 4, 5];
            Console.WriteLine("Enter the at a position where you want to insert the elememnt.");
            int Target_Value = Convert.ToInt32(Console.ReadLine());
            SearchInsert(nums, Target_Value); */


            string s = Console.ReadLine();
            CharCount(s);/**/


            /* string s = Console.ReadLine();
            First_NonReapitingChar(s);*/

            /* int[] arr1 = { 1, 2, 3 };
            int[] arr2 = { 1,3, 4 };
            CommonElelement(arr1 , arr2);*/

            /*PrimeNumber(10, 30); */

            /* int[] arr1 = { 1, 2, 3 };
            ReversArray(arr1);
            /*  Printpattrn(11);*/


            /*int[] arr1 = { 1,4, 2, 5,3 };
            SortArray(arr1); */

            /*  string s = "listen";
            string str2 = "silent";
            StringAnagram(s, str2); */

            /* string s = "I am a man";
            RemoveSpace(s);*/

            /* int[] num = [9];
             Plusone(num) */
            /*
            int[] num = [2, 2, 1];
            sigleElementInArray(num);
            //int[] nums = [1, 2, 3, 1]; int k = 3;
            int[] nums = [1, 2, 3, 1, 2, 3]; int k = 2;
            DuplicateCheck(nums, k); */

        }

        #region Revers String
        public static void ReverseString(string strArray)
        {
            for (int i = strArray.Length - 1; i >= 0; i--)
            {
                Console.Write(strArray[i]);
            }
        }
        #endregion

        #region Revers the sentence
        public static void Reverse_Sentence(string s)
        {
            string word = "";
            string result = "";

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != ' ')
                {
                    word += s[i]; // build the word
                }
                else
                {
                    result = word + " " + result; // add word to front
                    word = "";
                }
            }

            // Add the last word
            result = word + " " + result;
            Console.WriteLine(result);
        }
        #endregion

        #region Missing No from Array
        public static void MissingNumber(int[] num)
        {
            int n = num.Length;
            int sumofarray = 0;
            int result = n * (n + 1) / 2;

            foreach (int i in num)
            {
                sumofarray += i;
            }
            Console.WriteLine($"Missing Number is: {result - sumofarray}");
        }
        #endregion

        #region Remove Duplicate from Array
        public static void Removeduplicate(int[] nums)
        {/*
            //Using HashSet Collection.
            HashSet<int> set = new HashSet<int>();

            foreach (int num in nums)
            {
                set.Add(num);
            }

            foreach(var i  in set)
            {
                Console.WriteLine($"{i}");
            }
            
            //Using LINQ
            int[] result1 = nums.Distinct().ToArray();
            
            //var result1  = from n in nums.Distinct()
                         // select n;
            foreach (var i  in result1)
            {
                Console.WriteLine($"{i}");
            }
            */
            //Without any built in method 
            int resultindex = 0;
            int[] result = new int[nums.Length];
            for (int i = 0; i < nums.Length; i++)
            {
                bool IsDuplicate = false;
                for (int j = 0; j < resultindex; j++)
                {
                    if (nums[i] == result[j])
                    {
                        IsDuplicate = true;
                        break;
                    }

                }


                if (!IsDuplicate)
                {
                    result[resultindex] = nums[i];
                    resultindex++;
                }
            }

            int[] finalResult = new int[resultindex];
            for (int i = 0; i < resultindex; i++)
            {
                finalResult[i] = result[i];
                Console.WriteLine(finalResult[i]);
            }

        }

        #endregion

        # region Find second highest number in array
        //Find second highest number in array
        public static void SecondHighestNo(int[] num)
        {
            #region Using Collection
            /*
            var seconhighest = num
                               .Distinct()
                               .OrderByDescending(x => x)
                               .Skip(1)
                               .FirstOrDefault();

            Console.WriteLine($"Second Highest No Is: {seconhighest}");
              */
            #endregion



            #region Using Loop
            /*
            //using loop
            for (int i = 0; i < num.Length; i++)
            {
                for (int j = 0; j < num.Length - 1; j++)
                {
                    if (num[j] > num[j + 1])
                    {

                        int temp;
                        temp = num[j];
                        num[j] = num[j + 1];
                        num[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine(num[num.Length - 2]);
          */
            #endregion
            #region Using two pointer variables
            int max = int.MinValue;
            int secondmax = int.MinValue;

            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] < max)
                {
                    if (num[i] > secondmax)
                    {
                        secondmax = num[i];
                    }
                }
                else if (num[i] > max)
                {
                    secondmax = max;
                    max = num[i];



                }
            }
            Console.WriteLine($"Second Highest No Is: {secondmax}");
            #endregion
        }
        #endregion

        #region Fibonacci Series
        //Fibonacci Series

        public static void FibonacciSeries(int num)
        {
            int next, a = 0, b = 1;
            Console.Write(a + " " + b + " ");
            for (int i = 0; i <= num; i++)
            {

                next = a + b;
                Console.Write(next + " ");
                a = b;
                b = next;

                //Console.WriteLine(next);
            }


        }
        #endregion

        #region Palindrome Check
        //Palindrome Check

        public static void Palindrom(string str)
        {
            char[] revstr = str.ToCharArray();
            char[] array = new char[revstr.Length];
            int j = 0;
            for (int i = revstr.Length - 1; i >= 0; i--)
            {
                array[j] = revstr[i];     //copying char in second array

                j++;                           //Incrementiong the varibale to append the next char
            }
            bool isPalindrome = true;
            for (int i = revstr.Length - 1; i >= 0; i--)
            {
                if (array[i] != revstr[i])
                {
                    isPalindrome = false;
                    break;

                }

            }

            if (isPalindrome)
            {
                Console.WriteLine("It is a palindrome.");
            }
            else
            {
                Console.WriteLine("It is not a palindrome.");
            }
        }
        //Given an integer array and a target value, return indices of two numbers that add up to the target.
        #endregion

        #region Show Index of sum of array element 
        public static void SumIndex(int[] arr)
        {
            Console.WriteLine("Enter the terget Value..");
            int targetvalue = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if ((arr[i] + arr[j]) == targetvalue)
                    {
                        Console.WriteLine($"The Index of the element which addition is : {targetvalue} = {i} {j}");
                    }
                }
            }
        }
        #endregion

        #region Search Element And insert element at appropriate position
        public static void SearchInsert(int[] arr, int TargetValue)
        {
            int Index = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] >= TargetValue)
                {
                    Index = i;
                    break;
                }
                if (i == arr.Length - 1)
                {
                    Index = arr.Length;

                }
            }
            Console.WriteLine($"you can insert element at : {Index}");

        }
        #endregion

        #region Count of Char in string
        public static void CharCount(string s)
        {
            #region using Collection
            /*
            Dictionary<char, int> dic = new Dictionary<char, int>();

            foreach (char c in s)
            {
                if (dic.ContainsKey(c))
                {
                    dic[c]++;
                }
                else
                {
                    dic[c] = 1;
                }
            }

            foreach (var c in dic)
            {
                Console.WriteLine($"{c.Key} ==> {c.Value}");
            }
            */
            #endregion

            #region  without built in Method

            char[] carray = s.ToCharArray();
            
            for (int i = 0; i < carray.Length; i++)
            {
                bool alreadyCounted = false;
                int count = 1;
                for (int j = 0; j < i; j++)
                {
                    if (carray[i] == carray[j])
                    {
                        alreadyCounted = true;
                        break;

                    }
                  
                }
                if (alreadyCounted)
                {
                    continue;
                }
               
                for (int k = i + 1; k < carray.Length; k++)
                {
                    if (carray[i] == carray[k])
                    {
                        count++;
                    }
                }
                Console.WriteLine(carray[i] + " : " + count);

            }
            #endregion
        }
        #endregion

        #region First Non Repeating Char in String
        public static void First_NonReapitingChar(string s)
        {
            Dictionary<char, int> dic = new Dictionary<char, int>();

            foreach (char c in s)
            {
                if (dic.ContainsKey(c))
                {
                    dic[c]++;
                }
                else
                {
                    dic[c] = 1;
                }
            }

            foreach (char c in s)
                if (dic[c] == 1)
                {
                    Console.WriteLine(c);
                }

        }
        #endregion

        #region CommonElement From Two Array
        public static void CommonElelement(int[] arr1, int[] arr2)

        {

            #region Using Without any built in method...
            /*
            int[] arr3 = new int[arr1.Length];
            int index = 0;
            for (int i = 0; i < arr1.Length; i++)
            {
                for (int j = 0; j < arr2.Length; j++)
                {
                    if (arr1[i] == arr2[j])
                    {
                        arr3[index] = arr1[i];
                        index++;
                    }
                }

            }
            for (int i = 0; i <index; ++i)
            {
                Console.Write(arr3[i] + " ");
            }
            */
            #endregion

            #region With LINQ
            /*
            var result = arr1.Intersect(arr2);
            foreach(var c in result)
            {
                Console.WriteLine(c);
            }
            */
            #endregion
            #region with Collection

            HashSet<int> set = new HashSet<int>(arr2);
            List<int> list = new List<int>();

            foreach (var c in arr1)
            {
                if (set.Contains(c))
                {
                    list.Add(c);
                }
            }

            foreach (var c in list)
            {
                Console.WriteLine(c);
            }
            #endregion
        }
        #endregion

        #region Find Prime Numbers in a Range
        public static void PrimeNumber(int startNo, int endno)
        {
            for (int i = startNo; i <= endno; i++)
            {
                bool prime = true;

                if (i <= 1) continue;

                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        prime = false;
                        break;
                    }
                }

                if (prime)
                {
                    Console.WriteLine(i);
                }
            }


        }
        #endregion

        #region Revers Array
        public static void ReversArray(int[] arr)
        {
            //Using Another menthod
            /* for(int i= arr.Length -1; i>=0;i--)
             {
                 Console.Write(arr[i] + " ");
             }
            */
            //Using two pointer array
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                int temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;
                left++;
                right--;
            }

            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }
        }
        #endregion

        #region Print Pattern Program
        public static void Printpattrn(int no)
        {
            for (int i = no - 1; i > 0; i--)
            {
                for (int j = i; j < no; j++)
                {
                    Console.Write("*");


                }
                Console.WriteLine();
            }

        }
        #endregion

        #region Sort an Array Without Using Built-in Sort
        static void SortArray(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }

            }
            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }
        }
        #endregion


        #region Check if Two Strings Are Anagrams
        public static void StringAnagram(string s, string s1)
        {
            bool Isanagram = true;
            Dictionary<char, int> dic = new Dictionary<char, int>();
            Dictionary<char, int> dic1 = new Dictionary<char, int>();
            if (s.Length != s1.Length)
            {
                Isanagram = false;
            }

            foreach (char c in s1)
            {
                if (dic.ContainsKey(c))
                {
                    dic[c]++;
                }
                else
                {
                    dic[c] = 1;
                }

            }
            foreach (char i in s)
            {
                if (dic1.ContainsKey(i))
                {
                    dic1[i]++;
                }
                else
                {
                    dic1[i] = 1;
                }

            }

            if (dic.Count != dic1.Count)
            {
                Isanagram = false;
            }

            foreach (var keyandval in dic)
            {
                if (!dic1.ContainsKey(keyandval.Key))
                {
                    Isanagram = false;
                }
                if (dic1[keyandval.Key] != keyandval.Value)   // frequency mismatch
                    Isanagram = false;
            }
            if (Isanagram)
            {
                Console.Write($"{s1} AND {s} Is a Anagram");

            }
            else
            {
                Console.Write($"{s1} AND {s} Is not a Anagram");
            }





        }
        #endregion

        #region Remove White Spaces From String
        public static void RemoveSpace(string s)
        {
            string str = "";
            foreach (char c in s)
            {
                if (c != ' ')
                {
                    str += c;
                }
            }


            Console.WriteLine(str);
        }

        #endregion

        #region Plus One
        public static void Plusone(int[] num)
        {
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] < 9)
                {
                    num[i] += 1;

                }
                num[i] = 0;
            }
            foreach (int i in num)
            {
                Console.Write(i + " ");
            }


        }
        #endregion

        #region Merge Sorted Array
        public static void Mergesortedarray(int[] num, int m, int[] num2, int n)
        {
            int[] a = new int[m + n];
            int index = 0;

            for (int i = 0; i < m; i++)
            {
                a[index] = num[i];
                index++;
            }

            for (int j = 0; j < n; j++)
            {
                a[index] = num2[j];
                index++;
            }

            for (int k = 0; k < a.Length; k++)
            {
                for (int l = 0; l < a.Length - 1; l++)
                {
                    if (a[l] > a[l + 1])
                    {
                        int temp = a[l];
                        a[l] = a[l + 1];
                        a[l + 1] = temp;
                    }
                }
            }
            foreach (int l in a)
            {
                Console.Write(l + " ");
            }


        }
        #endregion

        #region  Majority Element

        public static void MajorityElement(int[] nums)
        {
            /*
            int count = 0;
            int candidate = 0;
            foreach (int num in nums)
            {
                if (count == 0)
                {
                    candidate = num;
                }
                count += (num == candidate) ? 1 : -1;
            }
            Console.WriteLine($"Majority Element is: {candidate}");
            */
            Dictionary<int, int> dic = new Dictionary<int, int>();
            int Maxvalue = int.MinValue;
            int MaxKey = 0;
            foreach (int num in nums)
            {
                if (dic.ContainsKey(num))
                {
                    dic[num] += 1;
                }
                else
                {
                    dic[num] = 1;
                }
            }
            foreach (var kvp in dic)
            {
                if (kvp.Value > Maxvalue)
                {
                    Maxvalue = kvp.Value;
                    MaxKey = kvp.Key;

                }
            }
            Console.WriteLine($"Majority Element is: {MaxKey}");

        }
        #endregion

        #region Keyboard Row
        public static void PrintWordsFromKayboardRow(string[] str)
        {
            string FirstRow = "qwertyuiop";
            string secondrow = "asdfghjkl";
            string thirdrow = "zxcvbnm";
           
            foreach (string s in str)
            {
                string toconvertlowe = s.ToLower();
                if (toconvertlowe.All(c => FirstRow.Contains(c)) ||
                    toconvertlowe.All(c => secondrow.Contains(c)) ||
                    toconvertlowe.All(c => thirdrow.Contains(c)))
                {
                    Console.WriteLine(s);
                }

            }

            //Alternative Approach
            List<string> result = new List<string>();
            foreach (string s in str)
            {
                result.Add(s.ToLower());
            }
            foreach (string s in result)
            {
                if (s.All(s => FirstRow.Contains(s)) ||
                     s.All(s => secondrow.Contains(s)) ||
                     s.All(s => thirdrow.Contains(s)))
                {
                    Console.WriteLine(s);
                }
            }
        }
        #endregion

        #region Contains Duplicate
        public static void IsContainsDuplicate(int[] array)
        {
            bool IsDuplicate = false;

            Dictionary<int, int> dic = new Dictionary<int, int>();
            foreach (int s in array)
            {
                if (dic.ContainsKey(s))
                {
                    IsDuplicate = true;
                }
                else
                {
                    dic[s] = 1;
                }
            }



            if (IsDuplicate)
            {
                Console.WriteLine("Array contains duplicate element.");
            }
            else
            {
                Console.WriteLine("Array does not contains duplicate element.");
            }
        }
        #endregion

        #region Given a non-empty array of integers nums, every element appears twice except for one. Find that single one
        public static void sigleElementInArray(int[] nums)
        {
            Dictionary<int, int> Data = new Dictionary<int, int>();
            foreach (int i in nums)
            {
                if (Data.ContainsKey(i))
                {
                    Data[i] += 1;
                }
                else
                {
                    Data[i] = 1;
                }
                
               
            }
            foreach (var kvp in Data)
            {
                if (kvp.Value == 1)
                {
                    Console.WriteLine($"Single Element in Array is: {kvp.Key}");
                }
            }
        }
        #endregion

        public static void DuplicateCheck(int[] nums, int k)
        {
            bool Isdistinctindex = false;
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] == nums[j])        // same value
                    {
                        if (j - i <= k)            // index difference <= k
                        {
                            Isdistinctindex= true;
                        }
                    }
                }
            }

          
            Console.WriteLine(Isdistinctindex);
        }
           
    }
}
