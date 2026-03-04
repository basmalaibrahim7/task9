using System;

// q1
enum Weekdays
{
    Monday = 1,
    Tuesday,
    Wednesday,
    Thursday,
    Friday
}
// explicit values are useful when u need specific numbers
// like flags or when u send values to database


// q2
enum Grades : short
{
    A = 5,
    B = 4,
    C = 3,
    D = 2,
    F = -1
}
// if u assign value outside the type range u get compile error or overflow
// short range is -32768 to 32767


// q3
class Person
{
    public string Name;
    public string Department;

    public Person(string name, string department)
    {
        Name = name;
        Department = department;
    }

    public override string ToString()
    {
        return Name + " - " + Department;
    }
}
// virtual keyword on property allows derived class to override it
// useful when u want different behavior in child class


// q4
class BaseEmployee
{
    public virtual double Salary { get; set; }
}

class SealedEmployee : BaseEmployee
{
    public sealed override double Salary { get; set; }

    public void DisplaySalary()
    {
        Console.WriteLine("salary = " + Salary);
    }
}
// sealed means no class can override it again after this
// used to prevent changing critical behavior in deeper child classes


// q5
static class Utility
{
    public static double RectanglePerimeter(double w, double h)
    {
        return 2 * (w + h);
    }

    public static double CelsiusToFahrenheit(double c)
    {
        return c * 9 / 5 + 32;
    }

    public static double FahrenheitToCelsius(double f)
    {
        return (f - 32) * 5 / 9;
    }
}
// static members belong to the class not to an object
// u call them with ClassName.Method() without creating instance
// static class cant have instance constructor because u never create object from it


// q6
class ComplexNumber
{
    public double Real;
    public double Imaginary;

    public ComplexNumber(double r, double i)
    {
        Real = r;
        Imaginary = i;
    }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }

    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
    {
        double real = a.Real * b.Real - a.Imaginary * b.Imaginary;
        double imag = a.Real * b.Imaginary + a.Imaginary * b.Real;
        return new ComplexNumber(real, imag);
    }

    public override string ToString()
    {
        return Real + " + " + Imaginary + "i";
    }
}
// not all operators can be overloaded
// = && || cannot be overloaded directly


// q7
enum Gender : byte
{
    Male = 0,
    Female = 1
}
// change underlying type when u want to save memory (byte = 1 byte, int = 4 bytes)
// useful in large arrays or data transfer


// q8 - already in Utility class above (CelsiusToFahrenheit)


// q9 - Enum.TryParse
// shown in main below
// TryParse returns false instead of throwing exception on invalid input
// int.Parse throws FormatException if input is wrong


// q10
class Employee
{
    public int Id;
    public string Name;
    public Department Dept;

    public Employee(int id, string name, Department dept)
    {
        Id = id;
        Name = name;
        Dept = dept;
    }

    public override bool Equals(object obj)
    {
        if (obj is Employee other)
            return this.Id == other.Id;
        return false;
    }

    public override string ToString()
    {
        return Id + " " + Name + " " + Dept;
    }
}
// override Equals = compare by field values
// == by default compares references for classes
// for structs == is not available unless u overload it
// ToString is useful for printing and debugging


// q11 - generic Max method
class Helper
{
    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }
}
// yes generics can be constrained using where keyword
// example: where T : IComparable<T> means T must support comparison


// q12 - generic class Helper2
class Helper2<T>
{
    public static int SearchArray(T[] arr, T target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i].Equals(target))
                return i;
        }
        return -1;
    }

    public static void ReplaceArray(T[] arr, T oldVal, T newVal)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i].Equals(oldVal))
                arr[i] = newVal;
        }
    }
}
// generic method = one method works with any type
// generic class = whole class works with any type
// generic method is defined per method, generic class applies to all members


// q13 - non-generic Swap for Rectangle struct
struct RectangleStruct
{
    public double Length;
    public double Width;

    public RectangleStruct(double l, double w)
    {
        Length = l;
        Width = w;
    }

    public override string ToString()
    {
        return "Length=" + Length + " Width=" + Width;
    }
}
// generic swap is better because u write it once and use for any type
// non-generic means u write separate swap for each type


// q14 - Department class
class Department
{
    public string Name;

    public Department(string name)
    {
        Name = name;
    }

    public override bool Equals(object obj)
    {
        if (obj is Department other)
            return this.Name == other.Name;
        return false;
    }

    public override string ToString()
    {
        return Name;
    }
}
// overriding Equals in Department means comparison checks name not reference
// so searching by department works correctly


// q15 - Circle struct and class
struct CircleStruct
{
    public double Radius;
    public string Color;

    public CircleStruct(double r, string c) { Radius = r; Color = c; }

    public override bool Equals(object obj)
    {
        if (obj is CircleStruct other)
            return Radius == other.Radius && Color == other.Color;
        return false;
    }
}

class CircleClass
{
    public double Radius;
    public string Color;

    public CircleClass(double r, string c) { Radius = r; Color = c; }
}
// == not implemented by default for structs because they are value types
// compiler doesnt know which fields to compare
// u have to overload == manually or use Equals


class Program
{
    // q13 generic swap
    static void Swap<T>(T[] arr, int i, int j)
    {
        T temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }

    // problem 1 - generic reverse array
    static T[] ReverseArray<T>(T[] arr)
    {
        T[] result = new T[arr.Length];
        for (int i = 0; i < arr.Length; i++)
            result[i] = arr[arr.Length - 1 - i];
        return result;
    }

    // problem 4 - generic max element
    static T FindMax<T>(T[] arr) where T : IComparable<T>
    {
        T max = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i].CompareTo(max) > 0)
                max = arr[i];
        return max;
    }

    static void Main()
    {
        // q1
        /*
        foreach (Weekdays day in Enum.GetValues(typeof(Weekdays)))
            Console.WriteLine(day + " = " + (int)day);
        */

        // q2
        /*
        foreach (Grades g in Enum.GetValues(typeof(Grades)))
            Console.WriteLine(g + " = " + (short)g);
        */

        // q3
        /*
        Person p1 = new Person("Ahmed", "IT");
        Person p2 = new Person("Mohamed", "HR");
        Console.WriteLine(p1);
        Console.WriteLine(p2);
        */

        // q4
        /*
        SealedEmployee emp = new SealedEmployee();
        emp.Salary = 8000;
        emp.DisplaySalary();
        */

        // q5
        /*
        Console.WriteLine("perimeter = " + Utility.RectanglePerimeter(4, 5));
        */

        // q6
        /*
        ComplexNumber c1 = new ComplexNumber(2, 3);
        ComplexNumber c2 = new ComplexNumber(1, 4);
        Console.WriteLine("sum = " + (c1 + c2));
        Console.WriteLine("multiply = " + (c1 * c2));
        */

        // q7
        /*
        Console.WriteLine("Gender.Male = " + (byte)Gender.Male);
        Console.WriteLine("Gender.Female = " + (byte)Gender.Female);
        */

        // q8
        /*
        Console.WriteLine("100C = " + Utility.CelsiusToFahrenheit(100) + "F");
        Console.WriteLine("212F = " + Utility.FahrenheitToCelsius(212) + "C");
        */

        // q9
        /*
        Console.Write("enter grade: ");
        string input = Console.ReadLine();
        if (Enum.TryParse(input, out Grades grade))
            Console.WriteLine("grade = " + grade + " value = " + (short)grade);
        else
            Console.WriteLine("invalid grade");
        */

        // q10
        /*
        Department d1 = new Department("IT");
        Employee e1 = new Employee(1, "Ahmed", d1);
        Employee e2 = new Employee(1, "Ahmed", d1);
        Console.WriteLine(e1.Equals(e2));
        */

        // q11
        /*
        Console.WriteLine(Helper.Max(10, 20));
        Console.WriteLine(Helper.Max(3.5, 2.1));
        Console.WriteLine(Helper.Max("apple", "mango"));
        */

        // q12
        /*
        int[] nums = { 1, 2, 3, 2, 4 };
        Helper2<int>.ReplaceArray(nums, 2, 99);
        foreach (var n in nums) Console.Write(n + " ");
        Console.WriteLine();

        string[] words = { "hi", "bye", "hi" };
        Helper2<string>.ReplaceArray(words, "hi", "hello");
        foreach (var w in words) Console.Write(w + " ");
        */

        // q13 swap struct
        /*
        RectangleStruct r1 = new RectangleStruct(4, 2);
        RectangleStruct r2 = new RectangleStruct(7, 3);
        Console.WriteLine("before: " + r1 + " | " + r2);
        RectangleStruct[] rects = { r1, r2 };
        Swap(rects, 0, 1);
        Console.WriteLine("after: " + rects[0] + " | " + rects[1]);
        */

        // q14
        /*
        Department d = new Department("IT");
        Employee[] emps = {
            new Employee(1, "Ahmed", new Department("HR")),
            new Employee(2, "Sara", new Department("IT")),
            new Employee(3, "Ali", new Department("IT"))
        };
        foreach (var e in emps)
            if (e.Dept.Equals(d))
                Console.WriteLine(e);
        */

        // q15
        /*
        CircleStruct cs1 = new CircleStruct(5, "red");
        CircleStruct cs2 = new CircleStruct(5, "red");
        Console.WriteLine("struct Equals: " + cs1.Equals(cs2));

        CircleClass cc1 = new CircleClass(5, "red");
        CircleClass cc2 = new CircleClass(5, "red");
        Console.WriteLine("class == : " + (cc1 == cc2));    // false, different references
        Console.WriteLine("class Equals: " + cc1.Equals(cc2)); // false unless overridden
        */

        // problem 1 - reverse array
        /*
        int[] arr = { 1, 2, 3, 4, 5 };
        int[] reversed = ReverseArray(arr);
        foreach (var x in reversed) Console.Write(x + " ");
        */

        // problem 2 - generic stack
        /*
        MyStack<int> stack = new MyStack<int>(10);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        Console.WriteLine("peek: " + stack.Peek());
        Console.WriteLine("pop: " + stack.Pop());
        Console.WriteLine("peek after pop: " + stack.Peek());
        */

        // problem 3 - swap in array
        /*
        int[] arr = { 10, 20, 30 };
        Swap(arr, 0, 2);
        foreach (var x in arr) Console.Write(x + " ");
        */

        // problem 4 - find max
        int[] nums2 = { 3, 7, 1, 9, 4 };
        Console.WriteLine("max = " + FindMax(nums2));

    }
}

// problem 2 - generic stack class
class MyStack<T>
{
    private T[] data;
    private int top = -1;

    public MyStack(int size)
    {
        data = new T[size];
    }

    public void Push(T item)
    {
        data[++top] = item;
    }

    public T Pop()
    {
        return data[top--];
    }

    public T Peek()
    {
        return data[top];
    }
}