using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiLivecharts2.Viewmodel;

public partial class MainPageViewModel : ObservableObject
{
    public MainPageViewModel()
    {
        Console.WriteLine("foo");
    }

    [ObservableProperty] private List<Grouped_list> _transactions;

    public void Update()
    {
        // Without a database the app still opens, with an empty list.
        if (!DBtransaction.Verbinden())
        {
            this.Transactions = new List<Grouped_list>();
            return;
        }
        this.Transactions = DBtransaction.SelectByDate();
    }
    public void Update(List<Grouped_list> transactions)
    {
        this.Transactions = transactions;
    }
}
