using Exam_of_OOP.Classes;

namespace Exam_of_OOP
{
  
    
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Choose exam type: 1) Final  2) Practical");
                var choice = Console.ReadLine();

                var subject = new Subject(101, "OOP");
                subject.CreateExam(choice == "1" ? ExamType.Final : ExamType.Practical);

                subject.Exam.SortQuestionsByMarkDesc();

                Console.WriteLine($"\n{subject}");
                Console.WriteLine("Start Exam...\n");

                subject.Exam.Conduct();
                Console.WriteLine("\nExam Finished.\n");
                subject.Exam.Show();

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
