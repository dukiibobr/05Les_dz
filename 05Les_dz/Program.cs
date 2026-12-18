using System.Linq.Expressions;

namespace _05Les_dz
{
    internal class Program
    {
        //partial class Worker//numbers
        //{
        //    private int age;

        //    public int Age
        //    {
        //        get { return age; }
        //        set
        //        {
        //            if (value>120||value<18)
        //                throw new ArgumentException("wrong age");

        //            else
        //                age = value;
        //        }
        //    }

        //    private int salary;

        //    public int Salary
        //    {
        //        get { return salary; }
        //        set
        //        {
        //            if (value < 0)
        //                throw new ArgumentException("wrong salary");

        //            else
        //                salary = value;
        //        }
        //    }



           

        //}

        //partial class Worker//pib+surname
        //{
        //    private string surname;

        //    public string Surname
        //    {
        //        get { return surname; }
        //        set { surname = value; }
        //    }


        //    private string p;

        //    public string P
        //    {
        //        get { return p; }
        //        set
        //        {
        //            if (string.IsNullOrWhiteSpace(value))
        //                throw new ArgumentException("PIB cannot be null or empty.");

        //            else
        //                p = value;
        //        }
        //    }


        //    private string i;

        //    public string I
        //    {
        //        get { return i; }
        //        set
        //        {
        //            if (string.IsNullOrWhiteSpace(value))
        //                throw new ArgumentException("PIB cannot be null or empty.");

        //            else
        //                i = value;
        //        }
        //    }

        //    private string b;

        //    public string B
        //    {
        //        get { return b; }
        //        set
        //        {
        //            if (string.IsNullOrWhiteSpace(value))
        //                throw new ArgumentException("PIB cannot be null or empty.");

        //            else
        //                b = value;
        //        }
        //    }


        //}




        //partial class Worker//date
        //{
        //    private int year;

        //    public int Year
        //    {
        //        get { return year; }
        //        set
        //        {
        //            if (value<1960||value>2027)
        //                throw new ArgumentException("wrong year");

        //            else
        //                year = value;
        //        }
        //    }


        //    private int month;

        //    public int Month
        //    {
        //        get { return month; }
        //        set
        //        {
        //            if (value<1||value>12)
        //                throw new ArgumentException("wrong year");

        //            else
        //                month = value;
        //        }
        //    }


        //    private int day;

        //    public int Day
        //    {
        //        get { return day; }
        //        set
        //        {
        //            if (value<1||value>31)
        //                throw new ArgumentException("wrong year");

        //            else
        //                day = value;
        //        }
        //    }

        //}

        //partial class Worker//ctor
        //{
        //    public Worker() : this(0, 0, "", "", "", 0, 0, 0) { }

        //    public Worker(int a,int s,string p,string i,string b,int y,int m,int d)
        //    {
        //        Age = a;
        //        Salary = s;

        //        P = p;
        //        I = i;
        //        B = b;

        //        Year = y;
        //        Month = m;
        //        Day = d;
        //    }
        //}

        //partial class Worker//methods
        //{
        //    public void Show()
        //    {
        //        Console.WriteLine($"Age: {Age}, Salary: {Salary}, PIB: {P} {I} {B}, Date: {Year}-{Month}-{Day}");
        //    }
        //}
        
         
        











        //2


        partial class Calculator//innitializing
        {
            public int num1 { get; set; }
            public int num2 { get; set; }


            public Calculator() :this(0, 0) { }

            public Calculator(int n1,int n2)
            {
                num1= n1;
                num2= n2;
            }
        }



        partial class Calculator//methods
        {
            public int add(ref int n1, ref int n2) => n1 + n2;//=> догадався писати сам бо я додатково дивився
           

            public int sub(ref int n1, ref int n2) => n1 - n2;

            public int mul(ref int n1, ref int n2) => n1 * n2;

            public int div(ref int n1, ref int n2)
            {
                return n1 / n2;
            }
        }




        static int readNumber()
        {
            while (true)
            {
                try
                {
                    return int.Parse(Console.ReadLine()!);
                }

                catch (FormatException)
                {
                    Console.Write("Wrong format! Try again: ");
                }
                catch (OverflowException)
                {
                    Console.Write("Number is too large! Try again: ");
                }
            }
        }
            
           
        

        static void Main(string[] args)
        {
            //2
            int choice=0;

            Calculator calc = new Calculator();


          
            do
            {
                Console.Write("enter num1: ");
                int num1 = readNumber();

                Console.Write("enter num2: ");
                int num2 = readNumber();

                Console.WriteLine("add-1|sub-2|mul-3|div-4|exit-0");

                try
                {
                    choice = int.Parse(Console.ReadLine()!);
                    if (choice < 0 || choice > 4)
                    {
                        throw new ArgumentOutOfRangeException("wrong choice[0-4]");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("wrong choice");
                    continue;
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("wrong choice[0-4]");
                    continue;
                }


                switch (choice)
                {
                    case 1:
                        Console.WriteLine(calc.add(ref num1, ref num2));
                        break;
                    case 2:
                        Console.WriteLine(calc.sub(ref num1, ref num2)); 
                        break;
                    case 3:
                        Console.WriteLine(calc.mul(ref num1, ref num2));
                        break;
                    case 4:
                        try
                        {
                            if (num2 == 0)
                            {
                                throw new DivideByZeroException ("cant divide by 0");
                            }
                            Console.WriteLine(calc.div(ref num1, ref num2));
                        }
                        catch (DivideByZeroException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 0:
                        Console.WriteLine("exit");
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(choice),"wrong input");
                }
            } while (choice!=0);






















            //1
            //Worker[] workers=new Worker[5];


            //Console.Write("enter age: ");
            //int age1=int.Parse(Console.ReadLine());

            //Console.Write("enter salary: ");
            //int salary1=int.Parse(Console.ReadLine());




            //Console.Write("enter name: ");
            //string P1=Console.ReadLine();

            //Console.Write("enter surname: ");
            //string I1=Console.ReadLine();

            //Console.Write("enter father name: ");
            //string B1=Console.ReadLine();



            //Console.Write("enter day: ");
            //int day1 = int.Parse(Console.ReadLine());

            //Console.Write("enter month: ");
            //int month1 = int.Parse(Console.ReadLine());

            //Console.Write("enter year: ");
            //int year1= int.Parse(Console.ReadLine());

            //workers[0]= new Worker(age1, salary1,P1, I1, B1, year1, month1, day1);

            //workers[0].Show();



            //Console.Write("enter age: ");
            //int age2=int.Parse(Console.ReadLine());

            //Console.Write("enter salary: ");
            //int salary2=int.Parse(Console.ReadLine());



            //Console.Write("enter name: ");
            //string P2=Console.ReadLine();

            //Console.Write("enter surname: ");
            //string I2=Console.ReadLine();

            //Console.Write("enter father name: ");
            //string B2=Console.ReadLine();



            //Console.Write("enter day: ");
            //int day2 = int.Parse(Console.ReadLine());

            //Console.Write("enter month: ");
            //int month2 = int.Parse(Console.ReadLine());

            //Console.Write("enter year: ");
            //int year2= int.Parse(Console.ReadLine());

            //workers[1]= new Worker(age2, salary2,P2, I2, B2, year2, month2, day2);

            //workers[1].Show();




            //Console.Write("enter age: ");
            //int age3 = int.Parse(Console.ReadLine());

            //Console.Write("enter salary: ");
            //int salary3 = int.Parse(Console.ReadLine());

            //Console.Write("enter name: ");
            //string P3=Console.ReadLine();

            //Console.Write("enter surname: ");
            //string I3=Console.ReadLine();

            //Console.Write("enter father name: ");
            //string B3=Console.ReadLine();



            //Console.Write("enter day: ");
            //int day3 = int.Parse(Console.ReadLine());

            //Console.Write("enter month: ");
            //int month3 = int.Parse(Console.ReadLine());

            //Console.Write("enter year: ");
            //int year3= int.Parse(Console.ReadLine());

            //workers[2]= new Worker(age3, salary3,P3, I3, B3, year3, month3, day3);

            //workers[2].Show();
           
        }
    }
}
