using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
       internal abstract class Exam : ICloneable
        {
            public int TimeMinutes { get; set; }
            public Question[] Questions { get; set; }
            public int[] UserAnswers { get; private set; }   

            protected Exam(int timeMinutes, Question[] questions)
            {
                TimeMinutes = timeMinutes;
                Questions = questions ?? Array.Empty<Question>();
                UserAnswers = new int[Questions.Length];
            }

            public int TotalMarks => Questions.Sum(q => q.Mark);

            public void Conduct()
            {
                Console.WriteLine($"Exam time: {TimeMinutes} minutes");
                Console.WriteLine($"Number of questions: {Questions.Length}");
                Console.WriteLine(new string('-', 40));

                for (int i = 0; i < Questions.Length; i++)
                {
                    Console.WriteLine($"Q{i + 1}:");
                    Questions[i].ShowQuestion();

                    int chosenId = ReadAnswerId(Questions[i]);
                    UserAnswers[i] = chosenId;

                    Console.WriteLine(new string('-', 40));
                }
            }

            private static int ReadAnswerId(Question q)
            {
                while (true)
                {
                    Console.Write("Your answer (enter the AnswerId): ");
                    var input = Console.ReadLine();

                    if (int.TryParse(input, out int id) && q.Answers.Any(a => a.AnswerId == id))
                        return id;

                    Console.WriteLine("Invalid choice. Please enter a valid AnswerId.");
                }
            }

            public int CalculateScore()
            {
                int score = 0;
                for (int i = 0; i < Questions.Length; i++)
                {
                    int correctId = (Questions[i].CorrectAnswer != null) ? Questions[i].CorrectAnswer.AnswerId : -1;

                    if (UserAnswers[i] == correctId)
                        score += Questions[i].Mark;
                }
                return score;
            }

            public void SortQuestionsByMarkDesc()
            {
                Array.Sort(Questions); 
            }

            public override string ToString()
                => $"{GetType().Name}: {Questions.Length} questions, Total {TotalMarks} marks, Time {TimeMinutes} min";

            public abstract void Show();

            
            public abstract object Clone();
        }
    }





