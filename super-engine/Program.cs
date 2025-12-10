//Задание 1
//Создайте структуру «Дробь». Она должна иметь поля
//для хранения числителя и знаменателя. Реализуйте следующую функциональность:
//■ Сложение дробей;
//■ Вычитание дробей;
//■ Умножение дробей;
//■ Деление дробей.

using System;

struct Fraction
{
    public int num;    
    public int den;  

    public Fraction(int n, int d)
    {
        num = n;
        den = d;
    }

    public Fraction Add(Fraction other)
    {
        Fraction r;
        r.num = num * other.den + other.num * den;
        r.den = den * other.den;
        return r;
    }

    public Fraction Sub(Fraction other)
    {
        Fraction r;
        r.num = num * other.den - other.num * den;
        r.den = den * other.den;
        return r;
    }

    public Fraction Mul(Fraction other)
    {
        Fraction r;
        r.num = num * other.num;
        r.den = den * other.den;
        return r;
    }

    public Fraction Div(Fraction other)
    {
        Fraction r;
        r.num = num * other.den;
        r.den = den * other.num;
        return r;
    }

    public override string ToString()
    {
        return num + "/" + den;
    }
}

class Program
{
    static void Main()
    {
        Fraction a = new Fraction(1, 2);
        Fraction b = new Fraction(3, 4);

        Console.WriteLine(a.Add(b));
        Console.WriteLine(a.Sub(b));
        Console.WriteLine(a.Mul(b));
        Console.WriteLine(a.Div(b));
    }
}

//Задание 2
//Создайте структуру «Комплексное число». Определите внутри неё необходимые поля и методы. Реализуйте
//следующую функциональность:
//■ Сложение комплексных чисел;
//■ Вычитание комплексных чисел;
//■ Умножение комплексных чисел;
//■ Деление комплексных чисел.
//Подробнее о комплексных числах и операциях над
//ними можно прочесть тут: https://en.wikipedia.org/wiki/
//Complex_number.
//Практическое задание

using System;

struct Complex
{
    public double re;
    public double im;

    public Complex(double r, double i)
    {
        re = r;
        im = i;
    }

    public Complex Add(Complex c)
    {
        return new Complex(re + c.re, im + c.im);
    }

    public Complex Sub(Complex c)
    {
        return new Complex(re - c.re, im - c.im);
    }

    public Complex Mul(Complex c)
    {
        double r = re * c.re - im * c.im;
        double i = re * c.im + im * c.re;
        return new Complex(r, i);
    }

    public Complex Div(Complex c)
    {
        double d = c.re * c.re + c.im * c.im;
        double r = (re * c.re + im * c.im) / d;
        double i = (im * c.re - re * c.im) / d;
        return new Complex(r, i);
    }

    public override string ToString()
    {
        return re + " + " + im + "i";
    }
}

class Program
{
    static void Main()
    {
        Complex a = new Complex(2, 3);
        Complex b = new Complex(1, -4);

        Console.WriteLine(a.Add(b));
        Console.WriteLine(a.Sub(b));
        Console.WriteLine(a.Mul(b));
        Console.WriteLine(a.Div(b));
    }
}

//Задание 3
//Создайте структуру «День рожденья». Определите
//внутри неё необходимые поля и методы. Реализуйте следующую функциональность:
//■ Установка даты дня рожденья;
//■ Определение дня недели, когда родился человек;
//■ Определение дня недели в указанном году, когда будет день рожденья у человека. Например, у человека
//день рожденья 1 апреля и нам нужно узнать какой это
//будет день в 2025 году. Правильный ответ: вторник;
//■ Определение количества дней до дня рожденья.
using System;

struct Birthday
{
    public int day;
    public int month;
    public int year;

    public void Set(int d, int m, int y)
    {
        day = d;
        month = m;
        year = y;
    }

    public string BornDayOfWeek()
    {
        DateTime dt = new DateTime(year, month, day);
        return dt.DayOfWeek.ToString();
    }

    public string DayOfWeekInYear(int y)
    {
        DateTime dt = new DateTime(y, month, day);
        return dt.DayOfWeek.ToString();
    }

    public int DaysToBirthday()
    {
        DateTime now = DateTime.Now;
        DateTime next = new DateTime(now.Year, month, day);

        if (next < now)
        {
            next = next.AddYears(1);
        }

        TimeSpan t = next - now;
        return t.Days;
    }
}

class Program
{
    static void Main()
    {
        Birthday b = new Birthday();
        b.Set(1, 4, 2005);

        Console.WriteLine(b.BornDayOfWeek());
        Console.WriteLine(b.DayOfWeekInYear(2025));
        Console.WriteLine(b.DaysToBirthday());
    }
}