namespace labka_7;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Лабораторна робота №7: Події та делегати ===");
        Console.WriteLine();

        Task1();
        Console.WriteLine();

        Task2();
        Console.WriteLine();

        Task3();
    }

    static void Task1()
    {
        Console.WriteLine("=== Завдання 1: Захоплення контексту лямбда-виразами ===");

        List<Action> actions = [];

        for (int i = 1; i <= 5; i++)
        {
            actions.Add(() => Console.WriteLine($"  Значення i = {i}"));
        }

        Console.WriteLine("  Проблема: всі лямбди захопили одну змінну i:");
        foreach (var action in actions)
        {
            action();
        }

        actions.Clear();

        for (int i = 1; i <= 5; i++)
        {
            int copy = i;
            actions.Add(() => Console.WriteLine($"  Значення copy = {copy}"));
        }

        Console.WriteLine("  Виправлення: копіюємо i в локальну змінну:");
        foreach (var action in actions)
        {
            action();
        }

        Console.WriteLine("  Пояснення: лямбда-вираз захоплює змінну (reference), а не її значення.");
        Console.WriteLine("  Після завершення циклу i = 6, тому всі лямбди показують 6.");
        Console.WriteLine("  Рішення: створюємо копію на кожній ітерації — copy = i.");
    }

    static void Task2()
    {
        Console.WriteLine("=== Завдання 2: Делегат vs Подія ===");

        Console.WriteLine("  --- Демонстрація 'злому' публічного делегата ---");

        var terminal = new BankTerminal();

        terminal.OnMoneyWithdraw += amount =>
            Console.WriteLine($"  СМС-повідомлення: знято {amount} грн");

        Console.WriteLine("  Спроба викликати делегат ззовні без операції:");
        terminal.OnMoneyWithdraw?.Invoke(500);
        Console.WriteLine("  (Злом: викликано Invoke без реального зняття коштів)");

        Console.WriteLine("  Спроба обнулити підписників:");
        terminal.OnMoneyWithdraw = null!;
        Console.WriteLine("  (Злом: підписники видалені через присвоєння null)");

        terminal.Withdraw(500);
        Console.WriteLine("  (СМС не прийшло — підписників більше немає)");

        terminal.OnMoneyWithdraw += amount =>
            Console.WriteLine($"  СМС-повідомлення: знято {amount} грн");

        Console.WriteLine();
        Console.WriteLine("  --- Демонстрація захищеної події (event) ---");

        terminal.OnMoneyWithdrawEvent += amount =>
            Console.WriteLine($"  Email-сповіщення: знято {amount} грн");

        Console.WriteLine("  Спроба обнулити подію ззовні:");
        Console.WriteLine("  // terminal.OnMoneyWithdrawEvent = null; — ПОМИЛКА КОМПІЛЯЦІЇ");
        Console.WriteLine("  // terminal.OnMoneyWithdrawEvent?.Invoke(500); — ПОМИЛКА КОМПІЛЯЦІЇ");

        terminal.Withdraw(500);
        Console.WriteLine("  (Подію можна викликати лише всередині класу-власника)");

        Console.WriteLine();
        Console.WriteLine("  Висновок:");
        Console.WriteLine("  - public Action: можна викликати та обнуляти з будь-якого місця.");
        Console.WriteLine("  - public event Action: дозволено лише += та -= ззовні;");
        Console.WriteLine("    виклик (.Invoke) тільки всередині класу.");
    }

    static void Task3()
    {
        Console.WriteLine("=== Завдання 3: Багатоадресний Func та ланцюжок знижок ===");

        Func<double, double>? discountCalculator = null;

        discountCalculator += price =>
        {
            double result = price * 0.95;
            Console.WriteLine($"  Знижка 5%: {price} -> {result}");
            return result;
        };

        discountCalculator += price =>
        {
            double result = price * 0.90;
            Console.WriteLine($"  Знижка 10%: {price} -> {result}");
            return result;
        };

        discountCalculator += price =>
        {
            double result = price - 100;
            Console.WriteLine($"  Знижка 100 грн: {price} -> {result}");
            return result;
        };

        double price = 1000;
        double result = discountCalculator(price);
        Console.WriteLine($"  Фінальна ціна після multicast виклику: {result}");
        Console.WriteLine("  (Multicast Func повертає тільки результат ОСТАННЬОГО методу)");

        Console.WriteLine();
        Console.WriteLine("  --- Послідовне застосування знижок (ланцюжок) ---");

        var discounts = new List<Func<double, double>>
        {
            price => price * 0.95,
            price => price * 0.90,
            price => price - 100
        };

        double chainResult = price;
        foreach (var discount in discounts)
        {
            chainResult = discount(chainResult);
        }
        Console.WriteLine($"  Послідовний ланцюжок: {price} -> {chainResult}");

        Console.WriteLine();
        Console.WriteLine("  Висновок:");
        Console.WriteLine("  - Multicast делегат (Func) при виклику виконує всі методи,");
        Console.WriteLine("    але повертає значення лише останнього підписника.");
        Console.WriteLine("  - Для послідовного застосування потрібен явний ланцюжок");
        Console.WriteLine("    (результат попередньої знижки передається в наступну).");
    }
}
