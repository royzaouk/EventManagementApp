using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace assign1_RoyZaouk
{
    public partial class Form1 : Form
    {
        List<Event> itemList = new List<Event>();
        public Form1()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Add countries to ComboBox
            cb_country.Items.Add("Lebanon");
            cb_country.Items.Add("France");
            cb_country.Items.Add("USA");
            cb_country.Items.Add("Germany");
            cb_country.Items.Add("Italy");
            cb_country.SelectedIndex = 0;

            // Initialize events
            itemList.Add(new Event("Concert", "14/04/2025", "Lebanon", 50));
            itemList.Add(new Event("Football Match", "20/04/2025", "France", 5));
            itemList.Add(new Event("Art Show", "22/04/2025", "USA", 0));
            itemList.Add(new Event("Tech Conference", "25/04/2025", "Germany", 15));
            itemList.Add(new Event("Music Festival", "30/04/2025", "Italy", 0));

            // Display in ListBox
            listEvents.Items.Clear();
            foreach (Event ev in itemList)
            {
                listEvents.Items.Add(ev);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            // Check if all fields are filled
            if (txt_name.Text == "")
            {
                MessageBox.Show("Please enter the event name!");
                return;
            }
            if (cb_country.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a country!");
                return;
            }

            // Get values from the form
            string name = txt_name.Text;
            string date = dtp_date.Value.ToString("dd/MM/yyyy");
            string country = cb_country.SelectedItem.ToString();
            int seats = (int)numupdown_seats.Value;

            // Create new event and add it
            Event newEvent = new Event(name, date, country, seats);
            itemList.Add(newEvent);
            listEvents.Items.Add(newEvent);

            // Clear the fields after adding
            txt_name.Text = "";
            cb_country.SelectedIndex = 0;
            numupdown_seats.Value = 0;
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            // Check if something is selected
            if (listEvents.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an event to remove!");
                return;
            }

            // Get the selected event
            Event selectedEvent = (Event)listEvents.SelectedItem;

            // Remove from both the list and the listbox
            itemList.Remove(selectedEvent);
            listEvents.Items.Remove(selectedEvent);
        }

        private void btn_eventsupten_Click(object sender, EventArgs e)
        {
            // LINQ query to get events with seats > 10
            var result = from ev in itemList
                         where ev.AvailableSeats > 10
                         select ev;

            txt_readsearch.Clear();
            foreach (Event ev in result)
            {
                txt_readsearch.AppendText(ev.ToString() + "\r\n");
            }
        }

        private void btn_numseats_Click(object sender, EventArgs e)
        {
            // LINQ method to get total number of seats
            int totalSeats = itemList.Sum(ev => ev.AvailableSeats);

            txt_readsearch.Clear();
            txt_readsearch.AppendText("Total number of seats in all events: " + totalSeats);
        }

        private void btn_distinctcountry_Click(object sender, EventArgs e)
        {
            // LINQ query to get all distinct countries
            var result = (from ev in itemList
                          select ev.Country).Distinct();

            txt_readsearch.Clear();
            foreach (string country in result)
            {
                txt_readsearch.AppendText(country + "\r\n");
            }
        }

        private void btn_noseats_Click(object sender, EventArgs e)
        {
            // LINQ method to get events with no seats
            var result = itemList.Where(ev => ev.AvailableSeats == 0);

            txt_readsearch.Clear();
            foreach (Event ev in result)
            {
                txt_readsearch.AppendText(ev.ToString() + "\r\n");
            }
        }

        private void txt_searchname_TextChanged(object sender, EventArgs e)
        {
            // Filter events while typing the name
            var result = itemList.Where(ev => ev.EventName.ToLower().Contains(txt_searchname.Text.ToLower()));

            txt_readsearch.Clear();
            foreach (Event ev in result)
            {
                txt_readsearch.AppendText(ev.ToString() + "\r\n");
            }
        }

        private void dtp_searchdate_ValueChanged(object sender, EventArgs e)
        {
            // Filter events by selected date
            string selectedDate = dtp_searchdate.Value.ToString("dd/MM/yyyy");

            var result = itemList.Where(ev => ev.EventDate == selectedDate);

            txt_readsearch.Clear();
            foreach (Event ev in result)
            {
                txt_readsearch.AppendText(ev.ToString() + "\r\n");
            }
        }
    }
    
}
