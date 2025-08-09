using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
        internal class FinalExam : Exam
        {
            public FinalExam(int timeMinutes, Question[] questions)
                : base(timeMinutes, questions) { }

            public override void Show()
            {
                Console.WriteLine("=== Final Exam Result ===");
                int score = CalculateScore();

                for (int i = 0; i < Questions.Length; i++)
                {
                    var q = Questions[i];

                    var chosenAnswer = Array.Find(q.Answers, a => a.AnswerId == UserAnswers[i]);
                    string chosenText = chosenAnswer?.AnswerText ?? "(no answer)";
                    string correctText = q.CorrectAnswer?.AnswerText ?? "(n/a)";

                    Console.WriteLine($"Q{i + 1}: {q.Body}  ({q.Mark} marks)");
                    Console.WriteLine($"- Your Answer:  {chosenText}");
                    Console.WriteLine($"- Correct:      {correctText}");
                    Console.WriteLine();
                }

                Console.WriteLine($"Grade: {score} / {TotalMarks}");
            }

            public override object Clone()
            {
                var clonedQs = Questions.Select(q => (Question)q.Clone()).ToArray();
                return new FinalExam(TimeMinutes, clonedQs);
            }
        }
}

