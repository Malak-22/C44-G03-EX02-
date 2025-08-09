using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_of_OOP.Classes
{
   
        internal class Subject
        {
            public int SubjectId { get; set; }
            public string SubjectName { get; set; }
            public Exam Exam { get; private set; }

            public Subject() : this(0, string.Empty) { }

            public Subject(int id, string name)
            {
                SubjectId = id;
                SubjectName = name;
            }

            public void CreateExam(ExamType type)
            {
                if (type == ExamType.Final)
                {
                    var q1 = new MCQQuestion(
                        header: "MCQ",
                        body: "Which keyword makes a method override a base method?",
                        mark: 5,
                        answers: new[]
                        {
                        new Answer(1, "virtual"),
                        new Answer(2, "override"),
                        new Answer(3, "abstract"),
                        new Answer(4, "sealed")
                        },
                        correctAnswer: new Answer(2, "override")
                    );

                    var q2 = new TFQuestion(
                        header: "True/False",
                        body: "An abstract class can be instantiated directly.",
                        mark: 5,
                        correctAnswer: new Answer(2, "False")
                    );

                    Exam = new FinalExam(30, new Question[] { q1, q2 });
                }
                else
                {
                    var q1 = new MCQQuestion(
                        header: "MCQ",
                        body: "Which collection keeps insertion order and allows duplicates?",
                        mark: 10,
                        answers: new[]
                        {
                        new Answer(1, "Dictionary"),
                        new Answer(2, "HashSet"),
                        new Answer(3, "List"),
                        new Answer(4, "Stack")
                        },
                        correctAnswer: new Answer(3, "List")
                    );

                    Exam = new PracticalExam(15, new Question[] { q1 });
                }
            }

            public override string ToString()
                => $"Subject[{SubjectId}] {SubjectName} — {Exam}";
        }
    }



