namespace ICE_Task1
{
    using System;
    internal class Program
    {
        /*
          Website used: https://www.w3schools.com/cs/index.php
          Was used for initial brainstorming of ideas to resolve the problem
        */
        static void Main(string[] args)
        {
            Console.Write("Please enter your full name: ");
            var student_name = Console.ReadLine();

            Console.Write("Enter score 1 (out of 100) :");
            var score1 = Console.ReadLine();
            Console.Write("Enter score 2 (out of 100) :");
            var score2 = Console.ReadLine();
            Console.Write("Enter score 3 (out of 100) :");
            var score3 = Console.ReadLine();

            var average = (int.Parse(score1) + int.Parse(score2) + int.Parse(score3)) / 3;

            Char Grade;
            switch(average)
            {
                case >=90 : Grade = 'A';
                    break;
                case >= 80: Grade = 'B';
                    break;
                case >= 70: Grade = 'C';
                    break;
                case >= 60 : Grade = 'D';
                    break;
                default: Grade = 'F';
                    break;
            }


            int spacePos = student_name.IndexOf(" "); 
            string student_surname = student_name.Substring(spacePos);
            student_name = student_name.Remove(spacePos);

            //student_name = student_name[0].ToUpper();
            //student_surname = student_surname[0].ToUpper();
            //Code was attempted but was unsuccessfull

            Console.WriteLine();
            Console.WriteLine("Student name : " + student_name + student_surname);
            Console.WriteLine("Scores: " + score1 + ", " +  score2 + ", " + score3 + "%");
            Console.WriteLine("Average Score: " + average);
            Console.WriteLine("Final Grade : " + Grade);

        }
    }
}
