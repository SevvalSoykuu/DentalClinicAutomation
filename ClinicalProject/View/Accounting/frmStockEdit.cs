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
            SqlCommand komut = new SqlCommand("Insert Into Stock (StockName,StockTypeId,Count,Unit,Description,ProductCode,PurchasePrice,MinimumStockCount) Values (@StockName,@StockTypeId,@Count,@Unit,@Description,@ProductCode,@PurchasePrice,@MinimumStockCount) ", Connection);
            komut.Parameters.AddWithValue("@StockName", txt_StockName.Text);
            komut.Parameters.AddWithValue("@StockTypeId", cmb_StockType.SelectedValue);
            komut.Parameters.AddWithValue("@Count", nupd_Count.Value);
            komut.Parameters.AddWithValue("@Unit", cmb_Unit.Text);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ProductCode", txt_ProductCode.Text);
            komut.Parameters.AddWithValue("@PurchasePrice", nupd_PurchasePrise.Value);
            komut.Parameters.AddWithValue("@MinimumStockCount", nupd_MinCount.Value);
            komut.ExecuteNonQuery();
            Connection.Close();
        }
        private void AddStockLoad()
        {
            label8.Visible = true;
            txt_StockId.Visible = true;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter Da = new SqlDataAdapter("Select StockTypeId,TypeName From StockType Order By StockTypeId", Connection);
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
            SqlCommand komut = new SqlCommand("Update Stock Set StockName=@StockName,StockTypeId=@StockTypeId,Count=@Count,Unit=@Unit,Description=@Description,ProductCode=@ProductCode,PurchasePrice=@PurchasePrice ,MinimumStockCount=@MinimumStockCount,UpdateDateTime=@UpdateDateTime WHERE StockId= @StockId", Connection);
            komut.Parameters.AddWithValue("@StockName", txt_StockName.Text);
            komut.Parameters.AddWithValue("@StockTypeId", cmb_StockType.SelectedValue);
            komut.Parameters.AddWithValue("@Count", nupd_Count.Value);
            komut.Parameters.AddWithValue("@Unit", cmb_Unit.Text);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ProductCode", txt_ProductCode.Text);
            komut.Parameters.AddWithValue("@PurchasePrice", nupd_PurchasePrise.Value);
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.Parameters.AddWithValue("@StockId", StockId);
            komut.Parameters.AddWithValue("@MinimumStockCount", nupd_MinCount.Value);
            komut.ExecuteNonQuery();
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
            SqlDataAdapter Da = new SqlDataAdapter("Select * From Stock where StockId =@StockId", Connection);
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
