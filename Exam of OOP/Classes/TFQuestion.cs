using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
    internal class TFQuestion : Question
    {
    public TFQuestion(string header, string body, int mark, Answer correctAnswer) : base(header, body, mark,
                   new Answer[] { new Answer(1, "True"), new Answer(2, "False") },
                   correctAnswer)
        { }

    public override void ShowQuestion()
    {
        Console.WriteLine($"{Header} ({Mark} marks)");
        Console.WriteLine(Body);
        Console.WriteLine("1. True");
        Console.WriteLine("2. False");
    }

        public override object Clone()
        {
          
            var correctClone = (CorrectAnswer != null && CorrectAnswer.AnswerId == 1) ? new Answer(1, "True") : new Answer(2, "False");

            return new TFQuestion(Header, Body, Mark, correctClone);
        }
    }
}
