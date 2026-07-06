using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace QRCodeWebcam
{
    public partial class ucSearch : UserControl { 
        public ucSearch()
        {
            InitializeComponent();

        }

        private void ucSearch_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_MouseEnter(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchData(txtSearch.Text);
        }

        private DataTable dataTable;
        private void SearchData(string searchText)
        {
            listSearch.Items.Clear();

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
                    listSearch.Items.Add(item);
                }
            }
        }

        public void CreateColumns()
        {
            // Assuming listView1 is your ListView control
            listSearch.View = View.Details; // Set the view to show details (with columns)

            // Add columns
            listSearch.Columns.Add("Name", 200);
            listSearch.Columns.Add("Gender", 100);
            listSearch.Columns.Add("Class", 100);
            listSearch.Columns.Add("Date", 150);
            listSearch.Columns.Add("Time of Check-in", 150);

        }
    }
}
