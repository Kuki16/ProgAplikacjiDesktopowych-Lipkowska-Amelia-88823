using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Zad3
{
    /// <summary>
    /// Konwerter IValueConverter: DateTime? ↔ string.
    /// 
    /// Convert:     DateTime? → string (format "dd.MM.yyyy")
    /// ConvertBack: string → DateTime? (obsługuje wiele formatów daty)
    /// 
    /// Używany w bindingu TextBox ↔ właściwość DataUrodzin (DateTime?).
    /// Gdy ConvertBack nie może sparsować tekstu, zwraca DependencyProperty.UnsetValue
    /// - binding nie aktualizuje źródła, TextBox zachowuje wpisany tekst.
    /// </summary>
    [ValueConversion(typeof(DateTime?), typeof(string))]
    public class DateToStringConverter : IValueConverter
    {
        /// <summary>
        /// Formaty akceptowane przy parsowaniu daty od użytkownika.
        /// </summary>
        private static readonly string[] Formaty = new[]
        {
            "dd.MM.yyyy",
            "d.MM.yyyy",
            "dd.M.yyyy",
            "d.M.yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd",
            "dd-MM-yyyy",
            "d-M-yyyy"
        };

        /// <summary>
        /// DateTime? → string (wyświetlanie w TextBox).
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt)
                return dt.ToString("dd.MM.yyyy");

            return string.Empty;
        }

        /// <summary>
        /// string → DateTime? (parsowanie wpisanego tekstu).
        /// Próbuje wielu formatów. Przy niepowodzeniu zwraca UnsetValue.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string tekst = value?.ToString();

            if (string.IsNullOrWhiteSpace(tekst))
                return null;

            DateTime wynik;

            // Próba parsowania z predefiniowanych formatów
            if (DateTime.TryParseExact(tekst, Formaty,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out wynik))
                return wynik;

            // Próba parsowania z bieżącej kultury (np. polskiej)
            if (DateTime.TryParse(tekst, culture, DateTimeStyles.None, out wynik))
                return wynik;

            // Parsowanie nie powiodło się - nie aktualizuj źródła
            return DependencyProperty.UnsetValue;
        }
    }
}
