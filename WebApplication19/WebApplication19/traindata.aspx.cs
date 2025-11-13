using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace linqdemo
{
    public partial class traindata : System.Web.UI.Page
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=train_master;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowAll();
            }
        }

        void ShowAll()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetTrains", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtType.Text))
                {
                    Response.Write("<script>alert('Please fill in required fields');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_InsertTrain", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@train_name", txtName.Text);
                        cmd.Parameters.AddWithValue("@train_type", txtType.Text);
                        cmd.Parameters.AddWithValue("@arrival_time", TimeSpan.Parse(txtArrival.Text));
                        cmd.Parameters.AddWithValue("@departure_time", TimeSpan.Parse(txtDeparture.Text));
                        cmd.Parameters.AddWithValue("@start_location", txtStart.Text);
                        cmd.Parameters.AddWithValue("@end_location", txtEnd.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearForm();
                ShowAll();
                Response.Write("<script>alert('Train added successfully!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    Response.Write("<script>alert('Please enter Train ID to update');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateTrain", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@train_id", int.Parse(txtID.Text));
                        cmd.Parameters.AddWithValue("@train_name", txtName.Text);
                        cmd.Parameters.AddWithValue("@train_type", txtType.Text);
                        cmd.Parameters.AddWithValue("@arrival_time", TimeSpan.Parse(txtArrival.Text));
                        cmd.Parameters.AddWithValue("@departure_time", TimeSpan.Parse(txtDeparture.Text));
                        cmd.Parameters.AddWithValue("@start_location", txtStart.Text);
                        cmd.Parameters.AddWithValue("@end_location", txtEnd.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearForm();
                ShowAll();
                Response.Write("<script>alert('Train updated successfully!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    Response.Write("<script>alert('Please enter Train ID to delete');</script>");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteTrain", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@train_id", int.Parse(txtID.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearForm();
                ShowAll();
                Response.Write("<script>alert('Train deleted successfully!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSearch.Text))
                {
                    ShowAll();
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_SearchTrain", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@keyword", txtSearch.Text);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            ShowAll();
            txtSearch.Text = "";
        }

        void ClearForm()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtType.Text = "";
            txtArrival.Text = "";
            txtDeparture.Text = "";
            txtStart.Text = "";
            txtEnd.Text = "";
        }
    }
}