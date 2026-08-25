using System;
using System.Security.Principal;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Mlimi_connect
{
    public partial class MainWindow : Window
    {
            // =====================================================
            // OOP OBJECTS
            // =====================================================

            private Account account;
            private Farm farm;
            private OTP otp;
            private Navigation navigation;

            // =====================================================
            // PAGES
            // =====================================================

            private Grid[] pages;

            // =====================================================
            // INTRO TIMER
            // =====================================================

            private DispatcherTimer introTimer;
            private int introNumber;

            // =====================================================
            // CONSTRUCTOR
            // =====================================================

            public MainWindow()
            {
                InitializeComponent();

                account = new Account();
                farm = new Farm();
                otp = new OTP();
                navigation = new Navigation();

                pages = new Grid[]
                {
                WelcomePage,
                IntroCattlePage,
                IntroPlantsPage,
                LoginPage,
                CreateAccountPage,
                FarmSetupPage,
                RecoverPage,
                DashboardPage
                };

                ShowPage(WelcomePage);
            }

            // =====================================================
            // SHOW PAGE
            // =====================================================

            private void ShowPage(Grid page)
            {
                foreach (Grid currentPage in pages)
                {
                    currentPage.Visibility = Visibility.Collapsed;
                }

                page.Visibility = Visibility.Visible;
            }

            // =====================================================
            // GET STARTED
            // =====================================================

            private void GetStarted_Click(
                object sender,
                RoutedEventArgs e)
            {
                StartIntro();
            }

            // =====================================================
            // INTRO
            // =====================================================

            private void StartIntro()
            {
                introNumber = 1;

                ShowPage(IntroCattlePage);

                introTimer = new DispatcherTimer();

                introTimer.Interval =
                    TimeSpan.FromSeconds(2);

                introTimer.Tick += IntroTimer_Tick;

                introTimer.Start();
            }

            // =====================================================
            // INTRO TIMER
            // =====================================================

            private void IntroTimer_Tick(
                object? sender,
                EventArgs e)
            {
                if (introNumber == 1)
                {
                    introNumber = 2;

                    ShowPage(IntroPlantsPage);
                }
                else
                {
                    introTimer.Stop();

                    introTimer.Tick -= IntroTimer_Tick;

                    ShowPage(LoginPage);
                }
            }

            // =====================================================
            // CREATE ACCOUNT
            // =====================================================

            private void CreateAccount_Click(
                object sender,
                MouseButtonEventArgs e)
            {
                ShowPage(CreateAccountPage);
            }

            // =====================================================
            // BACK TO LOGIN
            // =====================================================

            private void BackToLogin_Click(
                object sender,
                MouseButtonEventArgs e)
            {
                ShowPage(LoginPage);
            }

            private void BackToLoginButton_Click(
                object sender,
                RoutedEventArgs e)
            {
                ShowPage(LoginPage);
            }

            // =====================================================
            // FORGOT PASSWORD
            // =====================================================

            private void ForgotPassword_Click(
                object sender,
                MouseButtonEventArgs e)
            {
                ShowPage(RecoverPage);
            }

            // =====================================================
            // LOGIN
            // =====================================================

            private void Login_Click(
                object sender,
                RoutedEventArgs e)
            {
                string email = LoginEmail.Text.Trim();

                string password = LoginPassword.Password;

                if (string.IsNullOrWhiteSpace(email))
                {
                    LoginMessage.Text =
                        "Please enter your email or mobile number.";

                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    LoginMessage.Text =
                        "Please enter your password.";

                    return;
                }

                account.Email = email;
                account.Password = password;

                LoginMessage.Text = "";

                DashboardGreeting.Text =
                    "Welcome " + account.Name;

                ShowPage(DashboardPage);
            }

            // =====================================================
            // CREATE ACCOUNT
            // =====================================================

            private void CreateAccountNext_Click(
                object sender,
                RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show(
                        "Please enter your name.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (string.IsNullOrWhiteSpace(SurnameBox.Text))
                {
                    MessageBox.Show(
                        "Please enter your surname.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (string.IsNullOrWhiteSpace(EmailBox.Text))
                {
                    MessageBox.Show(
                        "Please enter your email address.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (string.IsNullOrWhiteSpace(MobileBox.Text))
                {
                    MessageBox.Show(
                        "Please enter your mobile number.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (string.IsNullOrWhiteSpace(PasswordBox.Password))
                {
                    MessageBox.Show(
                        "Please create a password.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (!TermsCheckBox.IsChecked.GetValueOrDefault())
                {
                    MessageBox.Show(
                        "Please accept the terms and conditions.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (!DataCheckBox.IsChecked.GetValueOrDefault())
                {
                    MessageBox.Show(
                        "Please agree to the storage of your data.",
                        "Create Account",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                account.Name =
                    NameBox.Text.Trim();

                account.Surname =
                    SurnameBox.Text.Trim();

                account.Email =
                    EmailBox.Text.Trim();

                account.Mobile =
                    MobileBox.Text.Trim();

                account.Password =
                    PasswordBox.Password;

                ShowPage(FarmSetupPage);
            }

            // =====================================================
            // FARM TYPE
            // =====================================================

            private void FarmType_Click(
                object sender,
                RoutedEventArgs e)
            {
                if (sender is Button selectedButton)
                {
                    if (selectedButton.Parent is UniformGrid grid)
                    {
                        foreach (UIElement element in grid.Children)
                        {
                            if (element is Button button)
                            {
                                button.Background =
                                    Brushes.White;

                                button.Foreground =
                                    new SolidColorBrush(
                                        Color.FromRgb(
                                            38,
                                            53,
                                            42));
                            }
                        }
                    }

                    selectedButton.Background =
                        new SolidColorBrush(
                            Color.FromRgb(
                                76,
                                175,
                                80));

                    selectedButton.Foreground =
                        Brushes.White;

                    farm.FarmType =
                        selectedButton.Content?.ToString()
                        ?? "Not selected";
                }
            }

            // =====================================================
            // LOCATION
            // =====================================================

            private void Location_Click(
                object sender,
                RoutedEventArgs e)
            {
                FarmMessage.Text =
                    "Location selected for your current area.";
            }

            // =====================================================
            // CREATE FARM
            // =====================================================

            private void CreateFarm_Click(
                object sender,
                RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(FarmNameBox.Text))
                {
                    FarmMessage.Text =
                        "Please enter your farm name.";

                    return;
                }

                if (string.IsNullOrWhiteSpace(ProvinceBox.Text))
                {
                    FarmMessage.Text =
                        "Please enter your province.";

                    return;
                }

                farm.FarmName =
                    FarmNameBox.Text.Trim();

                farm.Province =
                    ProvinceBox.Text.Trim();

                DashboardFarmName.Text =
                    farm.FarmName;

                DashboardProvince.Text =
                    farm.Province;

                DashboardFarmType.Text =
                    farm.FarmType;

                DashboardGreeting.Text =
                    "Welcome " + account.Name;

                FarmMessage.Text = "";

                ShowPage(DashboardPage);
            }

            // =====================================================
            // SKIP FARM SETUP
            // =====================================================

            private void SkipFarm_Click(
                object sender,
                RoutedEventArgs e)
            {
                DashboardGreeting.Text =
                    "Welcome " + account.Name;

                ShowPage(DashboardPage);
            }

            // =====================================================
            // SEND OTP
            // =====================================================

            private void SendOtp_Click(
                object sender,
                RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(RecoverEmail.Text))
                {
                    RecoverMessage.Text =
                        "Please enter your email address.";

                    return;
                }

                string generatedOTP =
                    otp.GenerateOTP();

                RecoverMessage.Text =
                    "Verification code generated: "
                    + generatedOTP;
            }

            // =====================================================
            // RESET PASSWORD
            // =====================================================

            private void ResetPassword_Click(
                object sender,
                RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(
                    NewPasswordBox.Password))
                {
                    RecoverMessage.Text =
                        "Please enter a new password.";

                    return;
                }

                account.Password =
                    NewPasswordBox.Password;

                RecoverMessage.Text =
                    "Password updated successfully. "
                    + "You can now sign in.";
            }
        }
    }