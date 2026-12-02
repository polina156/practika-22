using System;
using System.Data;
using System.Windows;

namespace _22
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int n = 10;

            double[,] b = new double[n, n];
            int i, j;

            Random rand = new Random();
            for (i = 0; i < n; i++)
                for (j = 0; j < n; j++)
                    b[i, j] = rand.Next(-20, 20);

            double S = 0;
            for (i = 0; i < n; i++)
                S += b[i, i];

            DataTable dt = new DataTable();
            for (j = 0; j < n; j++) dt.Columns.Add("C" + j);

            for (i = 0; i < n; i++)
            {
                DataRow row = dt.NewRow();
                for (j = 0; j < n; j++)
                {
                    if (S > 10)
                        b[i, j] = b[i, j] + 13.5;
                    else
                        b[i, j] = (b[i, j] * b[i, j]) - 1.5;

                    row[j] = Math.Round(b[i, j], 2);
                }
                dt.Rows.Add(row);
            }

            dataGrid1.ItemsSource = dt.DefaultView;

            textBox1.Text = "S = " + Math.Round(S, 2).ToString();
        }
    }
}