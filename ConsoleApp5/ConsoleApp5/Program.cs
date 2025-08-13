using System;
using System.Collections;
using System.Collections.Generic;

namespace ConsoleApp5
{
    internal class Program

    {

         static void OptimizedBubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }

    static void PrintArray(int[] arr)
    {
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }

        static void ReverseArrayListInPlace(ArrayList list)
        {
            int i = 0;
            int j = list.Count - 1;

            while (i < j)
            {
                // Swap elements at i and j
                object temp = list[i];
                list[i] = list[j];
                list[j] = temp;

                i++;
                j--;
            }
        }

        static void PrintArrayList(ArrayList list)
        {
            foreach (var item in list)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {


            #region 1
            //int[] data = { 64, 34, 25, 12, 22, 11, 90 };

            //Console.WriteLine("Original array:");
            //PrintArray(data);

            //OptimizedBubbleSort(data);

            //Console.WriteLine("Sorted array:");
            //PrintArray(data); 
            #endregion


            #region 2
            //ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Original ArrayList:");
            //PrintArrayList(myList);

            //ReverseArrayListInPlace(myList);

            //Console.WriteLine("Reversed ArrayList:");
            //PrintArrayList(myList);

            #endregion


            #region 3
            //string[] input = Console.ReadLine().Split();
            //int n = int.Parse(input[0]);
            //int q = int.Parse(input[1]);

            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //Array.Sort(arr);

            //for (int i = 0; i < q; i++)
            //{
            //    int x = int.Parse(Console.ReadLine());

            //    int count = CountGreaterThanX(arr, x);
            //    Console.WriteLine(count);


            #endregion


            #region 4

            //int n = int.Parse(Console.ReadLine());

            //string[] input = Console.ReadLine().Split();
            //int[] arr = Array.ConvertAll(input, int.Parse);

            //bool isPalindrome = true;

            //for (int i = 0; i < n / 2; i++)
            //{
            //    if (arr[i] != arr[n - 1 - i])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(isPalindrome ? "YES" : "NO");

            #endregion


            #region 5

            //Queue<int> myQueue = new Queue<int>();

            //myQueue.Enqueue(1);
            //myQueue.Enqueue(2);
            //myQueue.Enqueue(3);
            //myQueue.Enqueue(4);
            //myQueue.Enqueue(5);

            //Console.WriteLine("Original Queue:");
            //foreach (int item in myQueue)
            //{
            //    Console.Write(item + " ");
            //}

            //ReverseQueue(myQueue);

            //Console.WriteLine("\nReversed Queue:");
            //foreach (int item in myQueue)
            //{
            //    Console.Write(item + " ");
            //}




            #endregion


            #region 6

            //string input = "[()]{}}";  

            //if (IsBalanced(input))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");






            #endregion


            #region 7


            //int[] array = { 1, 2, 2, 3, 4, 4, 5, 1 };

            //Console.WriteLine("Original array:");
            //Console.WriteLine(string.Join(" ", array));

            //int[] uniqueArray = RemoveDuplicates(array);

            //Console.WriteLine("Array after removing duplicates:");
            //Console.WriteLine(string.Join(" ", uniqueArray));
            #endregion

            #region 8

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //Console.WriteLine("Original List:");
            //foreach (var item in numbers)
            //{
            //    Console.Write(item + " ");
            //}

            //RemoveOddNumbers(numbers);

            //Console.WriteLine("\nList after removing odd numbers:");
            //foreach (var item in numbers)
            //{
            //    Console.Write(item + " ");
            //}

            #endregion
            #region 9

            //Queue<object> queue = new Queue<object>();


            //queue.Enqueue(1);         
            //queue.Enqueue("Apple");    
            //queue.Enqueue(5.28);       

            //Console.WriteLine("Queue contents:");

            //foreach (var item in queue)
            //{
            //    Console.WriteLine($"{item} (Type: {item.GetType()})");
            //}
            #endregion

            #region 10

            //Stack<int> stack = new Stack<int>();

            //int[] valuesToPush = { 10, 20, 30, 40, 50, 60, 70 };
            //foreach (int val in valuesToPush)
            //{
            //    stack.Push(val);
            //}

            //Console.Write("Enter the target integer to search: ");
            //if (int.TryParse(Console.ReadLine(), out int target))
            //{
            //    SearchTargetInStack(stack, target);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input! Please enter an integer.");
            //}


            #endregion

            #region 11

            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };

            //List<int> intersection = IntersectArrays(arr1, arr2);

            //Console.WriteLine("Intersection:");
            //Console.WriteLine("[" + string.Join(", ", intersection) + "]");



            #endregion

            #region 12


            //ArrayList arr = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;

            //ArrayList sublist = FindSublistWithSum(arr, target);

            //if (sublist.Count > 0)
            //    Console.WriteLine("[" + string.Join(", ", sublist.ToArray()) + "]");
            //else
            //    Console.WriteLine("No sublist found with the target sum.");

            #endregion


            #region 13

            //Queue<int> queue = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            //int k = 3;

            //Console.WriteLine("Original queue:");
            //Console.WriteLine(string.Join(", ", queue));

            //ReverseFirstKElements(queue, k);

            //Console.WriteLine("Queue after reversing first K elements:");
            //Console.WriteLine(string.Join(", ", queue));



            #endregion




        }


        static void ReverseFirstKElements(Queue<int> queue, int k)
        {
            if (queue.Count == 0 || k > queue.Count || k <= 0)
                return;

            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            int size = queue.Count;
            for (int i = 0; i < size - k; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }

        static ArrayList FindSublistWithSum(ArrayList list, int target)
        {
            int start = 0, currentSum = 0;
            ArrayList result = new ArrayList();

            for (int end = 0; end < list.Count; end++)
            {
                currentSum += (int)list[end];

                while (currentSum > target && start <= end)
                {
                    currentSum -= (int)list[start];
                    start++;
                }

                if (currentSum == target)
                {
                    for (int i = start; i <= end; i++)
                    {
                        result.Add(list[i]);
                    }
                    return result;
                }
            }

            return result;
        }



        static List<int> IntersectArrays(int[] arr1, int[] arr2)
        {
            Dictionary<int, int> counts = new Dictionary<int, int>();
            List<int> result = new List<int>();

            foreach (int num in arr1)
            {
                if (counts.ContainsKey(num))
                    counts[num]++;
                else
                    counts[num] = 1;
            }

            foreach (int num in arr2)
            {
                if (counts.ContainsKey(num) && counts[num] > 0)
                {
                    result.Add(num);
                    counts[num]--;
                }
            }

            return result;
        }


        static void SearchTargetInStack(Stack<int> stack, int target)
        {
            int count = 0;
            bool found = false;
            Stack<int> tempStack = new Stack<int>();

            while (stack.Count > 0)
            {
                int top = stack.Pop();
                count++;

                if (top == target)
                {
                    found = true;
                    stack.Push(top);
                    break;
                }
                else
                {
                    tempStack.Push(top);
                }
            }

            while (tempStack.Count > 0)
            {
                stack.Push(tempStack.Pop());
            }

            if (found)
                Console.WriteLine($"Target was found successfully and the count = {count}");
            else
                Console.WriteLine("Target was not found");
        }

        static void RemoveOddNumbers(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if ((int)list[i] % 2 != 0)
                {
                    list.RemoveAt(i);
                }
            }
        }

        static int[] RemoveDuplicates(int[] array)
        {
            HashSet<int> seen = new HashSet<int>();
            List<int> result = new List<int>();

            foreach (int num in array)
            {
                if (!seen.Contains(num))
                {
                    seen.Add(num);
                    result.Add(num);
                }
            }

            return result.ToArray();
        }
            static bool IsBalanced(string input)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in input)
            {
                if (ch == '(' || ch == '[' || ch == '{')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (stack.Count == 0)
                        return false;

                    char top = stack.Pop();

                    if ((ch == ')' && top != '(') ||
                        (ch == ']' && top != '[') ||
                        (ch == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }
            static void ReverseQueue(Queue<int> queue)
        {
            Stack<int> stack = new Stack<int>();

            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
        }
            static int CountGreaterThanX(int[] arr, int x)
        {
            int left = 0, right = arr.Length - 1;
            int index = arr.Length;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (arr[mid] > x)
                {
                    index = mid; 
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }

            return arr.Length - index;
        }
    }
}
