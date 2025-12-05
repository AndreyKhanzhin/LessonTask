using LessonTask;

public class Program()
{
    public static void Main()
    {
        List<Letter> letters = new List<Letter>();
        letters.Add(new Letter("Банк", "Задолженность", true));
        letters.Add(new Letter("Мама", "Привет", false));
        letters.Add(new Letter("Банк", "Вам одобрен кредит", false));
        letters.Add(new Letter("Банк", "Задолженность от 10.12.2023", true));
        letters.Add(new Letter("Городская рассылка", "Штормовое предупреждение", true));
        foreach (Letter l in letters)
        {
            if (l.Sender == "Банк")
            {
                Console.WriteLine($"Отправитель: {l.Sender}; Содержание: {l.Subject}; Важное: {l.IsImportant}");
            }
        }
    }
}
