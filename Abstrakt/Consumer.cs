namespace AbstractUser
{
    public class Customer : User
    {
        public override void ShowMenu()
        {
            Console.WriteLine("Customer menu");
        }
    }
}