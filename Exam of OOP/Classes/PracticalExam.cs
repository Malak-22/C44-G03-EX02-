using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
       internal class PracticalExam : Exam
        {
            public PracticalExam(int timeMinutes, Question[] questions)
                : base(timeMinutes, questions) { }

            public override void Show()
            {
                Console.WriteLine("=== Practical Exam - Correct Answers ===");
                for (int i = 0; i < Questions.Length; i++)
                {
                    var q = Questions[i];
                    Console.WriteLine($"Q{i + 1}: {q.Body}");
                    Console.WriteLine($"- Correct Answer: {q.CorrectAnswer?.AnswerText ?? "(n/a)"}");
                    Console.WriteLine();
                }

                int score = CalculateScore();
                Console.WriteLine($"Your Score: {score} / {TotalMarks}");
            }

            public override object Clone()
            {
                var clonedQs = Questions.Select(q => (Question)q.Clone()).ToArray();
                return new PracticalExam(TimeMinutes, clonedQs);
            }
       }
}



