using System;
using System.Threading;
using System.Windows.Forms;

namespace Lab1_6
{
    public partial class Form1 : Form
    {
        Thread t1;
        Thread t2;
        bool stop = false;

        delegate void ListDelegate(string s);

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            stop = false;

            t1 = new Thread(Method1);
            t2 = new Thread(Method2);

            t1.Start();
            t2.Start();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            stop = true;
        }

        void Method1()
        {
            int i = 0;
            while (!stop)
            {
                i++;
                Invoke(new ListDelegate(AddString), "Потік 1: " + i);
                Thread.Sleep(500);
            }
        }

        void Method2()
        {
            int i = 0;
            while (!stop)
            {
                i++;
                Invoke(new ListDelegate(AddString), "Потік 2: " + i);
                Thread.Sleep(700);
            }
        }

        void AddString(string s)
        {
            listBox1.Items.Add(s);
        }
    }
}