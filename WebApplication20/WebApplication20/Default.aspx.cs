using System;
using System.Data;
using System.Web.UI;
using System.Xml;

namespace WebApplication20
{
    public partial class XMLDemo : Page
    {
        string xmlPath;

        protected void Page_Load(object sender, EventArgs e)
        {
            xmlPath = Server.MapPath("~/App_Data/XMLFile1.xml");
            if (!IsPostBack)
            {
                LoadXML();
            }
        }

        private void LoadXML()
        {
            DataSet ds = new DataSet();
            ds.ReadXml(xmlPath);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);

            XmlElement student = doc.CreateElement("Student");

            XmlElement id = doc.CreateElement("Id");
            id.InnerText = txtId.Text;
            student.AppendChild(id);

            XmlElement name = doc.CreateElement("Name");
            name.InnerText = txtName.Text;
            student.AppendChild(name);

            XmlElement dept = doc.CreateElement("Department");
            dept.InnerText = txtDept.Text;
            student.AppendChild(dept);

            doc.DocumentElement.AppendChild(student);
            doc.Save(xmlPath);

            txtId.Text = "";
            txtName.Text = "";
            txtDept.Text = "";

            LoadXML();
        }
    }
}