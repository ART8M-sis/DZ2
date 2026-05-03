namespace DZ2
{
    public class InfoMessage
    {
        public static void ShowMessage(string message)
        {
            Console.WriteLine($"Інформаційне повідомлення: {message}");
        }

        public static void ShowCurrentDateTime()
        {
            Console.WriteLine($"Поточна дата та час: {DateTime.Now}");
        }
    }
}