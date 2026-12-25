using System;

namespace _9103_question
{
    internal class Program
    {
        // סעיף א': O(n)
        public static bool IsSingleHill(Node<int> lst)
        {
            // TODO: Write your solution here
            return false;
        }

        // סעיף ב': O(n^2)
        public static Node<int> LastHillStart(Node<int> lst)
        {
            // TODO: Write your solution here
            return null;
        }

        // פעולות עזר לבדיקה
        public static Node<int> ArrToList(int[] arr)
        {
            if (arr.Length == 0)
                return null;

            Node<int> head = new Node<int>(arr[0]);
            Node<int> tail = head;
            for (int i = 1; i < arr.Length; i++)
            {
                tail.SetNext(new Node<int>(arr[i]));
                tail = tail.GetNext();
            }
            return head;
        }

        public static void PrintList(Node<int> lst)
        {
            Console.Write("lst -> ");
            Node<int> curr = lst;
            while (curr != null)
            {
                Console.Write(curr.GetValue() + " -> ");
                curr = curr.GetNext();
            }
            Console.WriteLine("null");
        }

        public static void TestIsSingleHill(int[] arr, bool expected)
        {
            Node<int> lst = ArrToList(arr);
            PrintList(lst);
            bool actual = IsSingleHill(lst);
            Console.WriteLine("Expected: " + expected + ", Actual: " + actual);
            Console.WriteLine();
        }

        public static void TestLastHillStart(int[] arr, string expected)
        {
            Node<int> lst = ArrToList(arr);
            PrintList(lst);
            Node<int> actual = LastHillStart(lst);
            string actualStr = "null";
            if (actual != null)
                actualStr = actual.GetValue().ToString();

            Console.WriteLine("Expected: " + expected + ", Actual: " + actualStr);
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Part A: IsSingleHill ===");
            TestIsSingleHill(new int[] { 2, 5, 9, 7, 3 }, true);
            TestIsSingleHill(new int[] { 1, 8, 2 }, true);
            TestIsSingleHill(new int[] { 1, 4, 8 }, false);
            TestIsSingleHill(new int[] { 9, 5, 2 }, false);
            TestIsSingleHill(new int[] { 2, 6, 4, 7 }, false);
            TestIsSingleHill(new int[] { 2, 5, 5, 3 }, false);
            TestIsSingleHill(new int[] { 5 }, false);
            TestIsSingleHill(new int[] { }, false);

            Console.WriteLine("=== Part B: LastHillStart ===");
            TestLastHillStart(new int[] { 2, 5, 9, 7, 3 }, "5");
            TestLastHillStart(new int[] { 1, 8, 2 }, "1");
            TestLastHillStart(new int[] { 1, 2, 3, 4, 2 }, "3");
            TestLastHillStart(new int[] { 2, 6, 4, 7 }, "null");
            TestLastHillStart(new int[] { 1, 4, 8 }, "null");
            TestLastHillStart(new int[] { 9, 5, 2 }, "null");
        }
    }
}