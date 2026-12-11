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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace farkhutdinov_autoservice
{
    /// <summary>
    /// Логика взаимодействия для SignUpPage.xaml
    /// </summary>
    public partial class SignUpPage : Page
    {
        private Service _currentService = new Service();
        public SignUpPage(Service SelectedService)
        {
            InitializeComponent();
            if (SelectedService != null)
                this._currentService = SelectedService;
            DataContext = _currentService;

            var _currentClient = Farkhutdinov_avtoserviceEntities.GetContext().Client.ToList();
            ComboClient.ItemsSource = _currentClient;
        }

        private ClientService _currentClientService = new ClientService();
        private void SaveButtton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (ComboClient.SelectedItem == null)
                errors.AppendLine("Укажите ФИО клиента");
            if(StartDate.Text=="")
                errors.AppendLine("Укажите дату услуги");
            if (TBStart.Text == "")
                errors.AppendLine("Укажите время начало услуги");
            if(errors.Length>0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            _currentClientService.ClientID = ComboClient.SelectedIndex + 1;
            _currentClientService.ServiceID = _currentService.ID;
            try
            {
                _currentClientService.StartTime = Convert.ToDateTime(StartDate.Text + " " + TBStart.Text);
            }
            catch
            {
                MessageBox.Show("Введено некорректное время!");
                return;   
            }
            if (_currentClientService.ID == 0)
                Farkhutdinov_avtoserviceEntities.GetContext().ClientService.Add(_currentClientService);

            try
            {
                Farkhutdinov_avtoserviceEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void TBStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            string s = TBStart.Text;
            if (s.Length < 3 || !s.Contains(':'))
            {
                TBEnd.Text = "";
                return;
            }
            else
            {
                try
                {
                    string[] start = s.Split(new char[] { ':' });
                    int startHour = Convert.ToInt32(start[0].ToString());
                    int startMin = Convert.ToInt32(start[1].ToString());
                    if (startHour >= 0 && startHour < 24 && startMin >= 0 && startMin < 60)
                    {
                        int sum = (startHour * 60) + startMin + _currentService.Duration;
                        int EndHour = (sum / 60) % 24;
                        int EndMin = sum % 60;
                        s = EndHour.ToString("D2") + ":" + EndMin.ToString("D2");
                        TBEnd.Text = s;
                    }
                    else
                    {
                        TBEnd.Text = "";
                    }
                }
                catch
                {
                    TBEnd.Text = "";
                }
            }
        }

        private void TBStart_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if(!char.IsDigit(e.Text, 0)&&e.Text!=":")
            {
                e.Handled = true;
            }
        }
    }
}
