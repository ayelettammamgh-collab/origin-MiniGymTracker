using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniGymTracker.ViewModels;

namespace MiniGymTracker.Views;

public partial class AddRoutinePage : ContentPage
{
    public AddRoutinePage(AddRoutineViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}