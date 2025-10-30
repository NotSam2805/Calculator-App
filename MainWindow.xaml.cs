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

namespace Calculator_App
{
    public enum Operations
    {
        Add,
        Multiply,
        Divide,
        Power
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalcButtonPressed(object sender, RoutedEventArgs e)
        {
            Output_Window.Text += "=" + Calculate(Output_Window.Text);
        }

        public static double Calculate(string equation)
        {
            string thisNumber = "";
            List<double> numbers = new();
            List<Operations> toDo = new();

            for(int i = 0; i < equation.Length; i++)
            {
                if (IsNumber(equation[i]))
                {
                    thisNumber += equation[i];
                }
                else if(equation[i] == '+')
                {
                    numbers.Add(Convert.ToDouble(thisNumber));
                    toDo.Add(Operations.Add);
                    thisNumber = "";
                }
                else if (equation[i] == '-')
                {
                    numbers.Add(Convert.ToDouble(thisNumber));
                    toDo.Add(Operations.Add);
                    thisNumber = "-";
                }
                else if (equation[i] == '*')
                {
                    numbers.Add(Convert.ToDouble(thisNumber));
                    toDo.Add(Operations.Multiply);
                    thisNumber = "";
                }
                else if (equation[i] == '/')
                {
                    numbers.Add(Convert.ToDouble(thisNumber));
                    toDo.Add(Operations.Divide);
                    thisNumber = "";
                }
                else if (equation[i] == '(')
                {
                    int end = equation.LastIndexOf(')') - (i+1);
                    thisNumber = Convert.ToString(Calculate(equation.Substring(i + 1, end)));
                    i = equation.LastIndexOf(')') + 1;
                }
                else if(equation[i] == 'e')
                {
                    thisNumber = "";
                    numbers.Add((float)Math.E);
                }
            }
            numbers.Add(Convert.ToDouble(thisNumber));

            double total = numbers[0];
            for(int i = 0; i < toDo.Count; i++)
            {
                switch (toDo[i])
                {
                    default:
                        total += numbers[i + 1];
                        break;
                    case Operations.Add:
                        total += numbers[i + 1];
                        break;
                    case Operations.Multiply:
                        total *= numbers[i + 1];
                        break;
                    case Operations.Divide:
                        total /= numbers[i + 1];
                        break;
                    case Operations.Power:
                        total = (float)Math.Pow(total, numbers[i + 1]);
                        break;
                }
            }

            return total;
        }

        public static bool IsNumber(char n)
        {
            char[] numbers = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',  '.' };

            return numbers.Contains(n);
        }
    }
}
