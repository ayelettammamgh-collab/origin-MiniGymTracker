using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniGymTracker.ViewModels;

namespace MiniGymTracker.Views;

public partial class RegistrationPage : ContentPage
{
    public RegistrationPage(RegistrationViewModel viewModel)
    {
        
        InitializeComponent();
        BindingContext = viewModel;
    }
}