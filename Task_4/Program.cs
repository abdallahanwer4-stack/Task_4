namespace Task_4
{
    class Professor
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Professor(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void AddQuestion<T>(Exam<T> exam, T question) where T : Question
        {
            exam.Questions.Add(question);
        }
    }


    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Student(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void TakeExam<T>(Exam<T> exam) where T : Question
        {
            Console.WriteLine($"Student: {Name}");
            Console.WriteLine("Exam Started...");

            int score = exam.StartExam();

            Console.WriteLine($"Final Score: {score}/{exam.Degree}");
        }
    }


    class Question
    {
        public string Text { get; set; }
        public int Mark { get; set; }

        public virtual int Ask()
        {
            return 0;
        }
    }

    class TorFQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public override int Ask()
        {
            Console.WriteLine(Text);
            Console.Write("Answer (true/false): ");
            bool ans = Convert.ToBoolean(Console.ReadLine());

            return ans == CorrectAnswer ? Mark : 0;
        }
    }


    class ChooseQuestion : Question
    {
        public string[] Choices { get; set; }
        public int CorrectChoice { get; set; }

        public override int Ask()
        {
            Console.WriteLine(Text);

            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}) {Choices[i]}");

            Console.Write("Your answer: ");
            int ans = Convert.ToInt32(Console.ReadLine());

            return ans == CorrectChoice ? Mark : 0;
        }
    }


    class MultipleChoiceQuestion : Question
    {
        public string[] Choices { get; set; }
        public string CorrectAnswers { get; set; }

        public override int Ask()
        {
            Console.WriteLine(Text);

            for (int i = 0; i < Choices.Length; i++)
                Console.WriteLine($"{i + 1}) {Choices[i]}");

            Console.Write("Your answers (ex: 1,3): ");
            string ans = Console.ReadLine();

            return ans == CorrectAnswers ? Mark : 0;
        }
    }

    class Exam<T> where T : Question
    {
        public List<T> Questions { get; set; } = [];

        public int Degree => Questions.Sum(q => q.Mark);

        public int StartExam()
        {
            int score = 0;

            foreach (var q in Questions)
            {
                score += q.Ask();
                Console.WriteLine();
            }

            return score;
        }
    }


    internal class Program
    {
        static void Main()
        {
            Professor prof = new Professor(1, "Prof.Mohamed");
            Student student = new Student(01, "Abdallah");

            Exam<Question> exam = new Exam<Question>();

            Console.WriteLine("Which Mode You Need:");
            Console.WriteLine("1 - Professor");
            Console.WriteLine("2 - Student");

            char mode = Console.ReadLine()[0];


            do
            {

                switch (mode)
                {
                    case '1':
                        Console.Write("How many questions? ");
                        int count = Convert.ToInt32(Console.ReadLine());

                        for (int i = 0; i < count; i++)
                        {

                            Console.Write("Enter Question Level: ");
                            string level = Console.ReadLine();

                            Console.WriteLine("\nChoose Question Type:");

                            Console.WriteLine("1 - True / False");
                            Console.WriteLine("2 - Choose One");
                            Console.WriteLine("3 - Multiple Choice");


                            char type = Console.ReadLine()[0];

                            Console.Write("Question Text: ");
                            string text = Console.ReadLine();

                            Console.Write("Question Mark: ");
                            int mark = int.Parse(Console.ReadLine());

                            if (type == '1')
                            {
                                Console.Write("Correct Answer (true/false): ");
                                bool correct = Convert.ToBoolean(Console.ReadLine());

                                prof.AddQuestion(exam, new TorFQuestion
                                {
                                    Text = text,
                                    Mark = mark,
                                    CorrectAnswer = correct
                                });
                            }
                            else if (type == '2')
                            {
                                string[] choices = new string[3];
                                for (int j = 0; j < 3; j++)
                                {
                                    Console.Write($"Choice {j + 1}: ");
                                    choices[j] = Console.ReadLine();
                                }

                                Console.Write("Correct choice number: ");
                                int correct = Convert.ToInt32(Console.ReadLine());

                                prof.AddQuestion(exam, new ChooseQuestion
                                {
                                    Text = text,
                                    Mark = mark,
                                    Choices = choices,
                                    CorrectChoice = correct
                                });
                            }
                            else if (type == '3')
                            {
                                string[] choices = new string[3];
                                for (int j = 0; j < 3; j++)
                                {
                                    Console.Write($"Choice {j + 1}: ");
                                    choices[j] = Console.ReadLine();
                                }

                                Console.Write("Correct answers (ex: 1,3): ");
                                string correct = Console.ReadLine();

                                prof.AddQuestion(exam, new MultipleChoiceQuestion
                                {
                                    Text = text,
                                    Mark = mark,
                                    Choices = choices,
                                    CorrectAnswers = correct
                                });
                            }




                        }

                        Console.WriteLine(" Questions Added Successfully!");
                        mode = '2';

                        break;

                    case '2':

                        {
                            if (exam.Questions.Count == 0)
                            {
                                Console.WriteLine("No Answer Valid");
                                return;
                            }

                            student.TakeExam(exam);
                        }

                        Console.WriteLine("Program Finished.");

                        break;

                    default:

                        Console.WriteLine("Invalid choose Type");
                        break;
                }
            } while (true);
        }
    }
}
