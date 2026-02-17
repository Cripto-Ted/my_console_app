namespace XYZ;

public class Input
{
    public Random Random;

    public Input()
    {
        Random = new Random();
        
    }

    public int GetPlayerCommand()
    {
        Console.WriteLine("Введите номер: ");
        int intCommand;
        string input = Console.ReadLine();
        while (!int.TryParse(input, out intCommand))
        {
            Console.WriteLine("Комманда не найдена.");
            input = Console.ReadLine();
        }
        return intCommand;
    }
    
    public int GetAICommand(int maxCommadn)
    {
        
        int randomNumber = Random.Next(0, maxCommadn);
        return randomNumber;
    }
}