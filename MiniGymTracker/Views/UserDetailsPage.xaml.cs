using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniGymTracker.ViewModels;

namespace MiniGymTracker.Views;

public partial class UserDetailsPage : ContentPage
{
    public UserDetailsPage(UserDetailsViewModel  viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is UserDetailsViewModel viewModel)
        {
            await viewModel.LoadUserAsync();
        }
    }
}
