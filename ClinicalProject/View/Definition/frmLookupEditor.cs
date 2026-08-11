using ClinicalProject.View.Accounting;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicalProject.View
{
    public partial class frmLookupEditor : Form
    {
        public frmLookupEditor()
        {
            //  InitializeComponent();
        }
        private readonly LookupConfig _config;
        private readonly string _connStr = "Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True";
        public frmLookupEditor(LookupConfig config)
        {
            InitializeComponent();
            _config = config;
            this.Text = _config.Title;
            lbl_Baslik.Text = _config.Title;
        }
        private void GridKolonlariOlustur()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                Visible = false
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Durum",
                DataPropertyName = "Durum",
                Visible = false
            });
            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Guncelle",
                HeaderText = "",
                Text = "Güncelle",
                UseColumnTextForButtonValue = true
            });
            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "SilGeriYukle",
                HeaderText = "",
                UseColumnTextForButtonValue = false
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ad",
                DataPropertyName = "Ad",
                HeaderText = "Kategoriler",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void VerileriGoster()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
              
                string statusFiltre = m_checkDeleted.Checked ? $"WHERE {_config.StatusColumn} = 0"  : $"WHERE {_config.StatusColumn} = 1";

                string sorgu = $@"SELECT {_config.IdColumn} AS Id, 
                                     {_config.NameColumn} AS Ad, 
                                     {_config.StatusColumn} AS Durum
                              FROM {_config.TableName}
                              {statusFiltre}
                              ORDER BY {_config.NameColumn}";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                da.Fill(dt);
            }
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = dt;
        }
        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                var row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["Id"].Value != null)
                {
                    txt_Id.Text = row.Cells["Id"].Value.ToString();
                    txt_Deger.Text = row.Cells["Ad"].Value.ToString();
                }
                if (dataGridView1.Columns[e.ColumnIndex].Name == "SilGeriYukle")
                {
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    bool aktifMi = Convert.ToBoolean(row.Cells["Durum"].Value);
                    SilVeyaGeriYukle(id, aktifMi);
                }
                else if (dataGridView1.Columns[e.ColumnIndex].Name == "Guncelle")
                {
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show($"Hata: {hata.Message}");
            }
        }

        public void datagridcolumnayarla()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[2].Value.ToString().Trim() != "")
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader; 
            }
            else
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; 
            }
        }
        private void SilVeyaGeriYukle(int id, bool aktifMi)
        {
            int yeniDurum = aktifMi ? 0 : 1;

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sorgu = $@"UPDATE {_config.TableName} 
                               SET {_config.StatusColumn} = @Durum 
                               WHERE {_config.IdColumn} = @Id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@Durum", yeniDurum);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            VerileriGoster();
        }
        private void Kaydet()
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sorgu = $@"INSERT INTO {_config.TableName} ({_config.NameColumn}, {_config.StatusColumn}) 
                               VALUES (@Ad, 1)";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@Ad", txt_Deger.Text.Trim());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Temizle();
            VerileriGoster();
        }
        private void Update()
        {
            if (!int.TryParse(txt_Id.Text, out int id))
            {
                MessageBox.Show("Geçersiz ID.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sorgu = $@"UPDATE {_config.TableName} 
                               SET {_config.NameColumn} = @Ad ,
                               UpdateDateTime = @UpdateDateTime
                               WHERE {_config.IdColumn} = @Id";
                SqlCommand komut = new SqlCommand(sorgu, conn);
                komut.Parameters.AddWithValue("@Ad", txt_Deger.Text.Trim());
                komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
                komut.Parameters.AddWithValue("@Id", id);
                conn.Open();
                komut.ExecuteNonQuery();
            }
            Temizle();
            VerileriGoster();
        }

        private void Temizle()
        {
            txt_Deger.Clear();
            txt_Id.Clear();
        }
        private void frmLookupEditor_Load(object sender, EventArgs e)
        {
            this.Text = _config.Title;
            this.Text = _config.Title;
            lbl_Baslik.Text = _config.FieldLabel;
            GridKolonlariOlustur();
            VerileriGoster();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == "SilGeriYukle")
            {
                bool aktifMi = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells["Durum"].Value);
                e.Value = aktifMi ? "Sil" : "Geri Yükle";
            }
        }

        private void btn_Temizle_Click_1(object sender, EventArgs e) => Temizle();

        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            VerileriGoster();
        }

        private void btn_Kaydet_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("Lütfen bir değer girin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_Id.Text))
                Kaydet();
            else
                Update();
        }


    }
}
