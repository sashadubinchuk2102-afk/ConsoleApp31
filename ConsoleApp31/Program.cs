namespace ConsoleApp31
{
    class CreditCardException : Exception
    {

        public CreditCardException(string message) : base(message)
        {
        }

        public CreditCardException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }

    class CreditCard
    {
        public string CardNumber { get; private set; }
        public string OwnerName { get; private set; }
        public int CVC { get; private set; }
        public DateTime ExpireDate { get; private set; }

        public CreditCard(string cardNumber, string ownerName, int cvc, DateTime expireDate)
        {
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length != 16)
                throw new CreditCardException("Card number must contain 16 digits");

            foreach (char c in cardNumber)
            {
                if (!char.IsDigit(c))
                    throw new CreditCardException("Card number must contain only digits");
            }

            if (string.IsNullOrEmpty(ownerName))
                throw new CreditCardException("Owner name is empty");

            if (cvc < 100 || cvc > 999)
                throw new CreditCardException("CVC must contain 3 digits");

            if (expireDate < DateTime.Now)
                throw new CreditCardException("Card is expired");

            CardNumber = cardNumber;
            OwnerName = ownerName;
            CVC = cvc;
            ExpireDate = expireDate;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Card number: {CardNumber}");
            Console.WriteLine($"Owner: {OwnerName}");
            Console.WriteLine($"CVC: {CVC}");
            Console.WriteLine($"Expire date: {ExpireDate.ToShortDateString()}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                CreditCard card = new CreditCard(
                    "4441s111423456789",
                    "Sasha dubinchuk",
                    123,
                    new DateTime(2029, 12, 31)
                );

                card.ShowInfo();
            }
            catch (CreditCardException ex)
            {
                Console.WriteLine("Credit card exception!");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Program End...");
        }
    }
}
