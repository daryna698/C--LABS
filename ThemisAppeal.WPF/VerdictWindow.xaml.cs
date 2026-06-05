using System.Windows;

namespace ThemisAppeal.WPF
{
    public partial class VerdictWindow : Window
    {
        // Властивості (тепер вони точно доступні для JudgeWindow)
        public string ResultText { get; set; } = "";
        public bool IsWon { get; set; } = false;

        // Конструктор без параметрів (це виправить першу помилку)
        public VerdictWindow()
        {
            InitializeComponent();
        }

        private void BtnReject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVerdictText.Text))
            {
                MessageBox.Show("Будь ласка, введіть текст рішення!", "Увага");
                return;
            }

            ResultText = txtVerdictText.Text;
            IsWon = false; // Програш/Відхилення
            this.DialogResult = true; // Закриває вікно і повертає true
        }

        private void BtnAccept_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVerdictText.Text))
            {
                MessageBox.Show("Будь ласка, введіть текст рішення!", "Увага");
                return;
            }

            ResultText = txtVerdictText.Text;
            IsWon = true; // Перемога/Задоволення
            this.DialogResult = true; // Закриває вікно і повертає true
        }
    }
}