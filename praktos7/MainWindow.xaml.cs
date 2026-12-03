using System;
using System.Windows;

namespace Practical7
{
    interface ISeries
    {
        int Next { get; }
        int GetNext();
        void Reset();
        void SetStart(int x);
    }
    class GeometricProgression : ISeries, IComparable, ICloneable
    {
        int start; 
        int val;   

        public int Step { get; set; } 

        public GeometricProgression(int start, int step)
        {
            this.start = start;
            this.val = start;
            Step = step;
        }
        public int Next
        {
            get { return GetNext(); }
        }

        public int GetNext()
        {
            val = val * Step;
            return val;
        }
        public void Reset()
        {
            val = start;
        }
        public void SetStart(int x)
        {
            start = x;
            val = start;
        }
        public int CompareTo(object obj)
        {
            GeometricProgression temp = (GeometricProgression)obj;

            if (Step > temp.Step) return 1;
            if (Step < temp.Step) return -1;
            return 0;
        }
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Show_Click(object sender, RoutedEventArgs e)
        {
            int a1, q1, a2, q2;

            if (!int.TryParse(start1.Text, out a1) ||
                !int.TryParse(step1.Text, out q1) ||
                !int.TryParse(start2.Text, out a2) ||
                !int.TryParse(step2.Text, out q2))
            {
                MessageBox.Show("Введите целые числа.");
                return;
            }

            listBox1.Items.Clear();

            GeometricProgression p1 = new GeometricProgression(a1, q1);
            GeometricProgression p2 = new GeometricProgression(a2, q2);
            ISeries series = p1;

            listBox1.Items.Add("Первая прогрессия:");
            listBox1.Items.Add(a1);

            for (int i = 0; i < 4; i++)
            {
                listBox1.Items.Add(series.GetNext());
            }
            int result = p1.CompareTo(p2);

            if (result > 0)
                listBox1.Items.Add("Знаменатель первой прогрессии больше.");
            else if (result < 0)
                listBox1.Items.Add("Знаменатель второй прогрессии больше.");
            else
                listBox1.Items.Add("Знаменатели равны.");
            GeometricProgression copy = (GeometricProgression)p1.Clone();
            copy.Step = q2;

            listBox1.Items.Add("Знаменатель оригинала: " + p1.Step);
            listBox1.Items.Add("Знаменатель копии: " + copy.Step);
            series.Reset();
            listBox1.Items.Add("После сброса следующее число: " + series.Next);
            series.SetStart(a2);
            listBox1.Items.Add("После смены начала следующее число: "
                + series.GetNext());
        }
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Разработчик: Бучмеюк Михаил\n" +
                "Практическая работа №7, вариант 5\n\n" +
                "Создать интерфейс серии чисел и класс геометрической " +
                "прогрессии. Сравнение производить по шагу прогрессии."
            );
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}