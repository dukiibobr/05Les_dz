namespace _05Les_dz
{
    internal class Program
    {
        partial class Worker//numbers
        {
            private int age;

            public int Age
            {
                get { return age; }
                set
                {
                    if (value>120||value<18)
                        throw new ArgumentException("wrong age");

                    else
                        age = value;
                }
            }

            private int salary;

            public int Salary
            {
                get { return salary; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("wrong salary");

                    else
                        salary = value;
                }
            }



           

        }

        partial class Worker//pib+surname
        {
            private string surname;

            public string Surname
            {
                get { return surname; }
                set { surname = value; }
            }


            private string p;

            public string P
            {
                get { return p; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("PIB cannot be null or empty.");

                    else
                        p = value;
                }
            }


            private string i;

            public string I
            {
                get { return i; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("PIB cannot be null or empty.");

                    else
                        i = value;
                }
            }

            private string b;

            public string B
            {
                get { return b; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("PIB cannot be null or empty.");

                    else
                        b = value;
                }
            }


        }




        partial class Worker//date
        {
            private int year;

            public int Year
            {
                get { return year; }
                set
                {
                    if (value<1960||value>2027)
                        throw new ArgumentException("wrong year");

                    else
                        year = value;
                }
            }


            private int month;

            public int Month
            {
                get { return month; }
                set
                {
                    if (value<1||value>12)
                        throw new ArgumentException("wrong year");

                    else
                        month = value;
                }
            }


            private int day;

            public int Day
            {
                get { return day; }
                set
                {
                    if (value<1||value>31)
                        throw new ArgumentException("wrong year");

                    else
                        day = value;
                }
            }

        }

        partial class Worker//ctor
        {
            public Worker() : this(0, 0, "", "", "", 0, 0, 0) { }

            public Worker(int a,int s,string p,string i,string b,int y,int m,int d)
            {
                Age = a;
                Salary = s;

                P = p;
                I = i;
                B = b;

                Year = y;
                Month = m;
                Day = d;
            }
        }

        partial class Worker//methods
        {
            public void Show()
            {
                Console.WriteLine($"Age: {Age}, Salary: {Salary}, PIB: {P} {I} {B}, Date: {Year}-{Month}-{Day}");
            }
        }
        
         
        

        static void Main(string[] args)
        {
            Worker[] workers=new Worker[5];

            Console.Write("enter age: ");
            int age1=int.Parse(Console.ReadLine());

            Console.Write("enter salary: ");
            int salary1=int.Parse(Console.ReadLine());



            Console.Write("enter name: ");
            string P1=Console.ReadLine();

            Console.Write("enter surname: ");
            string I1=Console.ReadLine();

            Console.Write("enter father name: ");
            string B1=Console.ReadLine();



            Console.Write("enter day: ");
            int day1 = int.Parse(Console.ReadLine());

            Console.Write("enter month: ");
            int month1 = int.Parse(Console.ReadLine());

            Console.Write("enter year: ");
            int year1= int.Parse(Console.ReadLine());

            workers[0]= new Worker(age1, salary1,P1, I1, B1, year1, month1, day1);

            workers[0].Show();
        }
    }
}
