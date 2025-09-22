namespace AbstractUser
{
    public class Admin : User
    {
        public override void ShowMenu()
        {
            Console.WriteLine("Admin meny");
        }
    }
}