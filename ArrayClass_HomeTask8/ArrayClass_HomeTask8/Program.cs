namespace ArrayClass_HomeTask8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Array.Resize Methodu
            //int[] numbers = new int[10];

            //numbers[0] = 1;
            //numbers[1] = 2;
            //numbers[2] = 3;
            //numbers[3] = 4;

            //Array.Resize(ref numbers, 21);
            //numbers[20] = 44;

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"{numbers[i]} ");
            //}

            // Array.Sort Methodu

            //int[] numbers2 = { 1, 34, 3, 14, 52, 6, 17 };

            //Array.Sort(numbers2);

            //for (int i = 0; i < numbers2.Length; i++)
            //{
            //    Console.Write($"{numbers2[i]} ");
            //}

            //Array.Clear Methodu
            //int[] numbers = new int[10];

            //numbers[0] = 1;
            //numbers[1] = 2;
            //numbers[2] = 3;
            //numbers[3] = 44;

            //Array.Clear(numbers);

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"{numbers[i]} ");
            //}

            //Array.Reverse Methodu
            //int[] numbers = new int[10];

            //numbers[0] = 1;
            //numbers[1] = 2;
            //numbers[2] = 3;
            //numbers[3] = 44;

            //Array.Reverse(numbers);

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"{numbers[i]} ");
            //}

            // Array.Sort Methodu

            //int[] numbers1 = { 1, 34, 3, 14, 52, 6, 17 };
            //int[] numbers2 = { 1, 77 };

            //Array.Copy(numbers2,numbers1,2);

            //for (int i = 0; i < numbers1.Length; i++)
            //{
            //    Console.Write($"{numbers1[i]} ");
            //}

            // Massivler

            //int[,] a =
            //{
            //    {1,2,3 },
            //    {6,4,1 },
            //    {2,4,5 }
            //};

            //Console.WriteLine(a[1,2]);

            //class

            //var obj = new
            //{
            //    name = "Xetai",
            //    surname = "Sirvani",
            //    age = 55,
            //    adress = "Yasamal"
            //};

            //var obj1 = new
            //{
            //    name = "Xaliq",
            //    surname = "Abbasov",
            //    age = 24,
            //    adress = "Ehmedli"
            //};
            //Console.WriteLine($"name: {obj.name},surname: {obj.surname}");
            //Console.WriteLine(obj1);


            Student s1 = new Student();

            Student s2 = new Student("Abbas");

            Student s3 = new Student(20);

            Student s4 = new Student("Mehdi", 22);

        }
    }

    class Student
    {
        public string name;
        public string surname;
        public byte age;
        public string address;
        public Student()
        {
            Console.WriteLine("Bos konstruktor ise dusdu");
        }
        public Student(string stuName) : this()
        {
            name = stuName;
            Console.WriteLine($"Ad: {name}");
        }

        public Student(byte stuAge) : this()
        {
            age = stuAge;
            Console.WriteLine($"Yas: {age}");
        }

        public Student(string stuName, byte stuAge) : this(stuName)
        {
            age = stuAge;
            Console.WriteLine($"Ad: {name}, Yas: {age}");
        }
    }
}
