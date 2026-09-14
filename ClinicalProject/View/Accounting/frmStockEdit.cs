using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ClinicalProject.View.Accounting
{
    public partial class frmStockEdit : Form
    {
        public frmStockEdit()
        {
            InitializeComponent();
        }
        public int StockId { get; set; }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True;Connect Timeout=30");
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_Stocks", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StockName", txt_StockName.Text);
            cmd.Parameters.AddWithValue("@StockTypeId", cmb_StockType.SelectedValue);
            cmd.Parameters.AddWithValue("@Count", nupd_Count.Value);
            cmd.Parameters.AddWithValue("@Unit", cmb_Unit.Text);
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text);
            cmd.Parameters.AddWithValue("@ProductCode", txt_ProductCode.Text);
            cmd.Parameters.AddWithValue("@PurchasePrice", nupd_PurchasePrise.Value);
            cmd.Parameters.AddWithValue("@MinimumStockCount", nupd_MinCount.Value);
            cmd.ExecuteNonQuery();
            Connection.Close();
        }
        private void AddStockLoad()
        {
            label8.Visible = true;
            txt_StockId.Visible = true;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("sel_StockTypeByColumn", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status",1);
            Da.Fill(dt);
            cmb_StockType.DataSource = null;
            cmb_StockType.DataSource = dt;
            cmb_StockType.DisplayMember = "TypeName";
            cmb_StockType.ValueMember = "StockTypeId";
            cmb_StockType.SelectedIndex = -1;
            Connection.Close();
        }
        private void Clean()
        {
            cmb_StockType.SelectedIndex = -1;
            txt_Description.Text = "";
            txt_StockName.Text = "";
            cmb_Unit.SelectedIndex = -1;
            nupd_Count.Value = 0;
            nupd_PurchasePrise.Value = 0;
            txt_ProductCode.Text = "";
            nupd_MinCount.Value = 0;
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("upt_Stocks", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StockName", txt_StockName.Text);
            cmd.Parameters.AddWithValue("@StockTypeId", cmb_StockType.SelectedValue);
            cmd.Parameters.AddWithValue("@Count", nupd_Count.Value);
            cmd.Parameters.AddWithValue("@Unit", cmb_Unit.Text);
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text);
            cmd.Parameters.AddWithValue("@ProductCode", txt_ProductCode.Text);
            cmd.Parameters.AddWithValue("@PurchasePrice", nupd_PurchasePrise.Value);
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.Parameters.AddWithValue("@StockId", StockId);
            cmd.Parameters.AddWithValue("@MinimumStockCount", nupd_MinCount.Value);
            cmd.ExecuteNonQuery();
            Connection.Close();
            txt_StockId.Text = "";
        }
        private void AddStockInfo()
        {
            if (StockId <= 0)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("sel_StocksById",Connection);
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            Da.SelectCommand.Parameters.AddWithValue("@StockId", StockId);
            Da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow Satir = dt.Rows[0];
                txt_StockName.Text = Satir["StockName"].ToString();
                txt_Description.Text = Satir["Description"].ToString();
                txt_ProductCode.Text = Satir["ProductCode"].ToString();
                cmb_StockType.SelectedValue = Satir["StockTypeId"];
                cmb_Unit.Text = Satir["Unit"].ToString();
                nupd_Count.Value = Convert.ToDecimal(Satir["Count"]);
                nupd_PurchasePrise.Value = Convert.ToDecimal(Satir["PurchasePrice"]);
                nupd_MinCount.Value = Convert.ToDecimal(Satir["MinimumStockCount"]);
            }
            Connection.Close();
            txt_StockId.Text = StockId.ToString();
        }
        private void frmStockEdit_Load(object sender, EventArgs e)
        {
            txt_StockId.Text = "";
            AddStockLoad();
            AddStockInfo();
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            Save();
            this.Close();
        }
        private void Save()
        {
            if (cmb_StockType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir stok türü seçin!");
                return;
            }
            if (!string.IsNullOrEmpty(txt_StockId.Text))
            {
                Update();
                MessageBox.Show("Stok başarıyla Güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Insert();
                MessageBox.Show("Stok başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Clean();
        }
    }
}
