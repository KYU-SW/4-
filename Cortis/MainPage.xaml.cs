using System;
using Microsoft.Maui.Controls;

namespace Cortis
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnStartPracticeClicked(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(PracticePage));
        }
    }
}
