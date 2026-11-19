using System;
using System.Windows.Input;

namespace VisualProgFakaev_lab1.Helper
{
    // Универсальный класс-команда для привязки к кнопкам и меню в MVVM
    public class RelayCommand : ICommand
    {
        // 1. Делегат (действие): ЧТО делать при нажатии кнопки
        private Action<object> execute;

        // 2. Делегат (условие): МОЖНО ли нажимать кнопку прямо сейчас
        private Func<object, bool> canExecute;

        // 3. Автоматическая проверка доступности кнопки
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        // Конструктор: принимает действие и (необязательно) условие доступности
        public RelayCommand(Action<object> execute, Func<object, bool>
        canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        // Проверка: активна ли кнопка?
        public bool CanExecute(object parameter)
        {
            return this.canExecute == null ||
            this.canExecute(parameter);
        }

        // Выполнение действия при клике
        public void Execute(object parameter)
        {
            this.execute(parameter);
        }
    }
}