using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Zad4
{
    /// <summary>
    /// Zadanie 4: Kalkulator.
    /// Obsługa kliknięć przycisków (Tag → ProcessInput) oraz klawiatury.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculatorEngine _engine = new CalculatorEngine();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _engine;
        }

        /// <summary>
        /// Wspólny handler dla wszystkich przycisków kalkulatora.
        /// Każdy przycisk ma Tag identyfikujący operację.
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            string tag = button?.Tag?.ToString();
            if (tag != null)
                _engine.ProcessInput(tag);
        }

        /// <summary>
        /// Obsługa klawiatury - mapowanie klawiszy na operacje kalkulatora.
        /// </summary>
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            string input = null;

            switch (e.Key)
            {
                // Cyfry (klawiatura główna)
                case Key.D0: input = "0"; break;
                case Key.D1: input = "1"; break;
                case Key.D2: input = "2"; break;
                case Key.D3: input = "3"; break;
                case Key.D4: input = "4"; break;
                case Key.D5: input = "5"; break;
                case Key.D6: input = "6"; break;
                case Key.D7: input = "7"; break;
                case Key.D8: input = "8"; break;
                case Key.D9: input = "9"; break;

                // Cyfry (numpad)
                case Key.NumPad0: input = "0"; break;
                case Key.NumPad1: input = "1"; break;
                case Key.NumPad2: input = "2"; break;
                case Key.NumPad3: input = "3"; break;
                case Key.NumPad4: input = "4"; break;
                case Key.NumPad5: input = "5"; break;
                case Key.NumPad6: input = "6"; break;
                case Key.NumPad7: input = "7"; break;
                case Key.NumPad8: input = "8"; break;
                case Key.NumPad9: input = "9"; break;

                // Operacje
                case Key.Add: input = "+"; break;
                case Key.Subtract: input = "−"; break;
                case Key.Multiply: input = "×"; break;
                case Key.Divide: input = "÷"; break;
                case Key.OemPlus: input = (Keyboard.Modifiers == ModifierKeys.Shift) ? "+" : "="; break;
                case Key.OemMinus: input = "−"; break;

                // Separator, enter, backspace, delete, escape
                case Key.OemComma: input = ","; break;
                case Key.OemPeriod: input = ","; break;
                case Key.Decimal: input = ","; break;
                case Key.Enter: input = "="; break;
                case Key.Back: input = "⌫"; break;
                case Key.Delete: input = "CE"; break;
                case Key.Escape: input = "C"; break;
            }

            if (input != null)
            {
                _engine.ProcessInput(input);
                e.Handled = true;
            }
        }
    }
}
