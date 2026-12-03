using System.Linq.Expressions;

double first;double second;char operation;bool check=true;

    Console.WriteLine("число, число, операция(+,-,*,:)");
    do{
    try
    {
        Console.WriteLine("Для выхода в операцию запишите: '!'");
        Console.Write("Первое число: ");
        first = double.Parse(Console.ReadLine()!);
        Console.Write("Второе число: ");
        second = double.Parse(Console.ReadLine()!);
        Console.Write("Операция: ");
        operation = char.Parse(Console.ReadLine()!);
        UnknownOperation(operation);
        Console.Write("\nОтвет: ");
        switch (operation)
        {
            case '+':
                Console.WriteLine(first + second); break;

            case '-':
                Console.WriteLine(first - second); break;

            case '*':
                Console.WriteLine(first * second); break;

            case ':':
                if (second != 0.0){
                    Console.WriteLine((first / second)); break;
                }else{
                    throw new DivideByZeroException("Нет");
                }
            case '!':
                Console.WriteLine("нет"); check = false; break;
        }
    }catch(UnknownOperationException ex){
        Console.WriteLine(ex.Message);
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Нельзя делить на ноль");
    }
    catch (FormatException)
    {
        Console.WriteLine("Ну попросили же число");
    }
    catch (Exception)
    {
        Console.WriteLine("Ты как это сделал?");
    }

    finally { Console.WriteLine("------------------------\n"); }
    } while (check);


void UnknownOperation(char operation){
    if ("+-!:*".Contains(operation)!=true)
    {
        throw new UnknownOperationException("Такой операции нет");
    }
}

class UnknownOperationException : Exception
{
    public UnknownOperationException (string message) : base(message)
    {
    }
}