using System;
using System.Collections.Generic;

namespace StudentManagement
{
    public enum Grade { Fail, Good, VeryGood, Excellent }

    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Governorate { get; set; }
        public float Test1 { get; set; }
        public float Test2 { get; set; }
        public float Total { get; set; }
        public Grade Evaluation { get; set; }

        public void CalculateTotal()
        {
            Total = (Test1 + Test2) / 2;
            if (Total >= 90) Evaluation = Grade.Excellent;
            else if (Total >= 80) Evaluation = Grade.VeryGood;
            else if (Total >= 60) Evaluation = Grade.Good;
            else Evaluation = Grade.Fail;
        }

        public override string ToString()
        {
            return $"ID: {ID} | Name: {Name} | Gov: {Governorate} | Total: {Total} | Grade: {Evaluation}";
        }
    }

    public class Node
    {
        public Student Data;
        public Node Next;
        public Node Prev;
        public Node(Student s) { Data = s; }
    }

    public class DoublyLinkedList
    {
        private Node head;
        private Node tail;

        public void InsertFront(Student s)
        {
            Node newNode = new Node(s);
            if (head == null) head = tail = newNode;
            else { newNode.Next = head; head.Prev = newNode; head = newNode; }
        }

        public void InsertEnd(Student s)
        {
            Node newNode = new Node(s);
            if (tail == null) head = tail = newNode;
            else { newNode.Prev = tail; tail.Next = newNode; tail = newNode; }
        }

        public void SearchRecursive(Node current, float targetScore)
        {
            if (current == null) return;
            if (current.Data.Total == targetScore) Console.WriteLine(current.Data);
            SearchRecursive(current.Next, targetScore);
        }

        public void StartSearch(float score) => SearchRecursive(head, score);

        public void SortByName()
        {
            if (head == null) return;
            bool swapped;
            do
            {
                swapped = false;
                Node current = head;
                while (current.Next != null)
                {
                    if (string.Compare(current.Data.Name, current.Next.Data.Name) > 0)
                    {
                        Student temp = current.Data;
                        current.Data = current.Next.Data;
                        current.Next.Data = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        public void SortByScore()
        {
            if (head == null) return;
            bool swapped;
            do
            {
                swapped = false;
                Node current = head;
                while (current.Next != null)
                {
                    if (current.Data.Total > current.Next.Data.Total)
                    {
                        Student temp = current.Data;
                        current.Data = current.Next.Data;
                        current.Next.Data = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        public void DeleteByID(int id)
        {
            Node current = head;
            while (current != null)
            {
                if (current.Data.ID == id)
                {
                    if (current.Prev != null) current.Prev.Next = current.Next;
                    else head = current.Next;
                    if (current.Next != null) current.Next.Prev = current.Prev;
                    else tail = current.Prev;
                    Console.WriteLine("Student deleted successfully.");
                    return;
                }
                current = current.Next;
            }
            Console.WriteLine("Student not found.");
        }

        public void DisplayAll()
        {
            Node current = head;
            if (current == null) Console.WriteLine("List is empty.");
            while (current != null) { Console.WriteLine(current.Data); current = current.Next; }
        }

        public void DisplayHighScores(float threshold = 85.0f)
        {
            Node current = head;
            while (current != null) { if (current.Data.Total > threshold) Console.WriteLine(current.Data); current = current.Next; }
        }
    }

    class Program
    {
        static Student InputStudent()
        {
            Student s = new Student();
            Console.Write("Enter ID: "); s.ID = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: "); s.Name = Console.ReadLine();
            Console.Write("Enter Governorate: "); s.Governorate = Console.ReadLine();
            Console.Write("Enter Test 1: "); s.Test1 = float.Parse(Console.ReadLine());
            Console.Write("Enter Test 2: "); s.Test2 = float.Parse(Console.ReadLine());
            s.CalculateTotal();
            return s;
        }

        static void Main()
        {
            DoublyLinkedList list = new DoublyLinkedList();
            Console.WriteLine("--- Input 5 Students ---");
            for (int i = 0; i < 5; i++) list.InsertEnd(InputStudent());

            while (true)
            {
                Console.WriteLine("\n--- DLL Menu ---");
                Console.WriteLine("1. Sort by Name\n2. Sort by Score\n3. Search Score (Recursive)\n4. Add Front\n5. Add End\n6. High Scores (>85)\n7. Delete by ID\n8. Display All\n0. Exit");
                Console.Write("Choice: "); int choice = int.Parse(Console.ReadLine());
                if (choice == 0) break;
                switch (choice)
                {
                    case 1: list.SortByName(); list.DisplayAll(); break;
                    case 2: list.SortByScore(); list.DisplayAll(); break;
                    case 3: Console.Write("Enter Score: "); list.StartSearch(float.Parse(Console.ReadLine())); break;
                    case 4: list.InsertFront(InputStudent()); break;
                    case 5: list.InsertEnd(InputStudent()); break;
                    case 6: list.DisplayHighScores(); break;
                    case 7: Console.Write("Enter ID: "); list.DeleteByID(int.Parse(Console.ReadLine())); break;
                    case 8: list.DisplayAll(); break;
                }
            }
        }
    }
}
