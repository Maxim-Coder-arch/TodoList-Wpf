using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TodoList
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void ShowOverlay()
        {
            Overlay.Visibility = Visibility.Visible;
            this.IsEnabled = false;
        }

        public void HideOverlay()
        {
            Overlay.Visibility = Visibility.Collapsed;
            this.IsEnabled = true;
        }

        public void ApplyBlur(bool blur)
        {
            if (blur)
            {
                BlurEffect blurEffect = new BlurEffect { Radius = 5, KernelType = KernelType.Gaussian };
                this.Effect = blurEffect;
            }
            else
            {
                this.Effect = null;
            }
        }

        public void ToggleFullScreen()
        {
            if (WindowState == WindowState.Normal)
            {
                WindowState = WindowState.Maximized;
            }
            else
            {
                WindowState = WindowState.Normal;
            }
        }
    }
}
