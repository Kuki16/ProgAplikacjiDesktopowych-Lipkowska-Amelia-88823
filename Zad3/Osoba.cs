using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Zad3
{
    /// <summary>
    /// Model osoby implementujący INotifyPropertyChanged.
    /// 
    /// Seter ImieNazwisko rozbija tekst po spacji:
    ///   - pierwszy wyraz → PierwszeImie
    ///   - ostatni wyraz  → Nazwisko
    /// 
    /// Seter DataUrodzin oblicza i ustawia Wiek.
    /// Seter Wiek powiadamia UI o zmianie (PropertyChanged).
    /// 
    /// Używa [CallerMemberName] do automatycznego podawania nazwy właściwości.
    /// </summary>
    public class Osoba : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _imieNazwisko;
        private DateTime? _dataUrodzin;
        private string _pierwszeImie;
        private string _nazwisko;
        private int? _wiek;

        /// <summary>
        /// Imię i nazwisko wpisane przez użytkownika.
        /// Seter rozbija tekst po spacji na PierwszeImie i Nazwisko.
        /// </summary>
        public string ImieNazwisko
        {
            get => _imieNazwisko;
            set
            {
                _imieNazwisko = value;
                OnPropertyChanged();
                RozbijImieNazwisko(value);
            }
        }

        /// <summary>
        /// Data urodzin (DateTime? - konwersja string ↔ DateTime przez IValueConverter).
        /// Seter oblicza i ustawia właściwość Wiek.
        /// </summary>
        public DateTime? DataUrodzin
        {
            get => _dataUrodzin;
            set
            {
                _dataUrodzin = value;
                OnPropertyChanged();
                ObliczWiek();
            }
        }

        /// <summary>
        /// Pierwsze imię (wyodrębnione z ImieNazwisko - pierwszy wyraz).
        /// </summary>
        public string PierwszeImie
        {
            get => _pierwszeImie;
            private set
            {
                _pierwszeImie = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Nazwisko (wyodrębnione z ImieNazwisko - ostatni wyraz).
        /// </summary>
        public string Nazwisko
        {
            get => _nazwisko;
            private set
            {
                _nazwisko = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Wiek obliczony z DataUrodzin.
        /// Seter powiadamia UI o zmianie (aktualizuje powiązany TextBlock).
        /// </summary>
        public int? Wiek
        {
            get => _wiek;
            private set
            {
                _wiek = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Rozbija tekst "imię nazwisko" po spacji.
        /// Pierwszy wyraz → PierwszeImie, ostatni → Nazwisko.
        /// </summary>
        private void RozbijImieNazwisko(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                PierwszeImie = string.Empty;
                Nazwisko = string.Empty;
                return;
            }

            var czesci = value.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (czesci.Length >= 2)
            {
                // Pierwszy wyraz = pierwsze imię, ostatni = nazwisko
                PierwszeImie = czesci[0];
                Nazwisko = czesci[czesci.Length - 1];
            }
            else if (czesci.Length == 1)
            {
                PierwszeImie = czesci[0];
                Nazwisko = string.Empty;
            }
        }

        /// <summary>
        /// Oblicza wiek na podstawie DataUrodzin i ustawia właściwość Wiek.
        /// Uwzględnia, czy urodziny w bieżącym roku już minęły.
        /// </summary>
        private void ObliczWiek()
        {
            if (!_dataUrodzin.HasValue)
            {
                Wiek = null;
                return;
            }

            var dzisiaj = DateTime.Today;
            var wiek = dzisiaj.Year - _dataUrodzin.Value.Year;

            // Jeśli urodziny w tym roku jeszcze nie minęły, odejmij 1
            if (_dataUrodzin.Value.Date > dzisiaj.AddYears(-wiek))
                wiek--;

            Wiek = wiek >= 0 ? wiek : 0;
        }

        /// <summary>
        /// Powiadamia UI o zmianie właściwości.
        /// [CallerMemberName] automatycznie podaje nazwę wywołującej właściwości.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
