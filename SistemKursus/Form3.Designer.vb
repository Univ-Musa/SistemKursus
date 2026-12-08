<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form3
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlHeader = New Panel()
        BtnKeluar = New Button()
        lblJudul = New Label()
        pnlInput = New Panel()
        txtEmail = New TextBox()
        lblEmail = New Label()
        txtNoHp = New TextBox()
        lblNoHp = New Label()
        txtAlamat = New TextBox()
        lblAlamat = New Label()
        cmbJenisKelamin = New ComboBox()
        lblJenisKelamin = New Label()
        txtNamaPeserta = New TextBox()
        lblNamaPeserta = New Label()
        txtKodePeserta = New TextBox()
        lblKodePeserta = New Label()
        pnlMain = New Panel()
        pnlGrid = New Panel()
        dgvPeserta = New DataGridView()
        pnlToolbar = New Panel()
        BtnBersih = New Button()
        BtnHapus = New Button()
        BtnUpdate = New Button()
        BtnTambah = New Button()
        pnlHeader.SuspendLayout()
        pnlInput.SuspendLayout()
        pnlMain.SuspendLayout()
        pnlGrid.SuspendLayout()
        CType(dgvPeserta, ComponentModel.ISupportInitialize).BeginInit()
        pnlToolbar.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        pnlHeader.Controls.Add(BtnKeluar)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(944, 60)
        pnlHeader.TabIndex = 0
        ' 
        ' BtnKeluar
        ' 
        BtnKeluar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnKeluar.BackColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        BtnKeluar.Cursor = Cursors.Hand
        BtnKeluar.FlatAppearance.BorderSize = 0
        BtnKeluar.FlatStyle = FlatStyle.Flat
        BtnKeluar.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        BtnKeluar.ForeColor = Color.White
        BtnKeluar.Location = New Point(829, 14)
        BtnKeluar.Name = "BtnKeluar"
        BtnKeluar.Size = New Size(95, 32)
        BtnKeluar.TabIndex = 1
        BtnKeluar.Text = "Kembali"
        BtnKeluar.UseVisualStyleBackColor = False
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(20, 18)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(219, 25)
        lblJudul.TabIndex = 0
        lblJudul.Text = "DATA MASTER PESERTA"
        ' 
        ' pnlInput
        ' 
        pnlInput.BackColor = Color.White
        pnlInput.BorderStyle = BorderStyle.FixedSingle
        pnlInput.Controls.Add(txtEmail)
        pnlInput.Controls.Add(lblEmail)
        pnlInput.Controls.Add(txtNoHp)
        pnlInput.Controls.Add(lblNoHp)
        pnlInput.Controls.Add(txtAlamat)
        pnlInput.Controls.Add(lblAlamat)
        pnlInput.Controls.Add(cmbJenisKelamin)
        pnlInput.Controls.Add(lblJenisKelamin)
        pnlInput.Controls.Add(txtNamaPeserta)
        pnlInput.Controls.Add(lblNamaPeserta)
        pnlInput.Controls.Add(txtKodePeserta)
        pnlInput.Controls.Add(lblKodePeserta)
        pnlInput.Dock = DockStyle.Left
        pnlInput.Location = New Point(0, 60)
        pnlInput.Name = "pnlInput"
        pnlInput.Size = New Size(270, 441)
        pnlInput.TabIndex = 1
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(20, 340)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(226, 24)
        txtEmail.TabIndex = 11
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblEmail.Location = New Point(20, 318)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(39, 17)
        lblEmail.TabIndex = 10
        lblEmail.Text = "Email"
        ' 
        ' txtNoHp
        ' 
        txtNoHp.Location = New Point(20, 280)
        txtNoHp.Name = "txtNoHp"
        txtNoHp.Size = New Size(226, 24)
        txtNoHp.TabIndex = 9
        ' 
        ' lblNoHp
        ' 
        lblNoHp.AutoSize = True
        lblNoHp.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblNoHp.Location = New Point(20, 258)
        lblNoHp.Name = "lblNoHp"
        lblNoHp.Size = New Size(49, 17)
        lblNoHp.TabIndex = 8
        lblNoHp.Text = "No. HP"
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(20, 220)
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(226, 24)
        txtAlamat.TabIndex = 7
        ' 
        ' lblAlamat
        ' 
        lblAlamat.AutoSize = True
        lblAlamat.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblAlamat.Location = New Point(20, 198)
        lblAlamat.Name = "lblAlamat"
        lblAlamat.Size = New Size(48, 17)
        lblAlamat.TabIndex = 6
        lblAlamat.Text = "Alamat"
        ' 
        ' cmbJenisKelamin
        ' 
        cmbJenisKelamin.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJenisKelamin.FormattingEnabled = True
        cmbJenisKelamin.Items.AddRange(New Object() {"Laki-laki", "Perempuan"})
        cmbJenisKelamin.Location = New Point(20, 160)
        cmbJenisKelamin.Name = "cmbJenisKelamin"
        cmbJenisKelamin.Size = New Size(226, 25)
        cmbJenisKelamin.TabIndex = 5
        ' 
        ' lblJenisKelamin
        ' 
        lblJenisKelamin.AutoSize = True
        lblJenisKelamin.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblJenisKelamin.Location = New Point(20, 138)
        lblJenisKelamin.Name = "lblJenisKelamin"
        lblJenisKelamin.Size = New Size(86, 17)
        lblJenisKelamin.TabIndex = 4
        lblJenisKelamin.Text = "Jenis Kelamin"
        ' 
        ' txtNamaPeserta
        ' 
        txtNamaPeserta.Location = New Point(20, 100)
        txtNamaPeserta.Name = "txtNamaPeserta"
        txtNamaPeserta.Size = New Size(226, 24)
        txtNamaPeserta.TabIndex = 3
        ' 
        ' lblNamaPeserta
        ' 
        lblNamaPeserta.AutoSize = True
        lblNamaPeserta.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblNamaPeserta.Location = New Point(20, 78)
        lblNamaPeserta.Name = "lblNamaPeserta"
        lblNamaPeserta.Size = New Size(90, 17)
        lblNamaPeserta.TabIndex = 2
        lblNamaPeserta.Text = "Nama Peserta"
        ' 
        ' txtKodePeserta
        ' 
        txtKodePeserta.Location = New Point(20, 40)
        txtKodePeserta.Name = "txtKodePeserta"
        txtKodePeserta.Size = New Size(226, 24)
        txtKodePeserta.TabIndex = 1
        ' 
        ' lblKodePeserta
        ' 
        lblKodePeserta.AutoSize = True
        lblKodePeserta.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblKodePeserta.Location = New Point(20, 18)
        lblKodePeserta.Name = "lblKodePeserta"
        lblKodePeserta.Size = New Size(86, 17)
        lblKodePeserta.TabIndex = 0
        lblKodePeserta.Text = "Kode Peserta"
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        pnlMain.Controls.Add(pnlGrid)
        pnlMain.Controls.Add(pnlToolbar)
        pnlMain.Dock = DockStyle.Fill
        pnlMain.Location = New Point(270, 60)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(674, 441)
        pnlMain.TabIndex = 2
        ' 
        ' pnlGrid
        ' 
        pnlGrid.Controls.Add(dgvPeserta)
        pnlGrid.Dock = DockStyle.Fill
        pnlGrid.Location = New Point(0, 62)
        pnlGrid.Name = "pnlGrid"
        pnlGrid.Padding = New Padding(20, 4, 20, 20)
        pnlGrid.Size = New Size(674, 379)
        pnlGrid.TabIndex = 1
        ' 
        ' dgvPeserta
        ' 
        dgvPeserta.AllowUserToAddRows = False
        dgvPeserta.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        dgvPeserta.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvPeserta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPeserta.BackgroundColor = Color.White
        dgvPeserta.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvPeserta.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvPeserta.ColumnHeadersHeight = 36
        dgvPeserta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(219), CByte(234), CByte(254))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvPeserta.DefaultCellStyle = DataGridViewCellStyle3
        dgvPeserta.Dock = DockStyle.Fill
        dgvPeserta.EnableHeadersVisualStyles = False
        dgvPeserta.GridColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        dgvPeserta.Location = New Point(20, 4)
        dgvPeserta.MultiSelect = False
        dgvPeserta.Name = "dgvPeserta"
        dgvPeserta.ReadOnly = True
        dgvPeserta.RowHeadersVisible = False
        dgvPeserta.RowTemplate.Height = 30
        dgvPeserta.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPeserta.Size = New Size(634, 355)
        dgvPeserta.TabIndex = 0
        ' 
        ' pnlToolbar
        ' 
        pnlToolbar.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        pnlToolbar.Controls.Add(BtnBersih)
        pnlToolbar.Controls.Add(BtnHapus)
        pnlToolbar.Controls.Add(BtnUpdate)
        pnlToolbar.Controls.Add(BtnTambah)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 0)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Size = New Size(674, 62)
        pnlToolbar.TabIndex = 0
        ' 
        ' BtnBersih
        ' 
        BtnBersih.BackColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        BtnBersih.Cursor = Cursors.Hand
        BtnBersih.FlatAppearance.BorderSize = 0
        BtnBersih.FlatStyle = FlatStyle.Flat
        BtnBersih.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        BtnBersih.ForeColor = Color.White
        BtnBersih.Location = New Point(350, 14)
        BtnBersih.Name = "BtnBersih"
        BtnBersih.Size = New Size(100, 34)
        BtnBersih.TabIndex = 3
        BtnBersih.Text = "Bersih"
        BtnBersih.UseVisualStyleBackColor = False
        ' 
        ' BtnHapus
        ' 
        BtnHapus.BackColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        BtnHapus.Cursor = Cursors.Hand
        BtnHapus.FlatAppearance.BorderSize = 0
        BtnHapus.FlatStyle = FlatStyle.Flat
        BtnHapus.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        BtnHapus.ForeColor = Color.White
        BtnHapus.Location = New Point(240, 14)
        BtnHapus.Name = "BtnHapus"
        BtnHapus.Size = New Size(100, 34)
        BtnHapus.TabIndex = 2
        BtnHapus.Text = "Hapus"
        BtnHapus.UseVisualStyleBackColor = False
        ' 
        ' BtnUpdate
        ' 
        BtnUpdate.BackColor = Color.FromArgb(CByte(37), CByte(99), CByte(235))
        BtnUpdate.Cursor = Cursors.Hand
        BtnUpdate.FlatAppearance.BorderSize = 0
        BtnUpdate.FlatStyle = FlatStyle.Flat
        BtnUpdate.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        BtnUpdate.ForeColor = Color.White
        BtnUpdate.Location = New Point(130, 14)
        BtnUpdate.Name = "BtnUpdate"
        BtnUpdate.Size = New Size(100, 34)
        BtnUpdate.TabIndex = 1
        BtnUpdate.Text = "Update"
        BtnUpdate.UseVisualStyleBackColor = False
        ' 
        ' BtnTambah
        ' 
        BtnTambah.BackColor = Color.FromArgb(CByte(16), CByte(185), CByte(129))
        BtnTambah.Cursor = Cursors.Hand
        BtnTambah.FlatAppearance.BorderSize = 0
        BtnTambah.FlatStyle = FlatStyle.Flat
        BtnTambah.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        BtnTambah.ForeColor = Color.White
        BtnTambah.Location = New Point(20, 14)
        BtnTambah.Name = "BtnTambah"
        BtnTambah.Size = New Size(100, 34)
        BtnTambah.TabIndex = 0
        BtnTambah.Text = "Tambah"
        BtnTambah.UseVisualStyleBackColor = False
        ' 
        ' Form3
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(944, 501)
        Controls.Add(pnlMain)
        Controls.Add(pnlInput)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.5F)
        MinimumSize = New Size(860, 480)
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Master Peserta"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlInput.ResumeLayout(False)
        pnlInput.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlGrid.ResumeLayout(False)
        CType(dgvPeserta, ComponentModel.ISupportInitialize).EndInit()
        pnlToolbar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents BtnKeluar As System.Windows.Forms.Button
    Friend WithEvents pnlInput As System.Windows.Forms.Panel
    Friend WithEvents lblKodePeserta As System.Windows.Forms.Label
    Friend WithEvents txtKodePeserta As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaPeserta As System.Windows.Forms.Label
    Friend WithEvents txtNamaPeserta As System.Windows.Forms.TextBox
    Friend WithEvents lblJenisKelamin As System.Windows.Forms.Label
    Friend WithEvents cmbJenisKelamin As System.Windows.Forms.ComboBox
    Friend WithEvents lblAlamat As System.Windows.Forms.Label
    Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
    Friend WithEvents lblNoHp As System.Windows.Forms.Label
    Friend WithEvents txtNoHp As System.Windows.Forms.TextBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents pnlToolbar As System.Windows.Forms.Panel
    Friend WithEvents BtnTambah As System.Windows.Forms.Button
    Friend WithEvents BtnUpdate As System.Windows.Forms.Button
    Friend WithEvents BtnHapus As System.Windows.Forms.Button
    Friend WithEvents BtnBersih As System.Windows.Forms.Button
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents dgvPeserta As System.Windows.Forms.DataGridView
End Class