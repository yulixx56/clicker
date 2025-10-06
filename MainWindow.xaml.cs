using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SHLclicker
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int clicks = 0;
        int clicks_index = 1;
        int clicks_hour = 1;
        //переменные стоимости услуг
        int cost_plus = 100;
        int cost_hour = 200;
        int cost_char = 500;
        //переменная для хранения даты закрытия, чтобы накапливать клики каждый час
        DateTime dtend;
        //переменная для хранения картинок
        int src_index = 2;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SHLimg_MouseDown(object sender, MouseButtonEventArgs e) //при нажатии на картинку корунов становится больше
        {
            StartClickAnimation();
            clicks += clicks_index;
            ClicksLabel.Content = $"Корунов: {clicks}";
        }

        private void StartClickAnimation()
        {
            var ScaleAnimation = new DoubleAnimation
            {
                To = 0.95,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            imageScale.BeginAnimation(ScaleTransform.ScaleXProperty, ScaleAnimation);
            imageScale.BeginAnimation(ScaleTransform.ScaleYProperty, ScaleAnimation);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Name)
            {
                case "ClicksBT":
                    if (clicks >= cost_plus)
                    {
                        clicks -= cost_plus;
                        ClicksLabel.Content = $"Корунов: {clicks}";

                        clicks_index++;
                        cost_plus += 200;
                        ((Button)sender).Content = $"Купить {cost_plus} кр";
                    }
                    break;
                case "HourBT":
                    if ((clicks >= cost_hour) && ((Button)sender).Name == "HourBT")
                    {
                        clicks -= cost_hour;
                        ClicksLabel.Content = $"Корунов: {clicks}";

                        clicks_hour++;
                        cost_hour += 150;
                        ((Button)sender).Content = $"Купить {cost_hour} кр";
                    }
                    break;
                case "CharBT":
                    if (clicks >= cost_char)
                    {
                        clicks -= cost_char;
                        ClicksLabel.Content = $"Корунов: {clicks}";

                        string src = $@"pack://application:,,,/img_{src_index}.PNG";
                        SHLimg.Source = new BitmapImage(new Uri(src));
                        if (cost_char <= 20000)
                        {
                            cost_char *= 2;
                        }
                        ((Button)sender).Content = $"Купить {cost_char} кр";
                        src_index++;
                    }
                    break;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            dtend = DateTime.Now;
        }

    }
}
