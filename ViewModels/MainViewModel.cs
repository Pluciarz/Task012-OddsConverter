using OddsConverter.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace OddsConverter.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private OddsNotation _inputNotation = OddsNotation.Decimal;
        private OddsNotation _outputNotation = OddsNotation.Shares;
        private OddsNotation _previousInput = OddsNotation.Decimal;
        private OddsNotation _previousOutput = OddsNotation.Shares;

        private string _odds = string.Empty;
        private string _size = string.Empty;

        public OddsNotation InputNotation
        {
            get => _inputNotation;
            set
            {
                if (_inputNotation == value) return;
                var old = _inputNotation;
                SetProperty(ref _inputNotation, value);

                if (_inputNotation == OutputNotation)
                {
                    OutputNotation = _previousInput;
                }

                _previousInput = _inputNotation;
            }
        }

        public OddsNotation OutputNotation
        {
            get => _output_notation_field();
            set
            {
                if (_outputNotation == value) return;
                var old = _outputNotation;
                SetProperty(ref _outputNotation, value);

                if (_outputNotation == InputNotation)
                {
                    InputNotation = _previousOutput;
                }

                _previousOutput = _outputNotation;
            }
        }

        private OddsNotation _outputNotationBacking => _outputNotation;

        private OddsNotation _output_notation_field() => _outputNotation;

        public string Odds
        {
            get => _odds;
            set => SetProperty(ref _odds, value);
        }

        public string Size
        {
            get => _size;
            set => SetProperty(ref _size, value);
        }
    }
}
