namespace Command
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class BankAccount
    {
        public decimal Balance {private set; get;}

        public void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine($"Đã nạp {amount}");
        }

        public void Withdraw(decimal amount)
        {
            Balance -= amount;
            Console.WriteLine($"Đã rút {amount}");
        }

        public class DepositCommand : ICommand
        {
            private readonly BankAccount _account;
            private readonly decimal _amount;

            public DepositCommand(BankAccount bankAccount, decimal amount)
            {
                _account = bankAccount;
                _amount = amount;
            }

            public void Execute()
            {
                _account.Deposit(_amount);
            }

            public void Undo()
            {
                _account.Deposit(_amount);
            }
        }
    }

    public class TransactionManager
    {
        private readonly Stack<ICommand> _history = new Stack<ICommand>();

        public void ExecuteTransaction(ICommand command)
        {
            command.Execute();
            _history.Push(command);
        }

        public void UndoLastTransaction()
        {
            if (_history.Count > 0)
            {
                var lastCommand = _history.Pop();
                lastCommand.Undo();
            }
        }
    }
}