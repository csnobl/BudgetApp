using BudgetApp.Helpers;
using BudgetApp.Models;
using BudgetApp.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BudgetApp.Commands;
using System.Printing;
using System.Diagnostics.Eventing.Reader;

namespace BudgetApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IRecurringTransactionRepository _recurringTransactionRepository;

        private int _selectedYear;
        private int _selectedMonth;
        public MainViewModel()
        {
            _transactionRepository = new TransactionRepository();
            _recurringTransactionRepository = new RecurringTransactionRepository();

            var now = DateTime.Now;
            _selectedYear = now.Year;
            _selectedMonth = now.Month;

            Transactions = new ObservableCollection<Transaction>();
            RecurringTransactionsForMonth = new ObservableCollection<RecurringTransaction>();

            NewRecurringFrequency = "Monthly";
            NewRecurringStartDate = new DateTime(_selectedYear, _selectedMonth, 1);
            NewRecurringEndDate = null;
            NewRecurringMonth = null;
            NewRecurringCategory = string.Empty;
            NewRecurringAmountText = string.Empty;
            NewRecurringIsIncome = false;

            AddTransactionCommand = new DelegateCommand(async _ => await AddTransactionAsync(), _ => CanAddTransaction());

            AddRecurringTransactionCommand = new DelegateCommand(async _ =>
            await AddRecurringTransactionAsync(), _ => CanAddRecurringTransaction());

            DeleteTransactionCommand = new DelegateCommand(async _ =>
            await DeleteSelectedTransactionAsync(), _ => CanDeleteTransaction());

            DeleteRecurringTransactionCommand = new DelegateCommand(async _ =>
            await DeleteSelectedRecurringTransactionAsync(), _ => CanDeleteRecurringTransaction());

            PreviousMonthCommand = new DelegateCommand(async _ =>
            await ChangeMonthAsync(-1));

            NextMonthCommand = new DelegateCommand(async _ =>
            await ChangeMonthAsync(1));
        }

        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear != value)
                {
                    _selectedYear = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(SelectedMonthDisplay));
                }
            }
        }

        public int SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                if (_selectedMonth != value)
                {
                    _selectedMonth = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(SelectedMonthDisplay));
                }
            }
        }

        public string SelectedMonthDisplay =>
            new DateTime(SelectedYear, SelectedMonth, 1).ToString("Y");

        public ObservableCollection<Transaction> Transactions { get; }
        public ObservableCollection<RecurringTransaction> RecurringTransactionsForMonth { get; }

        private decimal _totalIncome;
        public decimal TotalIncome
        {
            get => _totalIncome;
            set
            {
                if (_totalIncome != value)
                {
                    _totalIncome = value;
                    RaisePropertyChanged();
                }
            }
        }

        private decimal _totalExpenses;
        public decimal TotalExpenses
        {
            get => _totalExpenses;
            set
            {
                if (_totalExpenses != value)
                {
                    _totalExpenses = value;
                    RaisePropertyChanged();
                }
            }
        }

        private decimal _netBalance;
        public decimal NetBalance
        {
            get => _netBalance;
            set
            {
                if (_netBalance != value)
                {
                    _netBalance = value;
                    RaisePropertyChanged();
                }
            }
        }

        private string _newCategory = string.Empty;
        public string NewCategory
        {
            get => _newCategory;
            set
            {
                if (_newCategory != value)
                {
                    _newCategory = value;
                    RaisePropertyChanged();
                    (AddTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private string _newAmountText = string.Empty;
        public string NewAmountText
        {
            get => _newAmountText;
            set
            {
                if (_newAmountText != value)
                {
                    _newAmountText = value;
                    RaisePropertyChanged();
                    (AddTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }

            }
        }

        private bool _newIsIncome;
        public bool NewIsIncome
        {
            get => _newIsIncome;
            set
            {
                if (!_newIsIncome.Equals(value))
                {
                    _newIsIncome = value;
                    RaisePropertyChanged();
                }
            }
        }

        private string _newRecurringCategory = string.Empty;
        public string NewRecurringCategory
        {
            get => _newRecurringCategory;
            set
            {
                if (_newRecurringCategory != value)
                {
                    _newRecurringCategory = value;
                    RaisePropertyChanged();
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private string _newRecurringAmountText = string.Empty;
        public string NewRecurringAmountText
        {
            get => _newRecurringAmountText;
            set
            {
                if (_newRecurringAmountText != value)
                {
                    _newRecurringAmountText = value;
                    RaisePropertyChanged();
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private bool _newRecurringIsIncome;
        public bool NewRecurringIsIncome
        {
            get => _newRecurringIsIncome;
            set
            {
                if (!_newRecurringIsIncome.Equals(value))
                {
                    _newRecurringIsIncome = value;
                    RaisePropertyChanged();
                }
            }
        }

        private string _newRecurringFrequency = "Monthly";
        public string NewRecurringFrequency
        {
            get => _newRecurringFrequency;
            set
            {
                if (_newRecurringFrequency != value)
                {
                    _newRecurringFrequency = value;
                    RaisePropertyChanged();
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private DateTime _newRecurringStartDate;
        public DateTime NewRecurringStartDate
        {
            get => _newRecurringStartDate;
            set
            {
                if (_newRecurringStartDate != value)
                {
                    _newRecurringStartDate = value;
                    RaisePropertyChanged();
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private DateTime? _newRecurringEndDate;
        public DateTime? NewRecurringEndDate
        {
            get => _newRecurringEndDate;
            set
            {
                if (_newRecurringEndDate != value)
                {
                    _newRecurringEndDate = value;
                    RaisePropertyChanged();
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private int? _newRecurringMonth;
        public int? NewRecurringMonth
        {
            get => _newRecurringMonth;
            set
            {
                if (_newRecurringMonth != value)
                {
                    _newRecurringMonth = value;
                    RaisePropertyChanged();
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private Transaction? _selectedTransaction;
        public Transaction? SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                if (_selectedTransaction != value)
                {
                    _selectedTransaction = value;
                    RaisePropertyChanged();
                    (DeleteTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();

                    if (_selectedTransaction != null)
                    {
                        NewCategory = _selectedTransaction.Category;
                        NewAmountText = _selectedTransaction.Amount.ToString("0.##");
                        NewIsIncome = _selectedTransaction.IsIncome;

                        IsEditingTransaction = true;
                    }
                    else
                    {
                        IsEditingTransaction = false;
                    }
                }
            }
        }

        private RecurringTransaction? _selectedRecurringTransaction;
        public RecurringTransaction? SelectedRecurringTransaction
        {
            get => _selectedRecurringTransaction;
            set
            {
                if (value != _selectedRecurringTransaction)
                {
                    _selectedRecurringTransaction = value;
                    RaisePropertyChanged();
                    (DeleteRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();

                    if (SelectedRecurringTransaction != null)
                    {
                        NewRecurringCategory = SelectedRecurringTransaction.Category;
                        NewRecurringAmountText = SelectedRecurringTransaction.Amount.ToString("0.##");
                        NewRecurringIsIncome = SelectedRecurringTransaction.IsIncome;
                        NewRecurringFrequency = SelectedRecurringTransaction.Frequency;
                        NewRecurringStartDate = SelectedRecurringTransaction.StartDate;
                        NewRecurringEndDate = SelectedRecurringTransaction.EndDate;
                        NewRecurringMonth = SelectedRecurringTransaction.Month;

                        IsEditingRecurringTransaction = true;
                    }
                    else
                    {
                        IsEditingRecurringTransaction = false;
                    }
                }
            }
        }

        private bool _isEditingTransaction;
        public bool IsEditingTransaction
        {
            get => _isEditingTransaction;
            set
            {
                if (_isEditingTransaction != value)
                {
                    _isEditingTransaction = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TransactionActionButtonText));
                    (AddTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private bool _isEditingRecurringTransaction;
        public bool IsEditingRecurringTransaction
        {
            get => _isEditingRecurringTransaction;
            set
            {
                if (_isEditingRecurringTransaction != value)
                {
                    _isEditingRecurringTransaction = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(RecurringTransactionActionButtonText));
                    (AddRecurringTransactionCommand as DelegateCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public string TransactionActionButtonText =>
            IsEditingTransaction ? "Update" : "Add";

        public string RecurringTransactionActionButtonText =>
            IsEditingRecurringTransaction ? "Update" : "Add";

        public ICommand AddTransactionCommand { get; }
        public ICommand AddRecurringTransactionCommand { get; }
        public ICommand DeleteTransactionCommand { get; }
        public ICommand DeleteRecurringTransactionCommand { get; }
        public ICommand PreviousMonthCommand { get; }
        public ICommand NextMonthCommand { get; }

        public async Task LoadCurrentMonthAsync()
        {
            var transactions = await _transactionRepository.GetTransactionsForMonthAsync(SelectedYear, SelectedMonth);

            Transactions.Clear();
            foreach (var transaction in transactions)
            {
                Transactions.Add(transaction);
            }

            var recurringTransactions = await _recurringTransactionRepository.GetForMonthAsync(SelectedYear, SelectedMonth);

            RecurringTransactionsForMonth.Clear();
            foreach (var recurringTransaction in recurringTransactions)
            {
                RecurringTransactionsForMonth.Add(recurringTransaction);
            }

            var (totalIncome, totalExpenses, netBalance) =
                BudgetCalculator.CalculcateTotals(transactions, recurringTransactions);

            TotalIncome = totalIncome;
            TotalExpenses = totalExpenses;
            NetBalance = netBalance;
        }

        public async Task AddTransactionAsync()
        {
            decimal amount = decimal.Parse(NewAmountText);

            if (IsEditingTransaction == false)
            {

                var transaction = new Transaction
                {
                    Category = NewCategory,
                    Amount = amount,
                    IsIncome = NewIsIncome,
                    Year = SelectedYear,
                    Month = SelectedMonth,
                };

                await _transactionRepository.AddTransactionAsync(transaction);
            }
            else
            {
                if (SelectedTransaction == null)
                    return;

                SelectedTransaction.Category = NewCategory;
                SelectedTransaction.Amount = amount;
                SelectedTransaction.IsIncome = NewIsIncome;
                SelectedTransaction.Year = SelectedYear;
                SelectedTransaction.Month = SelectedMonth;

                await _transactionRepository.UpdateTransactionAsync(SelectedTransaction);
            }

            await LoadCurrentMonthAsync();

            NewCategory = string.Empty;
            NewAmountText = "";
            NewIsIncome = false;

            SelectedTransaction = null;
            IsEditingTransaction = false;
        }

        public bool CanAddTransaction()
        {
            if (string.IsNullOrWhiteSpace(NewCategory))
                return false;

            if (!decimal.TryParse(NewAmountText, out decimal amount))
                return false;

            if (amount <= 0)
                return false;

            return true;
        }

        private async Task AddRecurringTransactionAsync()
        {
            decimal amount = decimal.Parse(NewRecurringAmountText);

            if (!IsEditingRecurringTransaction)
            {
                var recurring = new RecurringTransaction
                {
                    Category = NewRecurringCategory,
                    Amount = amount,
                    IsIncome = NewRecurringIsIncome,
                    Frequency = NewRecurringFrequency,
                    StartDate = NewRecurringStartDate,
                    EndDate = NewRecurringEndDate,
                    Month = NewRecurringFrequency == "Yearly" ? NewRecurringMonth : null
                };

                await _recurringTransactionRepository.AddRecurringTransactionAsync(recurring);
            }
            else
            {
                if (SelectedRecurringTransaction == null)
                    return;

                SelectedRecurringTransaction.Category = NewRecurringCategory;
                SelectedRecurringTransaction.Amount = amount;
                SelectedRecurringTransaction.IsIncome = NewRecurringIsIncome;
                SelectedRecurringTransaction.Frequency = NewRecurringFrequency;
                SelectedRecurringTransaction.StartDate = NewRecurringStartDate;
                SelectedRecurringTransaction.EndDate = NewRecurringEndDate;
                SelectedRecurringTransaction.Month = NewRecurringFrequency == "Yearly" ? NewRecurringMonth : null;
                
                await _recurringTransactionRepository.UpdateRecurringTransactionAsync(SelectedRecurringTransaction);
            }

            await LoadCurrentMonthAsync();

            NewRecurringCategory = string.Empty;
            NewRecurringAmountText = "";
            NewRecurringIsIncome = false;
            NewRecurringFrequency = "Monthly";
            NewRecurringStartDate = new DateTime(SelectedYear, SelectedMonth, 1);
            NewRecurringEndDate = null;
            NewRecurringMonth = null;

            SelectedRecurringTransaction = null;
            IsEditingRecurringTransaction = false;
        }

        public bool CanAddRecurringTransaction()
        {
            if (string.IsNullOrWhiteSpace(NewRecurringCategory))
                return false;

            if (!decimal.TryParse(NewRecurringAmountText, out decimal amount))
                return false;

            if (amount <= 0)
                return false;

            if (NewRecurringEndDate != null && NewRecurringEndDate < NewRecurringStartDate)
                return false;

            if (NewRecurringFrequency == "Yearly")
            {
                if (NewRecurringMonth == null || NewRecurringMonth < 1 || NewRecurringMonth > 12)
                    return false;
            }

            return true;
        }

        public async Task DeleteSelectedTransactionAsync()
        {
            if (SelectedTransaction == null)
                return;

            await _transactionRepository.DeleteTransactionAsync(SelectedTransaction.Id);

            await LoadCurrentMonthAsync();

            SelectedTransaction = null;

        }

        public bool CanDeleteTransaction()
        {
            return SelectedTransaction != null;
        }

        public async Task DeleteSelectedRecurringTransactionAsync()
        {
            if (SelectedRecurringTransaction == null)
                return;

            await _recurringTransactionRepository.DeleteRecurringTransactionAsync(SelectedRecurringTransaction.Id);

            await LoadCurrentMonthAsync();

            SelectedRecurringTransaction = null;
        }

        public bool CanDeleteRecurringTransaction()
        {
            return SelectedRecurringTransaction != null;
        }

        private async Task ChangeMonthAsync(int deltaMonths)
        {
            var current = new DateTime(SelectedYear, SelectedMonth, 1);

            var newDate = current.AddMonths(deltaMonths);

            SelectedYear = newDate.Year;
            SelectedMonth = newDate.Month;

            await LoadCurrentMonthAsync();
        }
    }
}
