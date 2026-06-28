using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Zad4
{
    /// <summary>
    /// Silnik kalkulatora z INotifyPropertyChanged.
    /// 
    /// Operacje: +, −, ×, ÷, %, √, x², 1/x, ±
    /// 
    /// Bufor: ponowne naciśnięcie = bez nowych danych
    /// używa ostatniego wyniku jako lewego argumentu
    /// i poprzednio wprowadzonej liczby jako prawego.
    /// 
    /// Reset (C) zeruje WSZYSTKIE bufory.
    /// </summary>
    public class CalculatorEngine : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // -- Wyświetlacz --
        private string _displayText = "0";
        private string _expressionText = "";

        // -- Bufory operacji --
        private double _leftOperand;
        private double _rightOperand;
        private string _pendingOperation;

        // -- Bufor powtarzania (=) --
        private string _lastOperation;
        private double _lastRightOperand;
        private bool _hasStoredRepeat;

        // -- Stan --
        private bool _isNewNumber = true;
        private bool _isResultDisplayed;

        /// <summary>
        /// Tekst wyświetlany na głównym ekranie (wynik / wpisywana liczba).
        /// Powiązany z TextBlock w MainWindow.
        /// </summary>
        public string DisplayText
        {
            get => _displayText;
            private set { _displayText = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Tekst wyrażenia (np. "5 + 3 =") wyświetlany nad głównym ekranem.
        /// </summary>
        public string ExpressionText
        {
            get => _expressionText;
            private set { _expressionText = value; OnPropertyChanged(); }
        }

        // ==============================================
        //  DISPATCHER - przyjmuje tagi z przycisków
        // ==============================================

        public void ProcessInput(string input)
        {
            // Stan błędu - tylko C/CE lub nowa cyfra
            if (DisplayText == "Błąd")
            {
                if (input == "C" || input == "CE") { ClearAll(); return; }
                if (input.Length == 1 && char.IsDigit(input[0])) { ClearAll(); }
                else return;
            }

            switch (input)
            {
                // Cyfry
                case "0":
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                case "8":
                case "9":
                    InputDigit(input);
                    break;

                // Separator dziesiętny
                case ",":
                    InputDecimal();
                    break;

                // Operacje binarne
                case "+":
                case "−":
                case "×":
                case "÷":
                    InputOperation(input);
                    break;

                // Równa się
                case "=":
                    InputEquals();
                    break;

                // Procent
                case "%":
                    InputPercent();
                    break;

                // Operacje unarne
                case "√": InputUnary("√"); break;
                case "x²": InputUnary("x²"); break;
                case "⅟x": InputUnary("⅟x"); break;

                // Zmiana znaku
                case "±":
                    InputNegate();
                    break;

                // Kasowanie
                case "⌫": InputBackspace(); break;
                case "CE": ClearEntry(); break;
                case "C": ClearAll(); break;
            }
        }

        // ==============================================
        //  WPISYWANIE CYFR I SEPARATORA
        // ==============================================

        private void InputDigit(string digit)
        {
            if (_isNewNumber || _isResultDisplayed)
            {
                DisplayText = digit;
                _isNewNumber = false;
                _isResultDisplayed = false;
            }
            else
            {
                DisplayText = (DisplayText == "0") ? digit : DisplayText + digit;
            }
        }

        private void InputDecimal()
        {
            if (_isNewNumber || _isResultDisplayed)
            {
                DisplayText = "0,";
                _isNewNumber = false;
                _isResultDisplayed = false;
            }
            else if (!DisplayText.Contains(","))
            {
                DisplayText += ",";
            }
        }

        // ==============================================
        //  OPERACJE BINARNE (+, −, ×, ÷)
        // ==============================================

        private void InputOperation(string op)
        {
            double currentValue = ParseDisplay();

            if (_pendingOperation != null && !_isNewNumber && !_isResultDisplayed)
            {
                // Łańcuch operacji: np. 2 + 3 + ... → oblicz 2+3 najpierw
                double result = Calculate(_leftOperand, currentValue, _pendingOperation);
                DisplayText = FormatNumber(result);
                _leftOperand = result;
            }
            else
            {
                _leftOperand = currentValue;
            }

            _pendingOperation = op;
            _isNewNumber = true;
            _isResultDisplayed = false;
            _hasStoredRepeat = false;

            ExpressionText = FormatNumber(_leftOperand) + " " + op;
        }

        // ==============================================
        //  RÓWNA SIĘ (=) + BUFOR POWTARZANIA
        // ==============================================

        private void InputEquals()
        {
            double currentValue = ParseDisplay();

            if (_hasStoredRepeat)
            {
                // POWTÓRZENIE: wynik = bieżący wyświetlacz OP zapamiętany prawy
                _leftOperand = currentValue;
                double result = Calculate(_leftOperand, _lastRightOperand, _lastOperation);
                ExpressionText = FormatNumber(_leftOperand) + " " + _lastOperation
                    + " " + FormatNumber(_lastRightOperand) + " =";
                DisplayText = FormatNumber(result);
            }
            else if (_pendingOperation != null)
            {
                // PIERWSZE =: wynik = lewy OP prawy
                _rightOperand = currentValue;
                _lastOperation = _pendingOperation;
                _lastRightOperand = _rightOperand;
                _hasStoredRepeat = true;

                double result = Calculate(_leftOperand, _rightOperand, _pendingOperation);
                ExpressionText = FormatNumber(_leftOperand) + " " + _pendingOperation
                    + " " + FormatNumber(_rightOperand) + " =";
                DisplayText = FormatNumber(result);
                _pendingOperation = null;
            }

            _isNewNumber = true;
            _isResultDisplayed = true;
        }

        // ==============================================
        //  PROCENT (%)
        // ==============================================

        /// <summary>
        /// Operacje z procentem:
        ///   a + b% = a + (a × b/100)
        ///   a − b% = a − (a × b/100)
        ///   a × b% = a × (b/100)
        ///   a ÷ b% = a ÷ (b/100)
        /// </summary>
        private void InputPercent()
        {
            double currentValue = ParseDisplay();

            if (_pendingOperation != null)
            {
                double percentValue;
                if (_pendingOperation == "+" || _pendingOperation == "−")
                {
                    percentValue = _leftOperand * currentValue / 100.0;
                }
                else
                {
                    percentValue = currentValue / 100.0;
                }

                DisplayText = FormatNumber(percentValue);
                ExpressionText = FormatNumber(_leftOperand) + " " + _pendingOperation
                    + " " + FormatNumber(percentValue);
            }
            else
            {
                DisplayText = "0";
            }
        }

        // ==============================================
        //  OPERACJE UNARNE (√, x², 1/x)
        // ==============================================

        private void InputUnary(string op)
        {
            double currentValue = ParseDisplay();
            double result;
            string expr;

            switch (op)
            {
                case "√":
                    if (currentValue < 0) { DisplayText = "Błąd"; ExpressionText = "√(" + FormatNumber(currentValue) + ")"; return; }
                    result = Math.Sqrt(currentValue);
                    expr = "√(" + FormatNumber(currentValue) + ")";
                    break;

                case "x²":
                    result = currentValue * currentValue;
                    expr = "sqr(" + FormatNumber(currentValue) + ")";
                    break;

                case "⅟x":
                    if (currentValue == 0) { DisplayText = "Błąd"; ExpressionText = "1/(" + FormatNumber(currentValue) + ")"; return; }
                    result = 1.0 / currentValue;
                    expr = "1/(" + FormatNumber(currentValue) + ")";
                    break;

                default:
                    return;
            }

            // Jeśli jest oczekująca operacja binarna, pokaż ją w wyrażeniu
            if (_pendingOperation != null)
                ExpressionText = FormatNumber(_leftOperand) + " " + _pendingOperation + " " + expr;
            else
                ExpressionText = expr;

            DisplayText = FormatNumber(result);
            _isNewNumber = true;
            _isResultDisplayed = false;
        }

        // ==============================================
        //  ZMIANA ZNAKU (±)
        // ==============================================

        private void InputNegate()
        {
            if (DisplayText == "0") return;

            if (_isNewNumber || _isResultDisplayed)
            {
                double val = ParseDisplay();
                DisplayText = FormatNumber(-val);
            }
            else
            {
                if (DisplayText.StartsWith("-"))
                    DisplayText = DisplayText.Substring(1);
                else
                    DisplayText = "-" + DisplayText;
            }
        }

        // ==============================================
        //  KASOWANIE
        // ==============================================

        private void InputBackspace()
        {
            if (_isNewNumber || _isResultDisplayed) return;

            if (DisplayText.Length <= 1 || (DisplayText.Length == 2 && DisplayText[0] == '-'))
            {
                DisplayText = "0";
                _isNewNumber = true;
            }
            else
            {
                DisplayText = DisplayText.Substring(0, DisplayText.Length - 1);
            }
        }

        /// <summary>CE - kasuje bieżący wpis, zachowuje bufory.</summary>
        private void ClearEntry()
        {
            DisplayText = "0";
            _isNewNumber = true;
        }

        /// <summary>
        /// C - RESET: zeruje WSZYSTKIE bufory.
        /// </summary>
        private void ClearAll()
        {
            DisplayText = "0";
            ExpressionText = "";
            _leftOperand = 0;
            _rightOperand = 0;
            _pendingOperation = null;
            _lastOperation = null;
            _lastRightOperand = 0;
            _isNewNumber = true;
            _isResultDisplayed = false;
            _hasStoredRepeat = false;
        }

        // ==============================================
        //  OBLICZENIA
        // ==============================================

        private double Calculate(double left, double right, string op)
        {
            switch (op)
            {
                case "+": return left + right;
                case "−": return left - right;
                case "×": return left * right;
                case "÷": return right == 0 ? double.NaN : left / right;
                default: return right;
            }
        }

        // ==============================================
        //  PARSOWANIE I FORMATOWANIE
        // ==============================================

        private double ParseDisplay()
        {
            // Zamień przecinek na kropkę do parsowania
            string text = DisplayText.Replace(",", ".");
            double result;
            if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                return result;
            return 0;
        }

        private string FormatNumber(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "Błąd";

            // G10 - do 10 cyfr znaczących, zamień kropkę na przecinek
            string result = value.ToString("G10", CultureInfo.InvariantCulture);
            return result.Replace(".", ",");
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
