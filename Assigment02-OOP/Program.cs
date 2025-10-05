namespace Assigment02_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            Person[] people = new Person[3];
            people[0] = new Person("Ahmed", 25);
            people[1] = new Person("Sara", 30);
            people[2] = new Person("Omar", 22);
            Console.WriteLine("List of persons:");
            foreach (Person p in people)
            {
                Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
            }
            #endregion
            #region Question2
            Console.Write("Enter X for Point 1: ");
            double.TryParse(Console.ReadLine(), out double x1);
            Console.Write("Enter Y for Point 1: ");
            double.TryParse(Console.ReadLine(), out double y1);
            Point p1 = new Point(x1, y1);
            Console.Write("Enter X for Point 2: ");
            double.TryParse(Console.ReadLine(), out double x2);
            Console.Write("Enter Y for Point 2: ");
            double.TryParse(Console.ReadLine(), out double y2);
            Point p2 = new Point(x2, y2);
            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            Console.WriteLine($"Distance between points: {distance}");
            #endregion
            #region  Question3
            Person[] person = new Person[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter details for person {i + 1}:");
                Console.Write("Name: ");
                string? name = Console.ReadLine();
                Console.Write("Age: ");
                int.TryParse(Console.ReadLine(), out int age);

                person[i] = new Person(name, age);
            }
            Person oldest = person[0];
            for (int i = 1; i < person.Length; i++)
            {
                if (person[i].Age > oldest.Age)
                {
                    oldest = person[i];
                }
            }
            Console.WriteLine($"The oldest person is {oldest.Name} with age {oldest.Age}.");
            #endregion
            #region Question4
            Rectangle rectangle = new Rectangle();
            Console.Write("Enter the width of the rectangle: ");
            double.TryParse(Console.ReadLine(), out double width);
            rectangle.Width = width;
            Console.Write("Enter the height of the rectangle: ");
            double.TryParse(Console.ReadLine(), out double height);
            rectangle.Height = height;
            rectangle.DisplayInfo();
            #endregion

        }
    }
}
