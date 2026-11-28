using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace ETUT_PROJESI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SayisalEtut.sql;Integrated Security=True;TrustServerCertificate=True");
        void listeleDers()
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLDERSLER", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
           cmbDers.DisplayMember = "DERSAD";
            cmbDers.ValueMember = "DERSID";
            cmbDers.DataSource = dt;
        }
        void ogrenciListele()
        {
            SqlDataAdapter da1 = new SqlDataAdapter("Select * From TBLOGRENCİ", baglanti);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            dataGridView2.DataSource = dt1;
        }
        void listeEtut()
        {
            SqlDataAdapter da3 = new SqlDataAdapter("execute Etut", baglanti);
            DataTable dt = new DataTable();
            da3.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            listeleDers();
            listeEtut();
            ogrenciListele();


        }

        private void cmbDers_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataAdapter da2 = new SqlDataAdapter("Select * From TBLOGRETMEN where BRANSID=" + cmbDers.SelectedValue, baglanti);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            cbmOgretmen.DisplayMember = "AD";
            cbmOgretmen.ValueMember = "OGRTID";
            cbmOgretmen.DataSource = dt2;
        }

        private void btnEtutOlustur_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into TBLETUT (DERSID,OGRETMENID,TARIH,SAAT) values (@p1,@p2,@p3,@p4)", baglanti);
            komut.Parameters.AddWithValue("@p1", cmbDers.SelectedValue);
            komut.Parameters.AddWithValue("@p2", cbmOgretmen.SelectedValue);
            komut.Parameters.AddWithValue("@p3", maskedTextBox3.Text);
            komut.Parameters.AddWithValue("@p4", maskedTextBox4.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Etüt Oluşturuldu" + MessageBoxIcon.Warning);

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            lbletutid.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();

        }

        private void eklebuton_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("UPDATE TBLETUT SET OGERNCIID=@p1 WHERE ID=@p2", baglanti);
            komut2.Parameters.AddWithValue("@p1", textBox2.Text);
            komut2.Parameters.AddWithValue("@p2", lbletutid.Text);
            komut2.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrenci Atandı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("insert into TBLOGRENCİ (AD,SOYAD,SINIF) values (@p1,@p2,@p3)", baglanti);
            komut3.Parameters.AddWithValue("@p1", textBox3.Text);
            komut3.Parameters.AddWithValue("@p2", textBox4.Text);
            komut3.Parameters.AddWithValue("@p3", textBox5.Text);
            komut3.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrenci Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
