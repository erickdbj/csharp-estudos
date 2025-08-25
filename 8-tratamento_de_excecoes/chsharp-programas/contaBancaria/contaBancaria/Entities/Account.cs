using contaBancaria.Entities.Exceptions;

namespace contaBancaria.Entities
{
    internal class Account
    {
        public int Number { get; set; }
        public string? Holder {  get; set; }
        public double Balance { get; set; }
        public double WithDrawLimit { get; set; }
        public Account() 
        { 
        }

        public Account(int number, string? holder, double balance, double withDrawLimit) 
        {
            Number = number;
            Holder = holder;
            Balance = balance;
            WithDrawLimit = withDrawLimit;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public void WithDraw(double amount)
        {
            if (Balance < amount)
            {
                throw new AccountException("Not enough balance");
            }

            if (amount >  Balance)
            {
                throw new AccountException("The amount exceeds your balance account");
            }

            if (amount >  WithDrawLimit)
            {
                throw new AccountException("The amount exceeds Withdraw limit");
            }

            Balance -= amount;
        }
    }
}
