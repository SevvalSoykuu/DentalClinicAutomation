using ClinicalProject.View.Accounting;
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
        private int _seciliId = 0; // 0 => yeni kayıt, dolu => güncelleme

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

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ad",
                DataPropertyName = "Ad",
                HeaderText = "Kategoriler",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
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
        }

        private void VerileriGoster()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string statusFiltre = m_checkDeleted.Checked ? "" : $"WHERE {_config.StatusColumn} = 1";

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
                datagridcolumnayarla();

                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[2].Value.ToString().Trim() != "")
                {
                    if (e.ColumnIndex == col_Guncelle.Index) /// buton indexi
                    {
                      //  Guncelle();
                    }
                    else if (e.ColumnIndex == col_SilGeriYukle.Index) /// buton indexi
                    {
                      // SilVeyaGeriYukle()
                    }

                }
                //m_txtRaporTuru.Focus();
                //m_txtRaporTuru.Select();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message);
            }

            //if (e.RowIndex < 0) return;
            //if (dataGridView1.Rows.Count == 0) return;

            //var row = dataGridView1.Rows[e.RowIndex];

            //if (dataGridView1.Columns[e.ColumnIndex].Name == "Guncelle")
            //{
            //    _seciliId = Convert.ToInt32(row.Cells["Id"].Value);
            //    txt_Deger.Text = row.Cells["Ad"].Value.ToString();
            //}
            //else if (dataGridView1.Columns[e.ColumnIndex].Name == "SilGeriYukle")
            //{
            //    int id = Convert.ToInt32(row.Cells["Id"].Value);
            //    bool aktifMi = Convert.ToBoolean(row.Cells["Durum"].Value);
            //    SilVeyaGeriYukle(id, aktifMi);
            //}
        }


        public void datagridcolumnayarla()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[2].Value.ToString().Trim() != "")
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader; // boyut ayarlama
            }
            else
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // boyut ayarlama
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

        private void Guncelle()
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sorgu = $@"UPDATE {_config.TableName} 
                               SET {_config.NameColumn} = @Ad 
                               WHERE {_config.IdColumn} = @Id";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.AddWithValue("@Ad", txt_Deger.Text.Trim());
                cmd.Parameters.AddWithValue("@Id", _seciliId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Temizle();
            VerileriGoster();
        }

        private void Temizle()
        {
            txt_Deger.Clear();
            _seciliId = 0;
            btn_Kaydet.Text = "Kaydet";
        }
        private void frmLookupEditor_Load(object sender, EventArgs e)
        {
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

            if (_seciliId == 0)
                Kaydet();
            else
                Guncelle();
        }
    }
}
