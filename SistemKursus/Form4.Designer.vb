<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form4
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
        cmbStatusBayar = New ComboBox()
        lblStatusBayar = New Label()
        dtpTanggal = New DateTimePicker()
        lblTanggal = New Label()
        cmbKursus = New ComboBox()
        lblKursus = New Label()
        cmbPeserta = New ComboBox()
        lblPeserta = New Label()
        txtNoDaftar = New TextBox()
        lblNoDaftar = New Label()
        pnlMain = New Panel()
        pnlGrid = New Panel()
        dgvPendaftaran = New DataGridView()
        pnlToolbar = New Panel()
        BtnBersih = New Button()
        BtnHapus = New Button()
        BtnUpdate = New Button()
        BtnTambah = New Button()
        pnlHeader.SuspendLayout()
        pnlInput.SuspendLayout()
        pnlMain.SuspendLayout()
        pnlGrid.SuspendLayout()
        CType(dgvPendaftaran, ComponentModel.ISupportInitialize).BeginInit()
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
        BtnKeluar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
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
        lblJudul.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(20, 18)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(272, 25)
        lblJudul.TabIndex = 0
        lblJudul.Text = "DATA PENDAFTARAN KURSUS"
        ' 
        ' pnlInput
        ' 
        pnlInput.BackColor = Color.White
        pnlInput.BorderStyle = BorderStyle.FixedSingle
        pnlInput.Controls.Add(cmbStatusBayar)
        pnlInput.Controls.Add(lblStatusBayar)
        pnlInput.Controls.Add(dtpTanggal)
        pnlInput.Controls.Add(lblTanggal)
        pnlInput.Controls.Add(cmbKursus)
        pnlInput.Controls.Add(lblKursus)
        pnlInput.Controls.Add(cmbPeserta)
        pnlInput.Controls.Add(lblPeserta)
        pnlInput.Controls.Add(txtNoDaftar)
        pnlInput.Controls.Add(lblNoDaftar)
        pnlInput.Dock = DockStyle.Left
        pnlInput.Location = New Point(0, 60)
        pnlInput.Name = "pnlInput"
        pnlInput.Size = New Size(270, 441)
        pnlInput.TabIndex = 1
        ' 
        ' cmbStatusBayar
        ' 
        cmbStatusBayar.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusBayar.FormattingEnabled = True
        cmbStatusBayar.Items.AddRange(New Object() {"Belum Lunas", "Lunas"})
        cmbStatusBayar.Location = New Point(20, 280)
        cmbStatusBayar.Name = "cmbStatusBayar"
        cmbStatusBayar.Size = New Size(226, 25)
        cmbStatusBayar.TabIndex = 9
        ' 
        ' lblStatusBayar
        ' 
        lblStatusBayar.AutoSize = True
        lblStatusBayar.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblStatusBayar.Location = New Point(20, 258)
        lblStatusBayar.Name = "lblStatusBayar"
        lblStatusBayar.Size = New Size(79, 17)
        lblStatusBayar.TabIndex = 8
        lblStatusBayar.Text = "Status Bayar"
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.CustomFormat = "yyyy-MM-dd"
        dtpTanggal.Format = DateTimePickerFormat.Custom
        dtpTanggal.Location = New Point(20, 220)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(226, 24)
        dtpTanggal.TabIndex = 7
        ' 
        ' lblTanggal
        ' 
        lblTanggal.AutoSize = True
        lblTanggal.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblTanggal.Location = New Point(20, 198)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(94, 17)
        lblTanggal.TabIndex = 6
        lblTanggal.Text = "Tanggal Daftar"
        ' 
        ' cmbKursus
        ' 
        cmbKursus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKursus.FormattingEnabled = True
        cmbKursus.Location = New Point(20, 160)
        cmbKursus.Name = "cmbKursus"
        cmbKursus.Size = New Size(226, 25)
        cmbKursus.TabIndex = 5
        ' 
        ' lblKursus
        ' 
        lblKursus.AutoSize = True
        lblKursus.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblKursus.Location = New Point(20, 138)
        lblKursus.Name = "lblKursus"
        lblKursus.Size = New Size(47, 17)
        lblKursus.TabIndex = 4
        lblKursus.Text = "Kursus"
        ' 
        ' cmbPeserta
        ' 
        cmbPeserta.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeserta.FormattingEnabled = True
        cmbPeserta.Location = New Point(20, 100)
        cmbPeserta.Name = "cmbPeserta"
        cmbPeserta.Size = New Size(226, 25)
        cmbPeserta.TabIndex = 3
        ' 
        ' lblPeserta
        ' 
        lblPeserta.AutoSize = True
        lblPeserta.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblPeserta.Location = New Point(20, 78)
        lblPeserta.Name = "lblPeserta"
        lblPeserta.Size = New Size(51, 17)
        lblPeserta.TabIndex = 2
        lblPeserta.Text = "Peserta"
        ' 
        ' txtNoDaftar
        ' 
        txtNoDaftar.Location = New Point(20, 40)
        txtNoDaftar.Name = "txtNoDaftar"
        txtNoDaftar.Size = New Size(226, 24)
        txtNoDaftar.TabIndex = 1
        ' 
        ' lblNoDaftar
        ' 
        lblNoDaftar.AutoSize = True
        lblNoDaftar.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblNoDaftar.Location = New Point(20, 18)
        lblNoDaftar.Name = "lblNoDaftar"
        lblNoDaftar.Size = New Size(103, 17)
        lblNoDaftar.TabIndex = 0
        lblNoDaftar.Text = "No. Pendaftaran"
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
        pnlGrid.Controls.Add(dgvPendaftaran)
        pnlGrid.Dock = DockStyle.Fill
        pnlGrid.Location = New Point(0, 62)
        pnlGrid.Name = "pnlGrid"
        pnlGrid.Padding = New Padding(20, 4, 20, 20)
        pnlGrid.Size = New Size(674, 379)
        pnlGrid.TabIndex = 1
        ' 
        ' dgvPendaftaran
        ' 
        dgvPendaftaran.AllowUserToAddRows = False
        dgvPendaftaran.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        dgvPendaftaran.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvPendaftaran.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPendaftaran.BackgroundColor = Color.White
        dgvPendaftaran.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvPendaftaran.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvPendaftaran.ColumnHeadersHeight = 36
        dgvPendaftaran.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(219), CByte(234), CByte(254))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvPendaftaran.DefaultCellStyle = DataGridViewCellStyle3
        dgvPendaftaran.Dock = DockStyle.Fill
        dgvPendaftaran.EnableHeadersVisualStyles = False
        dgvPendaftaran.GridColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        dgvPendaftaran.Location = New Point(20, 4)
        dgvPendaftaran.MultiSelect = False
        dgvPendaftaran.Name = "dgvPendaftaran"
        dgvPendaftaran.ReadOnly = True
        dgvPendaftaran.RowHeadersVisible = False
        dgvPendaftaran.RowTemplate.Height = 30
        dgvPendaftaran.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPendaftaran.Size = New Size(634, 355)
        dgvPendaftaran.TabIndex = 0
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
        BtnBersih.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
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
        BtnHapus.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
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
        BtnUpdate.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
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
        BtnTambah.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        BtnTambah.ForeColor = Color.White
        BtnTambah.Location = New Point(20, 14)
        BtnTambah.Name = "BtnTambah"
        BtnTambah.Size = New Size(100, 34)
        BtnTambah.TabIndex = 0
        BtnTambah.Text = "Tambah"
        BtnTambah.UseVisualStyleBackColor = False
        ' 
        ' Form4
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(944, 501)
        Controls.Add(pnlMain)
        Controls.Add(pnlInput)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.5F)
        MinimumSize = New Size(860, 480)
        Name = "Form4"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Pendaftaran Kursus"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlInput.ResumeLayout(False)
        pnlInput.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlGrid.ResumeLayout(False)
        CType(dgvPendaftaran, ComponentModel.ISupportInitialize).EndInit()
        pnlToolbar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents BtnKeluar As System.Windows.Forms.Button
    Friend WithEvents pnlInput As System.Windows.Forms.Panel
    Friend WithEvents lblNoDaftar As System.Windows.Forms.Label
    Friend WithEvents txtNoDaftar As System.Windows.Forms.TextBox
    Friend WithEvents lblPeserta As System.Windows.Forms.Label
    Friend WithEvents cmbPeserta As System.Windows.Forms.ComboBox
    Friend WithEvents lblKursus As System.Windows.Forms.Label
    Friend WithEvents cmbKursus As System.Windows.Forms.ComboBox
    Friend WithEvents lblTanggal As System.Windows.Forms.Label
    Friend WithEvents dtpTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblStatusBayar As System.Windows.Forms.Label
    Friend WithEvents cmbStatusBayar As System.Windows.Forms.ComboBox
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents pnlToolbar As System.Windows.Forms.Panel
    Friend WithEvents BtnTambah As System.Windows.Forms.Button
    Friend WithEvents BtnUpdate As System.Windows.Forms.Button
    Friend WithEvents BtnHapus As System.Windows.Forms.Button
    Friend WithEvents BtnBersih As System.Windows.Forms.Button
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents dgvPendaftaran As System.Windows.Forms.DataGridView
End Class