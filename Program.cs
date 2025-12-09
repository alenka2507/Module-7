using System.Numerics;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;
using Итоговое_задание_модуль_7;
using static Cabbage;
using static Итоговое_задание_модуль_7.Program;

namespace Итоговое_задание_модуль_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Чтобы посмотреть каталог введите 1");
                Console.WriteLine("Чтобы посмотреть корзину введите 2");
                Console.WriteLine("Чтобы выйти из программы введите 0");
                int choice = CheckInput.MyChoice(0, 2);
                if (choice == 0) // закрываем программу, если ввели "0"
                {
                    Environment.Exit(0);
                }

                if (choice == 1) //переходим в каталог, если значение 1
                {
                   var catalog = new Catalog();
                    catalog.ShowProducts();
                }
                if (choice==2) //переходим в корзину (что набрал пользователь)
                {
                   Cart.ShowCart();
                }

                
            }
        }

        //Класс для передвижения по меню - для проверки введенных значений (чтобы соответствовало условию)
        public class CheckInput
        {
           public static int MyChoice (int min, int max) // проверяем введенное значение на условие "от 0 до 2"
            {
                while (true)
                {
                    string input = Console.ReadLine();
               
                    if (int.TryParse(input, out int choice))
                    {
                        if (choice >= min && choice <= max)
                        {
                            return choice; // корректное значение — возвращаем                      
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка: введите число от {min} до {max}");
                        }
                           
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка: введите значение от {min} до {max}");
                    }
                }

}
        }
        //Класс для 
       
    }
    }
public abstract class Product //класс для карточек товаров (ассортимент)
{
    public string Name { get; protected set; }
    public string Type { get; set; } = "";
    public double Price { get; set; } = 0.0; // цена за кг
    protected abstract double Unit { get; }

    public double TotalPrice => Price * Unit;
    public Product(string name)
    {
       Name = name;
    }
    
        public abstract void Options(); // абстрактный метод для задания доп. параметров карточки товара
}

public class Cabbage: Product //карточка товара "капуста"
{
        public Cabbage() : base("Капуста") { }
    public enum CabbageType // создаем виды капусты
    {
        Белокочанная = 1,
        Цветная = 2,
        Брюссельская = 3
    }
    public double Kg { get; set; } = 0.0; // количество кг
    protected override double Unit => Kg; // итоговая сумма за выбранный вид товара
       public override void Options() // ассортимент одного продукта
    {
        // словарь цен для каждого типа капусты
        Dictionary<CabbageType, double> cabbagePrices = new Dictionary<CabbageType, double>()
        {
            { CabbageType.Белокочанная, 80.0 },
            { CabbageType.Цветная, 120.0 },
            { CabbageType.Брюссельская, 150.0 }
        };
        
        Console.WriteLine("Вид капусты:");

        // Выводим все элементы enum для пользователя в виде списка
        foreach (CabbageType type in Enum.GetValues(typeof(CabbageType)))
        {
            Console.WriteLine($"{(int)type}. {type} — {cabbagePrices[type]} руб/кг");
        }

        Console.WriteLine("Введите номер товара для добавления в корзину \nВведите 0 для возврата в каталог");
        int choice = CheckInput.MyChoice(0, 3); //проверяем введенные значения
        if (choice == 0) return; // возврат в каталог
        
        // если выбрали вид капусты (ввели 1-3) - добавлем в заказ
        var selectedType = (CabbageType)choice;

        Console.Write($"Введите количество кг для {selectedType.ToString()} капусты: ");
        double EnterKg;
        while (true) // проверяем введенное значение - должно быть неотрицательно число с разделителем - точкой.
        {
            string input = Console.ReadLine();

            if (double.TryParse(input, out EnterKg) && EnterKg >= 0)
            {
                break; // ввод корректный — выходим из цикла
            }
            Console.WriteLine("Ошибка ввода. Введите число (можно с разделителем - запятой):");
        }

        //создаем новый экземпляр класса - выбор пользователя
        var selectedCabbage = new Cabbage
        {
            Type = selectedType.ToString(),
            Price = cabbagePrices[selectedType],
            Kg = EnterKg
        };
        Cart.AddOrder(selectedCabbage);
        Console.WriteLine($"\nДобавлено в корзину: {selectedCabbage.Name} ({selectedCabbage.Type}) — " +
                          $"{selectedCabbage.Kg} кг х {selectedCabbage.Price} руб = {selectedCabbage.TotalPrice} руб\n");
    }
}
public class Apple : Product //карточка товара "яблоко"
{
    public Apple() : base("Яблоки") { }
    public enum AppleType // создаем виды яблок
    {
        Красное = 1,
        Зеленое = 2,
        Желтое = 3
    }
    public int Num { get; set; } = 0; // количество штук
    protected override double Unit => Num;

    public override void Options() // ассортимент одного продукта
    {
        // словарь цен для каждого типа яблока
        Dictionary<AppleType, double> applePrices = new Dictionary<AppleType, double>()
        {
            { AppleType.Красное, 24.80 },
            { AppleType.Зеленое , 44.99 },
            { AppleType.Желтое , 33.5 }
        };

        Console.WriteLine("Сорт яблок");

        // Выводим все элементы enum для пользователя в виде списка
        foreach (AppleType type in Enum.GetValues(typeof(AppleType)))
        {
            Console.WriteLine($"{(int)type}. {type} — {applePrices[type]} руб/шт.");
        }

        Console.WriteLine("Введите номер товара для добавления в корзину \nВведите 0 для возврата в каталог");
        int choice = CheckInput.MyChoice(0, 3); //проверяем введенные значения
        if (choice == 0) return; // возврат в каталог

        // если выбрали вид капусты (ввели 1-3) - добавлем в заказ
        var selectedType = (AppleType)choice;

        Console.Write($"Введите количество шт {selectedType.ToString()} яблоко: ");
        int EnterNum;
        while (true)
            {
                string input = Console.ReadLine();

                if (int.TryParse(input, out EnterNum) && EnterNum >= 0)
                {
                    break; // ввод корректный — выходим из цикла
                }

                Console.WriteLine("Ошибка ввода. Введите целое неотрицательное число:");
            }

        //создаем новый экземпляр класса - выбор пользователя
        var selectedApple = new Apple
        {
            Type = selectedType.ToString(),
            Price = applePrices[selectedType],
            Num = EnterNum,
            
        };
        Cart.AddOrder(selectedApple);
        Console.WriteLine($"\nДобавлено в корзину: {selectedApple.Name} ({selectedApple.Type}) — " +
                          $"{selectedApple.Num} шт * {selectedApple.Price} руб = {selectedApple.TotalPrice} руб\n");
    }
}
// Каталог товаров 
public class Catalog
{
    private List<Product> products = new List<Product>(); //private чтобы изменение проводилось только методами текущего класса
        public Catalog()
    {
        // Ищем все классы-наследники Product
        var productTypes = Assembly.GetExecutingAssembly() 
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(Product)) && !t.IsAbstract);
        // создаем список продуктов
        foreach (var type in productTypes)
        {
            Product product = (Product)Activator.CreateInstance(type);//создаём новый объект типа Product с помощью конструктора без параметров
            products.Add(product);
            productTypes = productTypes.OrderBy(t => t.Name).ToList(); //сортируем по наименованию
        }
    }
    //Выводим Name всех классов - наследников Product (список товаров, внесенных в программу)
    public void ShowProducts()
    {
        while (true)
        {

            Console.WriteLine("\nКаталог:");
            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {products[i].Name}");
            }
            Console.WriteLine("Введите номер товара для выбора вида \nВведите 0 для возврата в меню");
            int choice = CheckInput.MyChoice(0, products.Count); //проверяем введенные значения
            if (choice == 0) return; // возврат в каталог
            else // выводим доп.инфо по товару
            {
                products[choice - 1].Options();
            }
        }
    }

}

abstract class Delivery
{
    public string Address { get; protected set; }

    public abstract void SetAddress();
}

//Доставка на дом
class HomeDelivery : Delivery
{
    public override void SetAddress()
    {
        Console.WriteLine("Введите адрес для доставки на дом:");
        Address = Console.ReadLine();
    }
}

//Доставка в пункт выдачи
class PickPointDelivery : Delivery
{
    private List<string> points = new List<string>()
    {
        "ПВЗ №1 — ул. Ленина, 10",
        "ПВЗ №2 — пр. Мира, 22",
        "ПВЗ №3 — ул. Победы, 44"
    };

    public override void SetAddress()
    {
        Console.WriteLine("Выберите пункт выдачи:");

        for (int i = 0; i < points.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {points[i]}");
        }

        int choice = Program.CheckInput.MyChoice(1, points.Count);
        Address = points[choice - 1];
    }
}
//Корзина
public class Cart
{
    private static List<Product> cart = new List<Product>();
   
    public static void AddOrder(Product product)
    {
        cart.Add(product);
    }

    //просмотр заказа
    public static void ShowCart()
    {
        Console.WriteLine("\nКорзина:");

        // Если корзина пуста
        if (cart.Count == 0)
        {
            Console.WriteLine("Корзина пуста.");
            Console.WriteLine("Чтобы посмотреть каталог введите 1");
            Console.WriteLine("Чтобы выйти из программы введите 0");

            int choice1 = CheckInput.MyChoice(0, 1);

            if (choice1 == 0)
                Environment.Exit(0);

            if (choice1 == 1)
            {
                var catalog = new Catalog();
                catalog.ShowProducts();
            }

            return;
        }


        // Если в корзине что-то есть
        double Total = 0.0;

        foreach (var i in cart)
        {
            Console.WriteLine($"- {i.Name} ({i.Type}) - {i.TotalPrice} руб.");
            Total += i.TotalPrice;
        }

        Console.WriteLine($"Итого: {Total}");
        Console.WriteLine("Чтобы вернуться в главное меню введите 1");
        Console.WriteLine("Чтобы оформить заказ введите 2");

        int choice = CheckInput.MyChoice(1, 2);

        if (choice == 1)
            return;


        //Оформление заказа
        Console.WriteLine("\nВыберите способ доставки:");
        Console.WriteLine("1 — доставка на дом");
        Console.WriteLine("2 — пункт выдачи");

        int dChoice = CheckInput.MyChoice(1, 2);

        Delivery delivery;

        if (dChoice == 1)
            delivery = new HomeDelivery();
        else
            delivery = new PickPointDelivery();

        // Ввод адреса
        delivery.SetAddress();

        // Создаем заказ
        var order = new Order<Delivery, string>()
        {
            NumberOrder = new Random().Next(1000, 9999),
            Delivery = delivery,
            Description = "Заказ продуктов",
            ExtraData = ""
        };

        Console.WriteLine($"\nЗаказ №{order.NumberOrder} успешно оформлен!");
        order.DisplayAddress();
        Console.WriteLine("Спасибо за покупку!");

        // Очищаем корзину
        cart.Clear();

        Console.WriteLine("\nНажмите Enter, чтобы вернуться в меню...");
        Console.ReadLine();
    }




}

    //Заказ
    class Order<TDelivery, TStruct>
     where TDelivery : Delivery
    {
        public int NumberOrder;
        public TDelivery Delivery;
        public string Description;
        public TStruct ExtraData;

        public void DisplayAddress()
        {
            Console.WriteLine($"\nАдрес доставки: {Delivery.Address}");
        }
    }
 

   

  




