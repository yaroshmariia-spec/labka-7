namespace labka_7;

public class MainForm : Form
{
    private readonly Button btnTask1;
    private readonly Button btnTask2;
    private readonly Button btnTask3;
    private readonly RichTextBox txtOutput;

    public MainForm()
    {
        Text = "Лабораторна робота №7: Події та делегати";
        Size = new Size(700, 500);
        StartPosition = FormStartPosition.CenterScreen;

        btnTask1 = new Button { Text = "Завдання 1", Location = new Point(12, 12), Size = new Size(150, 40) };
        btnTask2 = new Button { Text = "Завдання 2", Location = new Point(170, 12), Size = new Size(150, 40) };
        btnTask3 = new Button { Text = "Завдання 3", Location = new Point(328, 12), Size = new Size(150, 40) };

        txtOutput = new RichTextBox
        {
            Location = new Point(12, 60),
            Size = new Size(660, 390),
            ReadOnly = true,
            Font = new Font("Consolas", 10),
            WordWrap = false,
            ScrollBars = RichTextBoxScrollBars.Both
        };

        Controls.AddRange([btnTask1, btnTask2, btnTask3, txtOutput]);

        btnTask1.Click += (_, _) => RunTask1();
        btnTask2.Click += (_, _) => RunTask2();
        btnTask3.Click += (_, _) => RunTask3();
    }

    private void AppendLine(string text)
    {
        txtOutput.AppendText(text + Environment.NewLine);
    }

    // ===== Завдання 1 =====
    private void RunTask1()
    {
        txtOutput.Clear();
        AppendLine("=== Завдання 1: Захоплення контексту лямбда-виразами ===");
        AppendLine("");

        List<Action> actions = [];

        for (int i = 1; i <= 5; i++)
        {
            actions.Add(() => AppendLine($"  Значення i = {i}"));
        }

        AppendLine("Проблема: всі лямбди захопили одну змінну i:");
        foreach (var action in actions)
        {
            action();
        }

        actions.Clear();

        for (int i = 1; i <= 5; i++)
        {
            int copy = i;
            actions.Add(() => AppendLine($"  Значення copy = {copy}"));
        }

        AppendLine("");
        AppendLine("Виправлення: копіюємо i в локальну змінну:");
        foreach (var action in actions)
        {
            action();
        }

        AppendLine("");
        AppendLine("Пояснення: лямбда-вираз захоплює змінну (reference), а не її значення.");
        AppendLine("Після завершення циклу i = 6, тому всі лямбди показують 6.");
        AppendLine("Рішення: створюємо копію на кожній ітерації — copy = i.");
    }

    // ===== Завдання 2 =====
    private void RunTask2()
    {
        txtOutput.Clear();
        AppendLine("=== Завдання 2: Делегат vs Подія ===");
        AppendLine("");

        AppendLine("--- Демонстрація 'злому' публічного делегата ---");
        AppendLine("");

        var terminal = new BankTerminal();

        terminal.OnMoneyWithdraw += amount =>
            AppendLine($"  СМС-повідомлення: знято {amount} грн");

        AppendLine("Спроба викликати делегат ззовні без операції:");
        terminal.OnMoneyWithdraw?.Invoke(500);
        AppendLine("  (Злом: викликано Invoke без реального зняття коштів)");
        AppendLine("");

        AppendLine("Спроба обнулити підписників:");
        terminal.OnMoneyWithdraw = null!;
        AppendLine("  (Злом: підписники видалені через присвоєння null)");
        AppendLine("");

        AppendLine("Виклик Withdraw після обнулення делегата:");
        AppendLine("  BankTerminal: Зняття 500 грн...");
        terminal.Withdraw(500);
        AppendLine("  (СМС не прийшло — підписників більше немає)");
        AppendLine("");

        terminal.OnMoneyWithdraw += amount =>
            AppendLine($"  СМС-повідомлення: знято {amount} грн");

        AppendLine("--- Демонстрація захищеної події (event) ---");
        AppendLine("");

        terminal.OnMoneyWithdrawEvent += amount =>
            AppendLine($"  Email-сповіщення: знято {amount} грн");

        AppendLine("Спроба обнулити подію ззовні:");
        AppendLine("  // terminal.OnMoneyWithdrawEvent = null; — ПОМИЛКА КОМПІЛЯЦІЇ");
        AppendLine("  // terminal.OnMoneyWithdrawEvent?.Invoke(500); — ПОМИЛКА КОМПІЛЯЦІЇ");
        AppendLine("");

        AppendLine("Виклик Withdraw (подія викликається всередині класу):");
        AppendLine("  BankTerminal: Зняття 500 грн...");
        terminal.Withdraw(500);
        AppendLine("");

        AppendLine("Висновок:");
        AppendLine("- public Action: можна викликати та обнуляти з будь-якого місця.");
        AppendLine("- public event Action: дозволено лише += та -= ззовні;");
        AppendLine("  виклик (.Invoke) тільки всередині класу.");
    }

    // ===== Завдання 3 =====
    private void RunTask3()
    {
        txtOutput.Clear();
        AppendLine("=== Завдання 3: Багатоадресний Func та ланцюжок знижок ===");
        AppendLine("");

        Func<double, double>? discountCalculator = null;

        discountCalculator += price =>
        {
            double result = price * 0.95;
            AppendLine($"  Знижка 5%: {price} -> {result}");
            return result;
        };

        discountCalculator += price =>
        {
            double result = price * 0.90;
            AppendLine($"  Знижка 10%: {price} -> {result}");
            return result;
        };

        discountCalculator += price =>
        {
            double result = price - 100;
            AppendLine($"  Знижка 100 грн: {price} -> {result}");
            return result;
        };

        double price = 1000;
        double result = discountCalculator(price);
        AppendLine("");
        AppendLine($"Фінальна ціна після multicast виклику: {result}");
        AppendLine("(Multicast Func повертає тільки результат ОСТАННЬОГО методу)");
        AppendLine("");

        AppendLine("--- Послідовне застосування знижок (ланцюжок) ---");

        var discounts = new List<Func<double, double>>
        {
            p => p * 0.95,
            p => p * 0.90,
            p => p - 100
        };

        double chainResult = price;
        foreach (var discount in discounts)
        {
            chainResult = discount(chainResult);
        }
        AppendLine($"Послідовний ланцюжок: {price} -> {chainResult}");
        AppendLine("");

        AppendLine("Висновок:");
        AppendLine("- Multicast делегат (Func) виконує всі методи,");
        AppendLine("  але повертає значення лише останнього підписника.");
        AppendLine("- Кожен метод отримує початкове значення, а не результат попереднього.");
        AppendLine("- Для послідовного застосування потрібен явний ланцюжок");
        AppendLine("  (результат попередньої знижки передається в наступну).");
    }
}
