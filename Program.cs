//using System;

//class StudentDetails              
//{
//    public void StudentAge()
//    {
//        //int age = 10;               LOCAL VARIABLE 
//        age = age + 10;
//        Console.WriteLine(age);
//    }
//    public static void Main(string[] args)
//    {
//        StudentDetails obj = new StudentDetails();
//        obj.StudentAge();
//    }
//}



//using System;

//class InstanceVariable
//{
//    int age;                    Instance Variable
//    string name;                Instance Variable 

//    public static void Main(string[] args)
//    {
//        InstanceVariable obj = new InstanceVariable();
//        obj.age = 20;
//        obj.name = "Dennis";

//        InstanceVariable obj1 = new InstanceVariable();
//        obj1.name = "Ajit";
//        obj1.age = 22;

//        Console.WriteLine(obj.name + " is " + obj.name + " years old.");
//        Console.WriteLine(obj1.name + " is "+obj1.age + " years old.");
//    }
//}




//using System;
//class Program
//{
//    static string name;          Static Variable
//    static int age;              Staic Variable

//    public static void Main(string[] args)
//    {
//        Program.name = "Ajit";
//        Program.age = 20;

//        Console.WriteLine(name + " is " + age + " years old.");
//    }
//}



//using System;
//using System.ComponentModel;
//class Constant
//{
//    int age = 5;                Instance Variable
//    static int age1;            Static Variable
//    const int age2=10;          Constant Varible

//    public static void Main(string[] args)
//    {
//        Constant obj = new Constant();

//        Console.WriteLine(obj.age);          Instance Variable

//        Constant.age1 = 8;
//        Console.WriteLine(age1);             Static Variable

//        Console.WriteLine(Constant.age2);    Constant Varible
//    }
//}

//using System;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        sbyte sb = -120;
//        short s = -30000;
//        int i = -2000000;
//        long l = -100000000000;

//        byte b = 250;
//        ushort u = 60000;
//        uint ui = 4000000000;
//        ulong ul = 12345678998765431234;

//        Console.WriteLine(sb);
//        Console.WriteLine(s);
//        Console.WriteLine(i);
//        Console.WriteLine(l);
//        Console.WriteLine(b);
//        Console.WriteLine(u);
//        Console.WriteLine(ui);
//        Console.WriteLine(ul);
//    }
//}



//using System;
//using System.Runtime.CompilerServices;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        //short s = 1234;
//        //int b = s;               IMPLICIT CONVERSION
//        //Console.WriteLine(b);


//        //int c = 1234567890;
//        //short d = (short)c;      EXPLICIT CONVERSION
//        //Console.WriteLine(d);


//        //char name = 'D';
//        //string str = Convert.ToString(name);     CONVERT CLASS
//        //Console.WriteLine(str);


//        //string str = "1234";
//        //int num = int.Parse(str);      PARSE METHOD
//        //Console.WriteLine(num);


//        //string str = "12345";
//        //int num;
//        //bool success = int.TryParse(str, out num);

//        //if (success)
//        //{
//        //    Console.WriteLine("Success");      TRY PARSE METHOD
//        //}
//        //else
//        //{
//        //    Console.WriteLine("Failed");
//        //}
//    }
//}


//using System;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        int[] numbers= { 10, 15, 20, 25, 30, 35, 40, 45, 50 };
//        for(int i = 0; i <= numbers.Length - 1; i++)
//        {
//            if (numbers[i] % 2 != 0)
//            {
//                Console.WriteLine("Odd Number "+ numbers[i]);
//            }
//            else
//            {
//                Console.WriteLine("Even Number " + numbers[i]);
//            }
//        }
//    }
//}


//using System;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        int day = 8;

//        switch (day)
//        {
//            case 0:
//                Console.WriteLine("Monday");
//                break;
//            case 1:
//                Console.WriteLine("Tuesday");
//                break;
//            case 2:
//                Console.WriteLine("Wednesday");
//                break;
//            default:
//                Console.WriteLine("Good Day");
//                break;
//        }
//    }
//}



//using System;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
//        string[] names = { "dennis", "ajit", "ashin", "richard", "john", "emmanuvel" };

//        foreach(int num in nums){
//            if (num == 5)
//            {
//                continue;
//            }
//            Console.WriteLine(num);
//        }
//        foreach(string name in names)
//        {
//            Console.WriteLine(name);
//        }
//    }
//}

//using System;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        int i = 1;
//        while (i <= 5)
//        {
//            Console.WriteLine(i);
//            i++;
//        }
//    }
//}


//using System;
//static class Program
//{
//    public static void Main(string[] args)
//    {
//        int i = 1;

//        do
//        {
//            Console.WriteLine("i = " + i);
//            i++;
//        } while (i <= 5);

//    }
//}



//using System;
//static class Program
//{
//    static void name()
//    {
//        Console.WriteLine("Hey Dennis");
//    }                                    NO PARAMETER,NO RETURN TYPE

//    public static void Main(string[] args)
//    {
//        name();
//    }
//}



//using System;
//using System.Runtime.Remoting;
//class Program
//{
//    public void names(string name)
//    {
//        Console.WriteLine(name);
//    }                                     WITH PARAMETER,NO RETURN TYPE
//    public static void Main(string[] args)
//    {
//        Program obj = new Program();
//        obj.names("Dennis");
//    }
//}



//using System;
//using System.Runtime.InteropServices;
//static class Program
//{
//    static int add(int num1,int num2)
//    {
//        return num1 + num2;
//}                                     WITH RETURN AND PARAMETER

//    public static void Main(string[] args)
//    {
//        int result = add(10, 20);
//        Console.WriteLine(result);
//    }
//}


//using System;
//static class Program
//{
//    static int add(ref int num)
//    {
//        return num=num + 100;
//    }
//PASS BY REFERENCE
//    public static void Main(string[] args)
//    {
//        int x = 10;
//        add(ref x);
//        Console.WriteLine(x);
//    }
//}



//using System;
//class Car
//{
//    public string Brand;
//    public string Feature;

//    public void carWorks()
//    {
//        Console.WriteLine($"{Brand} is having the best {Feature}");
//    }
//}

//static class Program 
//{ 
//    public static void Main(string[] args)
//    {
//        Car car = new Car();
//        car.Brand = "BMW";
//        car.Feature = "Gears";

//        car.carWorks();

//    }
//}




//using System;
//class Car
//{
//    public string Brand;
//}

//class Bmw : Car
//{
//    public string Feature;

//    public void carr()
//    {
//        Console.WriteLine($"{Brand} is good for {Feature}");
//    }
//}

//class Output
//{
//    public static void Main(string[] args)
//    {
//        Bmw car = new Bmw();
//        car.Brand = "BMW";
//        car.Feature = "Drifting";

//        car.carr();
//    }
//}



//using System;
//class Car
//{
//    private int speed;
//    public int Speed
//    {
//        get { return speed; }
//        set 
//        {
//            if (value >= 0 && value <= 200)
//                speed = value;
//            else
//                Console.WriteLine("Invalid Speed");
//        }
//    }
//}

//static class Program
//{
//    public static void Main(string[] args)
//    {
//        Car car = new Car();
//        car.Speed = 250;
//        Console.WriteLine(car.Speed);
//    }
//}


//using System;
//class Student
//{
//    public String name;
//    private int age;

//    public int Age
//    {
//        get { return age; }
//        set
//        {
//            if( value <= 0 || value > 20)
//            {
//                Console.WriteLine("Inavlid Age");
//            }
//            else
//            {
//                age = value;
//            }
//        }
//    }
//}

// static class Dennis
//{
//public static void Main(string[] args)
//    {
//        Student student = new Student();
//        student.name = "Dennis";
//        student.Age = 25;
//        Console.WriteLine($"{student.name} is {student.Age} years old.");
//    }
//}




//using System;
//abstract class Animal
//{
//    public abstract void MakeSound();
//}

//class Dog : Animal
//{
//    public override void MakeSound()
//    {
//        Console.WriteLine("BowBow");
//    }
//}

//class Cat : Animal
//{
//    public override void MakeSound()
//    {
//        Console.WriteLine("MeowMeow");
//    }
//}

//static class Program
//{
//    public static void Main(string[] args)
//    {
//        Animal myDog = new Dog();
//        Animal myCat = new Cat();

//        myDog.MakeSound();
//        myCat.MakeSound();
//    }
//}



//using System;
//abstract class Calculator
//{
//    public abstract int Numbers(int num1, int num2);
//}

//class Add : Calculator
//{
//    public override int Numbers(int num1, int num2)
//    {
//        return num1 + num2;
//    }
//}

//class Substract : Calculator
//{
//    public override int Numbers(int num1, int num2)
//    {
//        return num1 - num2;
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Calculator add = new Add();
//        Console.WriteLine(add.Numbers(10, 20));

//        Calculator substract = new Substract();
//        Console.WriteLine(substract.Numbers(20, 10));
//    }
//}




//using System;
//abstract class Calculator
//{
//    public abstract void Numbers(int num1, int num2);
//}

//class Add : Calculator
//{
//    public override void Numbers(int num1, int num2)
//    {
//        Console.WriteLine(num1 + num2);
//    }
//}

//class Substract : Calculator
//{
//    public override void Numbers(int num1, int num2)
//    {
//        Console.WriteLine(num1 - num2);
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Calculator add = new Add();
//        add.Numbers(10, 20);

//        Calculator substract = new Substract();
//        substract.Numbers(20, 10);
//    }
//}




//using System;
//class Calculator
//{
//    public virtual void Numbers(int num1, int num2)
//    {
//        Console.WriteLine("Default");
//    }
//}

//class Add : Calculator
//{
//    public override void Numbers(int num1, int num2)
//    {
//        Console.WriteLine(num1 + num2);
//    }
//}

//class Substract : Calculator
//{
//    public override void Numbers(int num1, int num2)
//    {
//        Console.WriteLine(num1 - num2);
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Calculator add = new Add();
//        add.Numbers(10, 20);

//        Calculator substract = new Substract();
//        substract.Numbers(20, 10);
//    }
//}



//using System;
//class Program
//{
//    public static void Main(string[] args)
//    {
//        int[] numbers = { 10, 3, 7, 6, 5, 9, 1, 2, 4, 8 };
//        var evenNumbers = from n in numbers
//                          where n % 2 == 0
//                          orderby n ascending
//                          select n;

//        var even = evenNumbers.ToList();

//        for(int i = 0; i <= even.Count-1; i++)
//        {
//            Console.WriteLine(even[i]);
//        }
//    }
//}




//using System;
//class Program
//{
//    public static void Main(string[] args)
//    {
//        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8 };
//        for(int i = 0; i <= numbers.Length - 1; i++)
//        {
//            if (numbers[i] % 2 == 0)
//            {
//                Console.WriteLine(numbers[i]);
//            }
//        }
//    }
//}




//using System;
//class Student
//{
//    public string Name {  get; set; }
//    public int Age {  get; set; }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student{Name="Dennis",Age=21},
//            new Student{Name="Ajit",Age=22}
//        };
//        var result = from s in students
//                     where s.Age < 22
//                     select s;
//        var result1=result.ToList();

//        for(int i = 0; i < result1.Count(); i++)
//        {
//            Console.WriteLine(result1[i].Name);
//        }

//    }
//}




//using System;
//class Student
//{
//    public String Name { get; set; }
//    public int Age { get; set; }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student { Name = "Dennis", Age = 21 },
//            new Student { Name = "Ajit", Age = 22 },
//            new Student { Name = "Ashin", Age = 21 },
//            new Student { Name = "Richard", Age = 23 },
//            new Student { Name = "John", Age = 22 },
//            new Student { Name = "Emmanuvel", Age = 23 }
//        };

//        var result = from s in students
//                     where s.Age <= 22
//                     select s;

//        foreach (var student in result)
//        {
//            Console.WriteLine($"{student.Name} is {student.Age} years old");
//        }
//    }
//}



//using System;
//class Student
//{
//    public String Name { get; set; }
//    public int Age { get; set; }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student{Name="Dennis",Age=21},
//            new Student{Name="Ashin",Age=22},
//            new Student{Name="John",Age=22},
//            new Student{Name="Emmanuvel",Age=24},
//            new Student{Name="Richard",Age=23},
//            new Student{Name="Ajit",Age=22},
//        };
//        var result = from s in students
//                     orderby s.Name
//                     where s.Age>22
//                     select s;

//        foreach(var student in result)
//        {
//            Console.WriteLine(student.Name);
//        }
//    }
//}



//using System;
//class Student
//{
//    public String Name { get; set; }
//    public int Age { get; set; }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student{Name="Dennis",Age=21},
//            new Student{Name="Ashin",Age=22},
//            new Student{Name="John",Age=22},
//            new Student{Name="Emmanuvel",Age=24},
//            new Student{Name="Richard",Age=23},
//            new Student{Name="Ajit",Age=22},
//        };
//        //var result = (from s in students
//        //              where s.Age > 22
//        //              select s).Count();

//        //Console.WriteLine(result);


//        var result = (from s in students
//                      select s.Age).Average();
//        Console.WriteLine(result);
//    }
//}



//using System;
//class Car
//{
//    protected String Brand;
//}

//class BMW : Car
//{
//    public String Feature;

//    public void Working()
//    {
//        Console.WriteLine($"{Brand} is pretty good at {Feature}");
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        BMW car = new BMW();
//        car.Brand="BMW";
//        car.Feature = "Drifting";
//        car.Working();
//    }
//}



//using System;
//class Parent
//{
//    public String Name;
//    private int Age;
//}

//class Child : Parent
//{
//    public String Place;
//    public void Details()
//    {
//        Console.WriteLine($"{Name} is from {Place}");
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Child child = new Child();
//        child.Place = "Kannur";
//        child.Name = "Dennis";
//        child.Details();
//    }
//}



//using System;
//class Car
//{
//    protected String Brand;
//}

//class BMW : Car
//{
//    public String Feature;
//    public void brand(String brand)
//    {
//        brand = Brand;
//    }
//    public void Working()
//    {
//        Console.WriteLine($"{Brand} is pretty good for {Feature}");
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        BMW car = new BMW();
//        car.brand("B");
//        car.Feature = "Drifting";
//        car.Working();
//    }
//}




//using System;
//using System.Reflection.Metadata.Ecma335;
//class Car
//{
//    public String Brand;
//    private int Speed;

//    public int speed
//    {
//        get{return Speed;}

//        set
//        {
//            if(value > 200)
//            {
//                Console.WriteLine("Invalid Speed");
//            }
//            else
//            {
//                Speed = value;
//            }
//        }
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Car car = new Car();
//        car.Brand = "BMW";
//        car.speed = 210;
//        Console.WriteLine($"{car.Brand} can go at {car.speed}");
//    }
//}




//using System;
//abstract class Car
//{
//    public String Brand;
//    public abstract void Drive();
//}
//class BMW : Car
//{
//    public override void Drive()
//    {
//        Console.WriteLine($"{Brand} is a Driver's car");
//    }
//}
//class BENZ : Car
//{
//    public override void Drive()
//    {
//        Console.WriteLine($"{Brand} is a Passenger's Car");
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        BMW car = new BMW();
//        car.Brand = "BMW";
//        car.Drive();

//        BENZ car1 = new BENZ();
//        car1.Brand = "Benz";
//        car1.Drive();
//    }
//}



//using System;
//interface Car
//{
//    public void Drive();
//}
//class BMW : Car
//{
//    public void Drive()
//    {
//        Console.WriteLine("BMW is good at Drifting");
//    }
//}
//class BENZ : Car
//{ 
//    public void Drive()
//    {
//        Console.WriteLine("Benz is good for Passenger's");
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        BMW car = new BMW();
//        car.Drive();

//        BENZ car1=new BENZ();
//        car1.Drive();
//    }
//}




//using System;
//class Car
//{
//    public String Brand;
//    public virtual void Drive()
//    {
//        Console.WriteLine("Default Implementation");
//    }
//}
//class BMW : Car
//{
//    public void Drive()
//    {
//        Console.WriteLine($"{Brand} is good at Drifitng");
//    }
//}
//class BENZ : Car
//{
//    public void Drive()
//    {
//        Console.WriteLine($"{Brand} is a Passenger's car");
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        BMW car = new BMW();
//        car.Brand = "BMW";
//        car.Drive();

//        BENZ car1 = new BENZ();
//        car1.Brand = "Benz";
//        car1.Drive();
//    }
//}




//using System;
//class Program
//{
//    public static void Main(string[] args)
//    {
//        int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//        var result = from numbers in arr
//                     where numbers % 2 == 0
//                     orderby numbers
//                     select numbers;
//        foreach(var numbers in result)
//        {
//            Console.WriteLine(numbers);
//        }
//    }
//}




//using System;
//class Student
//{
//    public String Name;
//    public int Age;
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student { Name = "Dennis", Age = 21 },
//            new Student { Name = "Ashin", Age = 22 },
//            new Student { Name = "Ajit", Age = 23 },
//            new Student { Name = "John", Age = 21 },
//        };
//        var result = (from s in students
//                     where s.Age ==23
//                     select s).FirstOrDefault();
//            Console.WriteLine(result.Name);
//    }
//}




//using System;
//class Student
//{
//    public String Name;
//    public int age;
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student{Name="Dennis",age=21},
//            new Student{Name="Richard",age=23},
//            new Student{Name="Emmanuvel",age=24},
//            new Student{Name="Ajit",age=22},
//            new Student{Name="John",age=24},
//            new Student{Name="Ashin",age=21},

//        };
//        var result = (from s in students
//                      select s.age).Max();
//        Console.WriteLine(result);
//    }
//}





//using System;
//class Student
//{
//    public String Name;
//    public int Age;
//}
//class Department
//{
//    public String Name;
//    public String departmentName;
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student{Name="Dennis",Age=21},
//            new Student{Name="John",Age=22},
//            new Student{Name="John",Age=22}
//        };
//        List<Department> departments = new List<Department> 
//        { 
//            new Department{Name="Dennis",departmentName="Computer"},
//            new Department{Name="John",departmentName="Medical"},
//            new Department{Name="Ajit",departmentName="Management"},
//        };
//        var result = from student in students
//                     join department in departments
//                     on student.Name equals department.Name
//                     select new
//                     {
//                         student.Name,
//                         student.Age,
//                         department.departmentName
//                     };
//        foreach(var answer in result)
//        {
//            Console.WriteLine($"{answer.Name}, {answer.Age}, {answer.departmentName}");
//        }
//    }
//}



//using System;
//class Car
//{
//    protected String Brand;
//}
//class BMW : Car
//{
//    public void setBrand(string brand)
//    {
//        Brand = brand;
//    }
//    public void Drive()
//    {
//        Console.WriteLine($"{Brand} is a Driver's Car");
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        BMW myCar = new BMW();
//        myCar.setBrand("BMW");
//        myCar.Drive();
//    }
//}
