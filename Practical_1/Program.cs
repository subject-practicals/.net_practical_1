using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace practical_1
{
    internal class Program
    {
        class Student
        {
            //public DataMisalignedException members
            public int AdminsionNumber;
            public string StudentName;
            public string Course;
            public double Percentage;
            public int Semester;
            public string Stream;
            public bool isEligiable = false;

            //private Data Members
            public double Fees;
            public bool IsScholarshipEligible;

            //Constant Data Members
            private const double ScholarshipRate = 0.10;

            //Default constructor
            public Student(){
                Console.WriteLine("--------------------------------------"); 
                Console.WriteLine("Student Adminsion System");
                Console.WriteLine("--------------------------------------");

                //defaylt values
                Course = "Computer Engineering";
                Semester = 5;
                Console.WriteLine("Student Object created Successfully");
                Console.WriteLine();               
            }

            //method to accept student details
            public void AcceptDetails()
            {
                Console.WriteLine("Enter Adminsion Number: ");
                AdminsionNumber = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Student Name: ");
                StudentName = Console.ReadLine();
                Console.WriteLine("Enter Course: ");
                Course = Console.ReadLine();
                Console.WriteLine("Enter Semester: ");
                Semester = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Fees: ");
                Fees = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Student 12th Percentage: ");
                Percentage = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter E if you choose Science in 12th \n Enter C if you choose Comerce in 12th \n Enter A if you choose Arts in12th :");
                Stream = Console.ReadLine();
                if((Stream == "E" || Stream == "e") && (Percentage >= 55))
                {
                    isEligiable = true;
                }
            }

            //Method to check scholarship eligibility
            public void CheckScholarshipEligibility()
            {
                if (Fees > 100000 && (Stream == "E" || Stream == "e") )
                {
                    IsScholarshipEligible = true;
                    Console.WriteLine("Student is eligible for scholarship.");
                }
                else
                {
                    IsScholarshipEligible = false;
                    Console.WriteLine("Student is not eligible for scholarship.");
                }
            }

                // Method to display student details
                public void DisplayDetails()
                {

                if (isEligiable = true)
                {
                    double FinalFees = Fees;
                    if (IsScholarshipEligible)
                    {
                        FinalFees = Fees - (Fees * ScholarshipRate);

                    }
                    Console.WriteLine("--------------------------------------");
                    Console.WriteLine("Student Details");
                    Console.WriteLine("--------------------------------------");
                    Console.WriteLine("Adminsion Number: " + AdminsionNumber);
                    Console.WriteLine("Student Name: " + StudentName);
                    Console.WriteLine("Course: " + Course);
                    Console.WriteLine("Semester: " + Semester);
                    Console.WriteLine("Fees: " + Fees);
                    Console.WriteLine("Scholarship Eligibility: " + IsScholarshipEligible);
                    Console.WriteLine("Scholarship Amount: " + (Fees * ScholarshipRate));
                    Console.WriteLine("Final Fees after Scholarship: " + FinalFees);
                }
                else { 
                    Console.WriteLine("Student is not eligible for Admision.");
                }
                }
        }

        static void Main(string[] args)
        {
            Student s = new Student();
            s.AcceptDetails();
            s.CheckScholarshipEligibility();
            s.DisplayDetails();
        }
    }
}
