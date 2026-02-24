using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Exercise2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Queue<int> numbers = new Queue<int>();
        Queue<string> operations = new Queue<string>();
        int total = 0;
        bool totalInBox = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        //*****starting with the number button clicks*****
        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "1";
        }

        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "2";
        }

        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "3";
        }

        private void btn4_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "4";
        }

        private void btn5_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "5";
        }

        private void btn6_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "6";
        }

        private void btn7_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "7";
        }

        private void btn8_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "8";
        }

        private void btn9_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "9";
        }

        private void btn0_Click(object sender, RoutedEventArgs e)
        {
            isTotalInBox();
            EquateSpace.Text += "0";
        }
        //*******now for the operation buttons*******
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            moveNum();
            txtEquation.Text += " + ";
            operations.Enqueue("+");
            disableOperations();
        }

        private void btnSub_Click(object sender, RoutedEventArgs e)
        {
            moveNum();
            txtEquation.Text += " - ";
            operations.Enqueue("-");
            disableOperations();
        }

        private void btnMult_Click(object sender, RoutedEventArgs e)
        {
            moveNum();
            txtEquation.Text += " * ";
            operations.Enqueue("*");
            disableOperations();
        }

        private void btnDiv_Click(object sender, RoutedEventArgs e)
        {
            moveNum();
            txtEquation.Text += " / ";
            operations.Enqueue("/");
            disableOperations();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            clear();
        }

        private void clear()
        {
            EquateSpace.Text = "";
            txtEquation.Text = "";
            numbers.Clear();
            operations.Clear();
        }

        private void EquateSpace_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(EquateSpace.Text == "")
            {
                btnEquals.IsEnabled = false;
                disableOperations();
            }
            else
            {
                btnEquals.IsEnabled = true;
                btnAdd.IsEnabled = true;
                btnSub.IsEnabled = true;
                btnMult.IsEnabled = true;
                btnDiv.IsEnabled = true;
            }
        }

        private void disableOperations()
        {
            btnAdd.IsEnabled = false;
            btnSub.IsEnabled = false;
            btnMult.IsEnabled = false;
            btnDiv.IsEnabled = false;
        }

        private void moveNum()
        {
            numbers.Enqueue(int.Parse(EquateSpace.Text));
            txtEquation.Text += EquateSpace.Text;
            EquateSpace.Text = "";
        }

        private void btnEquals_Click(object sender, RoutedEventArgs e)
        {
            numbers.Enqueue(int.Parse(EquateSpace.Text));
            total = numbers.Dequeue();
            while (numbers.Count > 0)
            {
                string operation = operations.Dequeue();
                int nextNum = numbers.Dequeue();
                switch (operation)
                {
                    case "+":
                        total += nextNum;
                        break;
                    case "-":
                        total -= nextNum;
                        break;
                    case "*":
                        total *= nextNum;
                        break;
                    case "/":
                        if (nextNum == 0)
                        {
                            MessageBox.Show("Cannot divide by zero","Divide By Zero Error");
                            clear();
                            return;
                        }
                        total /= nextNum;
                        break;
                }
                clear();
                EquateSpace.Text = total.ToString();
                total = 0;
                totalInBox = true;
            }
        }

        private void isTotalInBox()
        {
            if (totalInBox)
            {
                EquateSpace.Text = "";
                totalInBox = false;
            }
        }
        /* word vomit what I am going to do for implementation of the calculator(well, the '=' button part)
* Use a queue for getting the numbers when entered, after a operation is given, enqueue the current number
* into the queue.
* Also use a queue for the operations, enqueue the operation when it is given.
* 
* when performing the operations(after calculate is clicked), dequeue the first number from the number queue
* and dequeue the first operation from the operation queue into the total, 
* then perform the operation on the first number and the next number in the queue, putting this into the total.
* continue until there are no more numbers in the queue.
* 
* revision
* Make an upper text box to show the current equation and have the main textbox only record the current number
* then add the number to the upper text box when another operation is selected, then do the above implementation
*/
    }
}