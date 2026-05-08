using System;
using System.Windows;
using System.Windows.Threading;

namespace LurieNikitaMoneyManager
{
    public partial class App : Application
    {
        public App()
        {
            // Перехватываем все необработанные исключения в UI-потоке
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                $"Критическая ошибка UI:\n{e.Exception.Message}\n\nСтек:\n{e.Exception.StackTrace}",
                "Ошибка приложения", MessageBoxButton.OK, MessageBoxImage.Error);

            e.Handled = true; // Предотвращаем аварийное завершение
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            MessageBox.Show($"Фатальная ошибка:\n{ex?.Message}", "Сбой", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}