using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Subject subject = new Subject();

        Console.Write("Введіть кількість учасників аукціону: ");
        int participantCount = Convert.ToInt32(Console.ReadLine());

        string[] participantNames = new string[participantCount];

        for (int i = 0; i < participantCount; i++)
        {
            Console.Write("Введіть ім'я учасника " + (i + 1) + ": ");
            participantNames[i] = Console.ReadLine();
            new Observer(subject, participantNames[i]);
        }

        Console.Write("Введіть кількість пропозицій: ");
        int lotCount = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("Початок аукціону...");
        Console.WriteLine();

        for (int i = 0; i < lotCount; i++)
        {
            Console.WriteLine("Пропозиція " + (i + 1));

            Console.Write("Введіть назву пропозиції: ");
            string lotName = Console.ReadLine();

            Console.Write("Введіть початкову ціну: ");
            int startPrice = Convert.ToInt32(Console.ReadLine());

            subject.OpenLot(lotName, startPrice);

            Console.WriteLine("Для завершення введіть слово: кінець");

            int bidNumber = 1;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Ставка " + bidNumber);

                Console.Write("Хто підняв картку: ");
                string bidderName = Console.ReadLine();

                if (IsFinishCommand(bidderName))
                {
                    subject.CloseLot();
                    break;
                }

                while (!IsParticipantExists(participantNames, bidderName))
                {
                    Console.Write("Такого учасника немає. Введіть ім'я ще раз: ");
                    bidderName = Console.ReadLine();

                    if (IsFinishCommand(bidderName))
                    {
                        subject.CloseLot();
                        break;
                    }
                }

                if (IsFinishCommand(bidderName))
                {
                    break;
                }

                Console.Write("Введіть ціну: ");
                int price = Convert.ToInt32(Console.ReadLine());

                subject.MakeBid(bidderName, price);
                bidNumber++;
            }

            Console.WriteLine();
        }

        Console.WriteLine("Аукціон завершено.");
        Console.ReadKey();
    }

    static bool IsParticipantExists(string[] participantNames, string bidderName)
    {
        for (int i = 0; i < participantNames.Length; i++)
        {
            if (participantNames[i].Equals(bidderName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    static bool IsFinishCommand(string text)
    {
        return text.Equals("кінець", StringComparison.OrdinalIgnoreCase);
    }
}

class Subject
{
    public delegate void Callback(string state, string bidderName);

    public event Callback Notify = delegate { };

    string lotName = "";
    int startPrice = 0;
    int currentPrice = 0;
    string winnerName = "";

    public string SubjectState
    {
        get;
        set;
    } = "";

    public void OpenLot(string name, int price)
    {
        lotName = name;
        startPrice = price;
        currentPrice = price;
        winnerName = "";

        Console.WriteLine();
        Console.WriteLine("Ведучий оголосив пропозицію: " + lotName);
        Console.WriteLine("Початкова ціна: " + startPrice + " грн");
    }

    public void MakeBid(string bidderName, int price)
    {
        if (price > currentPrice)
        {
            currentPrice = price;
            winnerName = bidderName;
            SubjectState = "Нова ставка по пропозиції \"" + lotName + "\": " + currentPrice + " грн від учасника " + bidderName;
            Console.WriteLine("Ведучий прийняв ставку: " + currentPrice + " грн");
            Notify(SubjectState, bidderName);
        }
        else
        {
            Console.WriteLine("Ведучий відхилив ставку. Потрібно більше ніж " + currentPrice + " грн.");
        }
    }

    public void CloseLot()
    {
        Console.WriteLine();
        Console.WriteLine("Підсумок ставки:");

        if (winnerName != "")
        {
            Console.WriteLine("Лот \"" + lotName + "\" забрав учасник " + winnerName + " за " + currentPrice + " грн.");
        }
        else
        {
            Console.WriteLine("Лот \"" + lotName + "\" не продано.");
        }
    }
}

interface IObserver
{
    void Update(string state, string bidderName);
}

class Observer : IObserver
{
    string name;
    Subject subject;
    string state;

    public Observer(Subject subject, string name)
    {
        this.subject = subject;
        this.name = name;
        state = "";
        subject.Notify += Update;
    }

    public void Update(string subjectState, string bidderName)
    {
        if (!name.Equals(bidderName, StringComparison.OrdinalIgnoreCase))
        {
            state = subjectState;
            Console.WriteLine("Учасник " + name + " отримав повідомлення: " + state);
        }
    }
}