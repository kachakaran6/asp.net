using System;
using System.Linq;
using System.Configuration;

namespace WebApplication14
{

    public partial class _Default : System.Web.UI.Page
    {
        // DataContext will be created per request using configured connection string
        TrainDataDataContext db;

        protected void Page_Load(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["TrainDb"].ConnectionString;
            db = new TrainDataDataContext(conn);

            if (!IsPostBack) ShowAll();
        }

        void ShowAll()
        {
            GridView1.DataSource = db.sp_GetTrains();
            GridView1.DataBind();
        }

        void ClearFields()
        {
            txtID.Text = txtName.Text = txtType.Text = txtArrival.Text = txtDeparture.Text = txtStart.Text = txtEnd.Text = "";
            lblMsg.Text = "";
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtStart.Text) || string.IsNullOrWhiteSpace(txtEnd.Text))
            {
                lblMsg.Text = "Name, Start and End are required.";
                return;
            }
            if (!TimeSpan.TryParse(txtArrival.Text, out TimeSpan arr) || !TimeSpan.TryParse(txtDeparture.Text, out TimeSpan dep))
            {
                lblMsg.Text = "Invalid time format. Use HH:mm (e.g. 09:30).";
                return;
            }

            try
            {
                db.sp_InsertTrain(txtName.Text.Trim(), txtType.Text.Trim(), arr, dep, txtStart.Text.Trim(), txtEnd.Text.Trim());
                ShowAll();
                ClearFields();
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!int.TryParse(txtID.Text, out int id))
            {
                lblMsg.Text = "Select a record to update (use Select in GridView).";
                return;
            }
            if (!TimeSpan.TryParse(txtArrival.Text, out TimeSpan arr) || !TimeSpan.TryParse(txtDeparture.Text, out TimeSpan dep))
            {
                lblMsg.Text = "Invalid time format. Use HH:mm.";
                return;
            }

            try
            {
                db.sp_UpdateTrain(id, txtName.Text.Trim(), txtType.Text.Trim(), arr, dep, txtStart.Text.Trim(), txtEnd.Text.Trim());
                ShowAll();
                ClearFields();
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error: " + ex.Message;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!int.TryParse(txtID.Text, out int id))
            {
                lblMsg.Text = "Select a record to delete first.";
                return;
            }
            try
            {
                db.sp_DeleteTrain(id);
                ShowAll();
                ClearFields();
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error: " + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            GridView1.DataSource = db.sp_SearchTrain(txtSearch.Text.Trim());
            GridView1.DataBind();
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            ShowAll();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            int selIndex = GridView1.SelectedIndex;
            if (selIndex < 0) return;

            int id = (int)GridView1.DataKeys[selIndex].Value;
            txtID.Text = id.ToString();

            // fetch the full record
            var t = db.train_info.SingleOrDefault(x => x.train_id == id);
            if (t != null)
            {
                txtName.Text = t.train_name;
                txtType.Text = t.train_type;
                txtArrival.Text = t.arrival_time.HasValue ? t.arrival_time.Value.ToString(@"hh\:mm") : "";
                txtDeparture.Text = t.departure_time.HasValue ? t.departure_time.Value.ToString(@"hh\:mm") : "";
                txtStart.Text = t.start_location;
                txtEnd.Text = t.end_location;
            }
        }
    }
}
