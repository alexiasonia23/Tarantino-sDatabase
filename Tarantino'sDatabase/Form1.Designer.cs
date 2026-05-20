namespace TarantinoDB
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.listBoxMovies = new System.Windows.Forms.ListBox();
            this.listBoxChars = new System.Windows.Forms.ListBox();
            this.dgvChars = new System.Windows.Forms.DataGridView();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtGenre = new System.Windows.Forms.TextBox();
            this.txtRating = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblGenre = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblMovies = new System.Windows.Forms.Label();
            this.lblChars = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // listBoxMovies
            this.listBoxMovies.Location = new System.Drawing.Point(12, 30);
            this.listBoxMovies.Name = "listBoxMovies";
            this.listBoxMovies.Size = new System.Drawing.Size(180, 160);
            this.listBoxMovies.SelectedIndexChanged += new System.EventHandler(this.listBoxMovies_SelectedIndexChanged);

            // listBoxChars
            this.listBoxChars.Location = new System.Drawing.Point(12, 220);
            this.listBoxChars.Name = "listBoxChars";
            this.listBoxChars.Size = new System.Drawing.Size(180, 120);

            // dgvChars
            this.dgvChars.Location = new System.Drawing.Point(200, 340);
            this.dgvChars.Name = "dgvChars";
            this.dgvChars.Size = new System.Drawing.Size(520, 150);
            this.dgvChars.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // lblMovies
            this.lblMovies.Text = "Movies";
            this.lblMovies.Location = new System.Drawing.Point(12, 12);

            // lblChars
            this.lblChars.Text = "Characters";
            this.lblChars.Location = new System.Drawing.Point(12, 204);

            // lblTitle
            this.lblTitle.Text = "Title";
            this.lblTitle.Location = new System.Drawing.Point(200, 12);

            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(200, 30);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(250, 22);

            // lblYear
            this.lblYear.Text = "Year";
            this.lblYear.Location = new System.Drawing.Point(200, 62);

            // txtYear
            this.txtYear.Location = new System.Drawing.Point(200, 80);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(100, 22);

            // lblGenre
            this.lblGenre.Text = "Genre";
            this.lblGenre.Location = new System.Drawing.Point(200, 112);

            // txtGenre
            this.txtGenre.Location = new System.Drawing.Point(200, 130);
            this.txtGenre.Name = "txtGenre";
            this.txtGenre.Size = new System.Drawing.Size(150, 22);

            // lblRating
            this.lblRating.Text = "Rating (e.g. 8.9)";
            this.lblRating.Location = new System.Drawing.Point(360, 62);

            // txtRating
            this.txtRating.Location = new System.Drawing.Point(360, 80);
            this.txtRating.Name = "txtRating";
            this.txtRating.Size = new System.Drawing.Size(80, 22);

            // lblSearch
            this.lblSearch.Text = "Search";
            this.lblSearch.Location = new System.Drawing.Point(200, 162);

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(200, 180);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 22);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);

            // btnSearch
            this.btnSearch.Text = "Search";
            this.btnSearch.Location = new System.Drawing.Point(410, 178);
            this.btnSearch.Size = new System.Drawing.Size(75, 26);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnAdd
            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(200, 220);
            this.btnAdd.Size = new System.Drawing.Size(75, 26);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(285, 220);
            this.btnUpdate.Size = new System.Drawing.Size(75, 26);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(370, 220);
            this.btnDelete.Size = new System.Drawing.Size(75, 26);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(455, 220);
            this.btnClear.Size = new System.Drawing.Size(75, 26);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(740, 510);
            this.Name = "Form1";
            this.Text = "Tarantino Database";
            this.Controls.Add(this.listBoxMovies);
            this.Controls.Add(this.listBoxChars);
            this.Controls.Add(this.dgvChars);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.txtGenre);
            this.Controls.Add(this.txtRating);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.lblGenre);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblMovies);
            this.Controls.Add(this.lblChars);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ListBox listBoxMovies;
        private System.Windows.Forms.ListBox listBoxChars;
        private System.Windows.Forms.DataGridView dgvChars;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtGenre;
        private System.Windows.Forms.TextBox txtRating;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblMovies;
        private System.Windows.Forms.Label lblChars;
    }
}