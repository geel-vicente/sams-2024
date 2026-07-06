using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QRCodeWebcam
{
    public partial class ucAttendance : UserControl
    {
        public ucAttendance()
        {
            InitializeComponent();
            CreateColumns();
            PopulateListView();
        }

        private SqlDataAdapter adapter;
        public void PopulateListView()
        {
            // Connection string for your SQL Server database
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\geel\source\repos\QRCodeWebcam\Database1.mdf;Integrated Security=True";

            // SQL query to retrieve data from your table
            string query = "SELECT dtName, dtSex, dtGrsec, dtDate, dtTime FROM dbAttendance";

            // Create a SqlConnection and a SqlCommand
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Open the connection
                    connection.Open();
                    //For search
                    dataTable = new DataTable();
                    adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(dataTable);

                    // Execute the query and get a SqlDataReader
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Clear existing items in the ListView
                        listAttendance.Items.Clear();

                        // Iterate through the result set
                        while (reader.Read())
                        {
                            // Create a new ListViewItem
                            ListViewItem item = new ListViewItem(reader["dtName"].ToString());

                            // Add sub-items to the ListViewItem];
                            item.SubItems.Add(reader["dtSex"].ToString());
                            item.SubItems.Add(reader["dtGrsec"].ToString());
                            item.SubItems.Add(reader["dtDate"].ToString());
                            item.SubItems.Add(reader["dtTime"].ToString());

                            // Add the ListViewItem to the ListView
                            listAttendance.Items.Add(item);
                        }
                    }
                }
            }

        }

        public void CreateColumns()
        {
            // Assuming listView1 is your ListView control
            listAttendance.View = View.Details; // Set the view to show details (with columns)

            // Add columns
            listAttendance.Columns.Add("Name", 200);
            listAttendance.Columns.Add("Gender", 100);
            listAttendance.Columns.Add("Class", 100);
            listAttendance.Columns.Add("Date", 150);
            listAttendance.Columns.Add("Time of Check-in", 150);

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchData(txtSearch.Text);
        }

        private DataTable dataTable;
        private void SearchData(string searchText)
        {
            listAttendance.Items.Clear();

            foreach (DataRow row in dataTable.Rows)
            {
                if (row[0].ToString().Contains(searchText) ||
                    row[1].ToString().Contains(searchText) ||
                    row[2].ToString().Contains(searchText) ||
                    row[3].ToString().Contains(searchText) ||
                    row[4].ToString().Contains(searchText))
                {
                    ListViewItem item = new ListViewItem(row[0].ToString());
                    item.SubItems.Add(row[1].ToString());
                    item.SubItems.Add(row[2].ToString());
                    item.SubItems.Add(row[3].ToString());
                    item.SubItems.Add(row[4].ToString());
                    listAttendance.Items.Add(item);
                }
            }
        }
    }
}
