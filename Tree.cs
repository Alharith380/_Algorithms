using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementBST
{
    public enum Grade { Fail, Pass, Good, VeryGood, Excellent }

    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Governorate { get; set; }
        public float Test1 { get; set; }
        public float Test2 { get; set; }
        public float Total { get; set; }
        public bool Attendance { get; set; }
        public Grade Evaluation { get; set; }

        public void CalculateTotal()
        {
            Total = (Test1 + Test2) / 2;
            if (Total < 50) Evaluation = Grade.Fail;
            else if (Total < 65) Evaluation = Grade.Pass;
            else if (Total < 75) Evaluation = Grade.Good;
            else if (Total < 85) Evaluation = Grade.VeryGood;
            else Evaluation = Grade.Excellent;
        }

        public override string ToString()
        {
            return $"ID: {ID} | Name: {Name} | Gov: {Governorate} | Total: {Total} | Grade: {Evaluation} | Attendance: {(Attendance ? "Yes" : "No")}";
        }
    }

    public class TreeNode
    {
        public Student Data;
        public TreeNode Left;
        public TreeNode Right;
        public TreeNode(Student s) { Data = s; }
    }

    public class BinarySearchTree
    {
        private TreeNode root;

        // إضافة طالب
        public void Insert(Student s) => root = InsertRecursive(root, s);

        private TreeNode InsertRecursive(TreeNode node, Student s)
        {
            if (node == null) return new TreeNode(s);
            if (s.ID < node.Data.ID) node.Left = InsertRecursive(node.Left, s);
            else if (s.ID > node.Data.ID) node.Right = InsertRecursive(node.Right, s);
            else
                Console.WriteLine("Warning: Duplicate ID, student not added.");
            return node;
        }

        // عرض جميع الطلاب InOrder
        public void DisplayInOrder() => InOrderRecursive(root);

        private void InOrderRecursive(TreeNode node)
        {
            if (node == null) return;
            InOrderRecursive(node.Left);
            Console.WriteLine(node.Data);
            InOrderRecursive(node.Right);
        }

        // البحث بالدرجة (تكراري)
        public void SearchByScoreRecursive(TreeNode node, float score)
        {
            if (node == null) return;
            if (node.Data.Total == score) Console.WriteLine(node.Data);
            SearchByScoreRecursive(node.Left, score);
            SearchByScoreRecursive(node.Right, score);
        }

        public void StartSearchByScore(float score) => SearchByScoreRecursive(root, score);

        // البحث بالـ ID
        public void SearchByIDRecursive(TreeNode node, int id)
        {
            if (node == null) return;
            if (node.Data.ID == id) { Console.WriteLine(node.Data); return; }
            SearchByIDRecursive(node.Left, id);
            SearchByIDRecursive(node.Right, id);
        }

        public void StartSearchByID(int id) => SearchByIDRecursive(root, id);

        // عرض الطلاب بمحصلة > threshold
        public void DisplayHighScoresRecursive(TreeNode node, float threshold)
        {
            if (node == null) return;
            DisplayHighScoresRecursive(node.Left, threshold);
            if (node.Data.Total > threshold) Console.WriteLine(node.Data);
            DisplayHighScoresRecursive(node.Right, threshold);
        }

        public void StartHighScores() => DisplayHighScoresRecursive(root, 85.0f);

        // عرض الطلاب بدون حضور
        public void DisplayNoAttendance(TreeNode node)
        {
            if (node == null) return;
            DisplayNoAttendance(node.Left);
            if (!node.Data.Attendance) Console.WriteLine(node.Data);
            DisplayNoAttendance(node.Right);
        }

        public void StartNoAttendance() => DisplayNoAttendance(root);

        // حذف طالب
        public void DeleteByID(int id) => root = DeleteRecursive(root, id);

        private TreeNode DeleteRecursive(TreeNode node, int id)
        {
            if (node == null) return null;
            if (id < node.Data.ID) node.Left = DeleteRecursive(node.Left, id);
            else if (id > node.Data.ID) node.Right = DeleteRecursive(node.Right, id);
            else
            {
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;
                node.Data = MinValue(node.Right);
                node.Right = DeleteRecursive(node.Right, node.Data.ID);
            }
            return node;
        }

        private Student MinValue(TreeNode node)
        {
            Student min = node.Data;
            while (node.Left != null) { node = node.Left; min = node.Data; }
            return min;
        }

        // فرز وعرض حسب الاسم أو المحصلة
        private void CollectStudents(TreeNode node, List<Student> list)
        {
            if (node == null) return;
            CollectStudents(node.Left, list);
            list.Add(node.Data);
            CollectStudents(node.Right, list);
        }

        public void SortAndDisplay(bool byName)
        {
            List<Student> students = new List<Student>();
            CollectStudents(root, students);
            var sorted = byName ? students.OrderBy(s => s.Name) : students.OrderBy(s => s.Total);
            foreach (var s in sorted) Console.WriteLine(s);
        }

        // التحقق من الاسم المكرر وإضافة 1
        public string CheckDuplicateName(string name)
        {
            List<Student> students = new List<Student>();
            CollectStudents(root, students);
            int count = students.Count(s => s.Name == name);
            return count > 0 ? name + "1" : name;
        }
    }

    class Program
    {
        static Student InputStudent(BinarySearchTree tree)
        {
            Student s = new Student();
            Console.Write("Enter ID: "); s.ID = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: "); s.Name = tree.CheckDuplicateName(Console.ReadLine());
            Console.Write("Enter Governorate: "); s.Governorate = Console.ReadLine();
            Console.Write("Enter Test 1: "); s.Test1 = float.Parse(Console.ReadLine());
            Console.Write("Enter Test 2: "); s.Test2 = float.Parse(Console.ReadLine());
            Console.Write("Attendance (1 = Yes, 0 = No): "); s.Attendance = Console.ReadLine() == "1";
            s.CalculateTotal();
            return s;
        }

        static void Main()
        {
            BinarySearchTree tree = new BinarySearchTree();
            Console.WriteLine("--- Input 5 Students ---");
            for (int i = 0; i < 5; i++) tree.Insert(InputStudent(tree));

            while (true)
            {
                Console.WriteLine("\n--- BST Menu ---");
                Console.WriteLine("1. Sort by Name\n2. Sort by Score\n3. Search Score (Recursive)\n4. Search by ID\n5. Add Student\n6. High Scores (>85)\n7. Display Students without Attendance\n8. Delete by ID\n9. Display All (by ID)\n0. Exit");
                Console.Write("Choice: "); int choice = int.Parse(Console.ReadLine());
                if (choice == 0) break;
                switch (choice)
                {
                    case 1: tree.SortAndDisplay(true); break;
                    case 2: tree.SortAndDisplay(false); break;
                    case 3: Console.Write("Enter Score: "); tree.StartSearchByScore(float.Parse(Console.ReadLine())); break;
                    case 4: Console.Write("Enter ID: "); tree.StartSearchByID(int.Parse(Console.ReadLine())); break;
                    case 5: tree.Insert(InputStudent(tree)); break;
                    case 6: tree.StartHighScores(); break;
                    case 7: tree.StartNoAttendance(); break;
                    case 8: Console.Write("Enter ID: "); tree.DeleteByID(int.Parse(Console.ReadLine())); break;
                    case 9: tree.DisplayInOrder(); break;
                }
            }
        }
    }
}
