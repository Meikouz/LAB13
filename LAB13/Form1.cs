using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LAB13
{
    public partial class Form1 : Form
    {
        private readonly TechStore _store;
        private readonly List<Customer> _allCustomers;
        private DateTime _lastMailingTime;

        public Form1()
        {
            _store = new TechStore("Магазин техніки");
            _allCustomers = new List<Customer>();

            _store.MessageSent += OnMessageSent;

            InitializeComponent();
        }

        private void BtnAddCustomer_Click(object sender, EventArgs e)
        {
            string name = txtCustomerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть ім'я клієнта.", "Помилка");
                return;
            }

            bool exists = _allCustomers.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show("Клієнт з таким ім'ям уже існує.", "Помилка");
                return;
            }

            Customer customer = new Customer(name);
            _allCustomers.Add(customer);

            txtCustomerName.Clear();
            RefreshLists();

            txtLog.AppendText("Додано клієнта: " + customer.Name + Environment.NewLine);
        }

        private void BtnSubscribe_Click(object sender, EventArgs e)
        {
            Customer customer = lstAllCustomers.SelectedItem as Customer;

            if (customer == null)
            {
                MessageBox.Show("Оберіть клієнта для підписки.", "Помилка");
                return;
            }

            _store.Subscribe(customer);
            RefreshLists();

            txtLog.AppendText("Клієнт " + customer.Name + " підписаний на розсилку." + Environment.NewLine);
        }

        private void BtnUnsubscribe_Click(object sender, EventArgs e)
        {
            Customer customer = lstSubscribers.SelectedItem as Customer;

            if (customer == null)
            {
                MessageBox.Show("Оберіть клієнта для відписки.", "Помилка");
                return;
            }

            _store.Unsubscribe(customer);
            RefreshLists();

            txtLog.AppendText("Клієнт " + customer.Name + " відписаний від розсилки." + Environment.NewLine);
        }

        private void BtnSendMessage_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Введіть рекламне повідомлення.", "Помилка");
                return;
            }

            if (_store.Subscribers.Count == 0)
            {
                MessageBox.Show("Немає підписників для розсилки.", "Повідомлення");
                return;
            }

            _lastMailingTime = DateTime.Now;

            string timeText = _lastMailingTime.ToString("dd.MM.yyyy HH:mm:ss");

            txtLog.AppendText(Environment.NewLine);
            txtLog.AppendText("Дата і час розсилки: " + timeText + Environment.NewLine);
            txtLog.AppendText("Магазин надсилає повідомлення: " + message + Environment.NewLine);

            _store.Notify(message);
        }

        private void BtnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void OnMessageSent(ISubscriber subscriber, string message)
        {
            string timeText = _lastMailingTime.ToString("HH:mm:ss");

            txtLog.AppendText(
                "[" + timeText + "] Повідомлення отримав клієнт: "
                + subscriber.Name
                + Environment.NewLine
            );
        }

        private void RefreshLists()
        {
            lstAllCustomers.Items.Clear();
            lstSubscribers.Items.Clear();

            foreach (Customer customer in _allCustomers)
            {
                bool isSubscribed = _store.Subscribers.Contains(customer);

                if (!isSubscribed)
                {
                    lstAllCustomers.Items.Add(customer);
                }
            }

            foreach (ISubscriber subscriber in _store.Subscribers)
            {
                lstSubscribers.Items.Add(subscriber);
            }
        }
    }
}