using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
       internal abstract class Question : IComparable<Question>, ICloneable
        {
            public string Header { get; set; }
            public string Body { get; set; }
            public int Mark { get; set; }
            public Answer[] Answers { get; set; }
            public Answer CorrectAnswer { get; set; }

            protected Question(string header, string body, int mark, Answer[] answers, Answer correctAnswer)
            {
                Header = header;
                Body = body;
                Mark = mark;
                Answers = answers ?? Array.Empty<Answer>();
                CorrectAnswer = correctAnswer;
            }

            public abstract void ShowQuestion();

            public int ?CompareTo(Question other)
            {
                if (other == null) return 1;
                int byMarkDesc = other.Mark.CompareTo(Mark);
                if (byMarkDesc != 0) return byMarkDesc;
                return string.Compare(Body, other.Body, StringComparison.Ordinal);
            }

            public override string ToString() => $"{Header}: {Body} ({Mark} marks)";

            public abstract object Clone();

        int IComparable<Question>.CompareTo(Question? other)
        {
            throw new NotImplementedException();
        }
    }
}


