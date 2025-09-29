//1шаг
//int x = int.Parse(Console.ReadLine());
//int y = Convert.ToInt32 (Console.ReadLine());
//int result = x / y;
//Console.WriteLine (result);
//Console.WriteLine("Конец программы");

//try
//{
//    int a = 5;
//    int b = x / 5;

//}catch{


//    Console.WriteLine("Возникло исключение");

//}finally{

//    Console.WriteLine("Блок finally");

//}
//2шаг
//Console.WriteLine("конец программы");
//Console.Write("Введите первое число");
//double number1 = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите второе число");
//double number2 = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите операцию (+,-,*,/");
//string? op =  Console.ReadLine();
//double result = 0;
//if (op == "+") result = number1 + number2;
//else if (op == "-") result = number1 - number2;
//else if (op == "*") result = number1 * number2;
//else if (op == "/") result = number1 / number2;
//else if (op == "%") ;
//switch (op)
//{
//    case "+": result = number1 + number2; break;
//    case "-": result = number1 - number2; break;
//    case "*": result = number1 * number2; break;
//    case "/": result = number1 / number2; break;
//    default : Console.WriteLine("Неизвестная операция");

//} catch { 
//шаг3
//int number = 12;
//Console.WriteLine(number.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());


//int age = int.Parse("12");
//DateTime birthday = DateTime.Parse("4 july 1980");
//Console.WriteLine($"I was born {age} years ago");
//Console.WriteLine($"My Birthday is {birthday}");
//Console.WriteLine($"My Birthday is {birthday: D} ");

//int count = int.Parse("abc");

//4шаг
//Console.Write("Какой был макс бал по дисциплине?");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count))
//{
//    Console.WriteLine($"Это {count} баллов ");

//}
//else
//{
//    Console.WriteLine("некоректный вввод");
//}


//шаг5
//Console.WriteLine("Введите сумму ");
//string? amount = Console.ReadLine();
//try {
//    decimal amountalue = decimal.Parse(amount);

//} catch (FormatException ) when (amount.Contains("$"))

//6 шаг
//int x = int.MaxValue - 1;
//Console.WriteLine(x);
//x++;
//Console.WriteLine(x);
//x++;
//Console.WriteLine(x);
//x++;
//Console.WriteLine(x);
//checked {
//    int x = int.MaxValue - 1;
//    Console.WriteLine(x);
//    x++
//    Console.WriteLine(x);
//    x++;
//    Console.WriteLine(x);
//    x++;
//    Console.WriteLine(x);
    

//}

//static double Add(double a, double b) { 
//    return a + b; 
//}
//double a = 4,5;
//double b = 2;
//double answer  = Add(a,b);
//Console.WriteLine($"{a} + {b} = {answer}");
//Console.WriteLine("Нажмите enter чтобы продолжить ");
//Console.ReadLine();
