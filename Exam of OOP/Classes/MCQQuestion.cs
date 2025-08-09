using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
    internal class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] answers, Answer correctAnswer)
                : base(header, body, mark, answers, correctAnswer) { }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header} ({Mark} marks)");
            Console.WriteLine(Body);
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }

        public override object Clone()
        {
            var answersClone = Answers?.Select(a => new Answer(a.AnswerId, a.AnswerText)).ToArray();
            var correctClone = (CorrectAnswer != null)
                ? new Answer(CorrectAnswer.AnswerId, CorrectAnswer.AnswerText)
                : null;

            return new MCQQuestion(Header, Body, Mark, answersClone, correctClone);
        }
    }
}
