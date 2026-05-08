using System.Windows;
using System.Windows.Controls;

namespace LurieNikitaMoneyManager.Helpers
{
    public static class PasswordHelper
    {
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordHelper),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordChanged));

        public static void SetPassword(DependencyObject obj, string value) => obj.SetValue(PasswordProperty, value);
        public static string GetPassword(DependencyObject obj) => (string)obj.GetValue(PasswordProperty);

        private static void OnPasswordChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is PasswordBox box)
            {
                box.PasswordChanged -= Box_PasswordChanged;
                box.Password = e.NewValue as string;
                box.PasswordChanged += Box_PasswordChanged;
            }
        }

        private static void Box_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox box)
                SetPassword(box, box.Password);
        }
    }
}