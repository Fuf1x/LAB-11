using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace laborator_11
{
    public partial class Form1 : Form
    {
        private readonly SqlConnection conn;
        private readonly BindingList<Angajat> lista = new BindingList<Angajat>();

        public Form1()
        {
            InitializeComponent();

            // ÎNLOCUIEȘTE CU STRING-UL TĂU DE CONEXIUNE!
            string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Companie;Integrated Security=True";
            conn = new SqlConnection(connectionString);
        }

        private void CurataCampuri()
        {
            txtNume.Clear();
            txtPrenume.Clear();
            txtFunctie.Clear();
            txtSalariu.Clear();
            txtVarsta.Clear();
            txtStaj.Clear();
            txtNume.Focus();
        }

        private bool ValidareDate()
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Introduceți numele!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenume.Text))
            {
                MessageBox.Show("Introduceți prenumele!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenume.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFunctie.Text))
            {
                MessageBox.Show("Introduceți funcția!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFunctie.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSalariu.Text))
            {
                MessageBox.Show("Introduceți salariul!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalariu.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVarsta.Text))
            {
                MessageBox.Show("Introduceți vârsta!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVarsta.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStaj.Text))
            {
                MessageBox.Show("Introduceți stajul (vechimea în ani)!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaj.Focus();
                return false;
            }

            if (!double.TryParse(txtSalariu.Text, out double salariu) || salariu < 0)
            {
                MessageBox.Show("Salariul trebuie să fie un număr pozitiv valid!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalariu.Focus();
                return false;
            }

            if (!int.TryParse(txtVarsta.Text, out int varsta) || varsta < 18 || varsta > 100)
            {
                MessageBox.Show("Vârsta trebuie să fie un număr între 18 și 100!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVarsta.Focus();
                return false;
            }

            if (!int.TryParse(txtStaj.Text, out int staj) || staj < 0 || staj > 50)
            {
                MessageBox.Show("Stajul trebuie să fie un număr între 0 și 50!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaj.Focus();
                return false;
            }

            if (staj > varsta - 18)
            {
                MessageBox.Show("Stajul nu poate fi mai mare decât vârsta minus 18 ani!", "Eroare validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaj.Focus();
                return false;
            }

            return true;
        }

        private void IncarcaTotiiAngajatii()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Angajati ORDER BY Nume, Prenume", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns.Count > 0)
                    {
                        dataGridView1.Columns["Id"].Width = 50;
                        dataGridView1.Columns["Nume"].Width = 100;
                        dataGridView1.Columns["Prenume"].Width = 100;
                        dataGridView1.Columns["Functie"].Width = 100;
                        dataGridView1.Columns["Salariu"].Width = 80;
                        dataGridView1.Columns["Varsta"].Width = 60;
                        dataGridView1.Columns["Staj"].Width = 60;

                        dataGridView1.Columns["Id"].HeaderText = "ID";
                        dataGridView1.Columns["Nume"].HeaderText = "Nume";
                        dataGridView1.Columns["Prenume"].HeaderText = "Prenume";
                        dataGridView1.Columns["Functie"].HeaderText = "Funcție";
                        dataGridView1.Columns["Salariu"].HeaderText = "Salariu (lei)";
                        dataGridView1.Columns["Varsta"].HeaderText = "Vârstă";
                        dataGridView1.Columns["Staj"].HeaderText = "Staj (ani)";
                    }
                }

                Text = $"Gestionare Angajați - {dataGridView1.Rows.Count} înregistrări";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea datelor: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                MessageBox.Show("Conexiunea la baza de date a fost stabilită cu succes!", "Conexiune reușită", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
                IncarcaTotiiAngajatii();
                dataGridView1.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nu s-a putut conecta la baza de date!\n\n{ex.Message}\n\nVerificați string-ul de conexiune.", "Eroare conexiune", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!ValidareDate()) return;

            lista.Add(new Angajat
            {
                Nume = txtNume.Text.Trim(),
                Prenume = txtPrenume.Text.Trim(),
                Functie = txtFunctie.Text.Trim(),
                Salariu = Convert.ToDouble(txtSalariu.Text),
                Varsta = Convert.ToInt32(txtVarsta.Text),
                Staj = Convert.ToInt32(txtStaj.Text)
            });

            MessageBox.Show("Angajat adăugat în lista locală!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CurataCampuri();
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (!ValidareDate()) return;

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand("INSERT INTO Angajati (Nume, Prenume, Functie, Salariu, Varsta, Staj) VALUES (@n, @p, @f, @s, @v, @st)", conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@f", txtFunctie.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", Convert.ToDouble(txtSalariu.Text));
                    cmd.Parameters.AddWithValue("@v", Convert.ToInt32(txtVarsta.Text));
                    cmd.Parameters.AddWithValue("@st", Convert.ToInt32(txtStaj.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Angajat salvat cu succes în baza de date!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CurataCampuri();
                IncarcaTotiiAngajatii();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la salvare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnAfisare_Click(object sender, EventArgs e)
        {
            IncarcaTotiiAngajatii();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.Cells["Id"].Value == null)
            {
                MessageBox.Show("Selectați un angajat din listă pentru modificare!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidareDate()) return;

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE Angajati SET Nume=@n, Prenume=@p, Functie=@f, Salariu=@s, Varsta=@v, Staj=@st WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@f", txtFunctie.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", Convert.ToDouble(txtSalariu.Text));
                    cmd.Parameters.AddWithValue("@v", Convert.ToInt32(txtVarsta.Text));
                    cmd.Parameters.AddWithValue("@st", Convert.ToInt32(txtStaj.Text));
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Angajat modificat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CurataCampuri();
                IncarcaTotiiAngajatii();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la modificare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.Cells["Id"].Value == null)
            {
                MessageBox.Show("Selectați un angajat din listă pentru ștergere!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Sunteți sigur că doriți să ștergeți acest angajat?\nAceastă operație este ireversibilă!", "Confirmare ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                string numeAngajat = dataGridView1.CurrentRow.Cells["Nume"].Value.ToString();
                string prenumeAngajat = dataGridView1.CurrentRow.Cells["Prenume"].Value.ToString();

                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM Angajati WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Angajatul {numeAngajat} {prenumeAngajat} a fost șters cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CurataCampuri();
                IncarcaTotiiAngajatii();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la ștergere: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Introduceți numele pentru căutare!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Angajati WHERE Nume LIKE @nume ORDER BY Nume, Prenume", conn))
                {
                    cmd.Parameters.AddWithValue("@nume", "%" + txtNume.Text.Trim() + "%");

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                            Text = $"Gestionare Angajați - Rezultate căutare: {dt.Rows.Count} înregistrări";
                            MessageBox.Show($"S-au găsit {dt.Rows.Count} angajat(e) cu numele '{txtNume.Text}'!", "Rezultate căutare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"Nu s-a găsit niciun angajat cu numele '{txtNume.Text}'!", "Căutare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            IncarcaTotiiAngajatii();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la căutare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["Id"].Value != null)
            {
                txtNume.Text = dataGridView1.Rows[e.RowIndex].Cells["Nume"].Value.ToString();
                txtPrenume.Text = dataGridView1.Rows[e.RowIndex].Cells["Prenume"].Value.ToString();
                txtFunctie.Text = dataGridView1.Rows[e.RowIndex].Cells["Functie"].Value.ToString();
                txtSalariu.Text = dataGridView1.Rows[e.RowIndex].Cells["Salariu"].Value.ToString();
                txtVarsta.Text = dataGridView1.Rows[e.RowIndex].Cells["Varsta"].Value?.ToString() ?? "";
                txtStaj.Text = dataGridView1.Rows[e.RowIndex].Cells["Staj"].Value?.ToString() ?? "";
            }
        }
    }
}