using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using VinSiPlec.Models;

namespace VinSiPlec.ViewModels
{
    public class EditWineViewModel : INotifyPropertyChanged
    {
        private Wine _originalWine;
        private Wine _editableWine;
        private readonly Action<Wine> _onSave;
        private readonly Action _onClose;

        public EditWineViewModel(Wine wine, Action<Wine> onSave, Action onClose)
        {
            _originalWine = wine;
            _onSave = onSave;
            _onClose = onClose;

            // Create a copy for editing
            EditableWine = new Wine
            {
                WineID = wine.WineID,
                WineName = wine.WineName,
                WineBrand = wine.WineBrand,
                WineColor = wine.WineColor,
                WineType = wine.WineType,
                WinePrice = wine.WinePrice
            };

            SaveCommand = new Command(OnSave);
            CloseCommand = new Command(OnClose);
        }

        public Wine EditableWine
        {
            get => _editableWine;
            set
            {
                _editableWine = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CloseCommand { get; }

        private async void OnSave()
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(EditableWine.WineName))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Wine name is required.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditableWine.WineBrand))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Brand is required.", "OK");
                return;
            }

            if (EditableWine.WinePrice <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid price.", "OK");
                return;
            }

            // Update the original wine with the edited values
            _originalWine.WineName = EditableWine.WineName;
            _originalWine.WineBrand = EditableWine.WineBrand;
            _originalWine.WineColor = EditableWine.WineColor;
            _originalWine.WineType = EditableWine.WineType;
            _originalWine.WinePrice = EditableWine.WinePrice;

            _onSave?.Invoke(_originalWine);
            _onClose?.Invoke();
        }

        private void OnClose()
        {
            _onClose?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}