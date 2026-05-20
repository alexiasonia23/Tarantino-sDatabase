using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TarantinoDB
{
    public partial class Form1 : Form
    {
        private readonly SqlConnection con = new SqlConnection(
           "Data Source=(LocalDB)\\MSSQLLocalDB; AttachDbFilename=\"C:\\Users\\ade\\source\\repos\\Tarantino'sDatabase\\Tarantino'sDatabase\\Tarantion'sDatabase.mdf\";Integrated Security=True");

        private DataSet dsMovies = new DataSet();
        private DataSet dsChars = new DataSet();

        public Form1()
        {
            InitializeComponent();
            LoadMovies();
        }

        private void LoadMovies(string filter = "")
        {
            dsMovies = new DataSet();
            string sql = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM Movies ORDER BY Year"
                : $"SELECT * FROM Movies WHERE Title LIKE '%{filter}%' ORDER BY Year";
            con.Open();
            new SqlDataAdapter(sql, con).Fill(dsMovies, "Movies");
            con.Close();
            listBoxMovies.Items.Clear();
            foreach (DataRow dr in dsMovies.Tables["Movies"].Rows)
                listBoxMovies.Items.Add(dr["Title"].ToString());
        }

        private void LoadCharacters(int movieId)
        {
            dsChars = new DataSet();
            con.Open();
            new SqlDataAdapter(
                $"SELECT Name, Actor, Role FROM Characters WHERE MovieId={movieId}", con)
                .Fill(dsChars, "Characters");
            con.Close();
            dgvChars.DataSource = dsChars.Tables["Characters"];
            listBoxChars.Items.Clear();
            foreach (DataRow dr in dsChars.Tables["Characters"].Rows)
                listBoxChars.Items.Add(dr["Name"].ToString());
        }

        private void listBoxMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxMovies.SelectedIndex < 0) return;
            string selected = listBoxMovies.SelectedItem.ToString();
            foreach (DataRow dr in dsMovies.Tables["Movies"].Rows)
            {
                if (dr["Title"].ToString() != selected) continue;
                txtTitle.Text = dr["Title"].ToString();
                txtYear.Text = dr["Year"].ToString();
                txtGenre.Text = dr["Genre"].ToString();
                txtRating.Text = dr["Rating"].ToString();
                LoadCharacters(Convert.ToInt32(dr["Id"]));
                break;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            con.Open();
            var cmd = new SqlCommand(
                "INSERT INTO Movies (Title,Year,Genre,Rating) VALUES (@t,@y,@g,@r)", con);
            cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
            cmd.Parameters.AddWithValue("@y", int.Parse(txtYear.Text.Trim()));
            cmd.Parameters.AddWithValue("@g", txtGenre.Text.Trim());
            cmd.Parameters.AddWithValue("@r", decimal.Parse(txtRating.Text.Trim()));
            cmd.ExecuteNonQuery();
            con.Close();
            LoadMovies();
            ClearFields();
            MessageBox.Show("Movie added!", "Success");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (listBoxMovies.SelectedIndex < 0) { MessageBox.Show("Select a movie first."); return; }
            if (!ValidateInputs()) return;
            int id = GetMovieId(listBoxMovies.SelectedItem.ToString());
            con.Open();
            var cmd = new SqlCommand(
                "UPDATE Movies SET Title=@t,Year=@y,Genre=@g,Rating=@r WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
            cmd.Parameters.AddWithValue("@y", int.Parse(txtYear.Text.Trim()));
            cmd.Parameters.AddWithValue("@g", txtGenre.Text.Trim());
            cmd.Parameters.AddWithValue("@r", decimal.Parse(txtRating.Text.Trim()));
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
            LoadMovies();
            MessageBox.Show("Movie updated!", "Success");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxMovies.SelectedIndex < 0) { MessageBox.Show("Select a movie first."); return; }
            string title = listBoxMovies.SelectedItem.ToString();
            if (MessageBox.Show($"Delete '{title}'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            int id = GetMovieId(title);
            con.Open();
            new SqlCommand($"DELETE FROM Characters WHERE MovieId={id}", con).ExecuteNonQuery();
            new SqlCommand($"DELETE FROM Movies WHERE Id={id}", con).ExecuteNonQuery();
            con.Close();
            LoadMovies();
            ClearFields();
            dgvChars.DataSource = null;
            listBoxChars.Items.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMovies(txtSearch.Text.Trim());
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) LoadMovies(txtSearch.Text.Trim());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadMovies();
        }

        private void ClearFields()
        {
            txtTitle.Clear(); txtYear.Clear();
            txtGenre.Clear(); txtRating.Clear();
            txtSearch.Clear();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtGenre.Text) ||
                string.IsNullOrWhiteSpace(txtRating.Text))
            {
                MessageBox.Show("Fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtYear.Text, out _) || !decimal.TryParse(txtRating.Text, out _))
            {
                MessageBox.Show("Year must be a whole number, Rating must be decimal e.g. 8.9", "Validation");
                return false;
            }
            return true;
        }

        private int GetMovieId(string title)
        {
            foreach (DataRow dr in dsMovies.Tables["Movies"].Rows)
                if (dr["Title"].ToString() == title)
                    return Convert.ToInt32(dr["Id"]);
            return -1;
        }
    }
}