<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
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
        txtBiaya = New TextBox()
        lblBiaya = New Label()
        txtJadwal = New TextBox()
        lblJadwal = New Label()
        txtInstruktur = New TextBox()
        lblInstruktur = New Label()
        cmbLevel = New ComboBox()
        lblLevel = New Label()
        txtNamaKursus = New TextBox()
        lblNamaKursus = New Label()
        txtKodeKursus = New TextBox()
        lblKodeKursus = New Label()
        pnlMain = New Panel()
        pnlGrid = New Panel()
        dgvKursus = New DataGridView()
        pnlToolbar = New Panel()
        BtnBersih = New Button()
        BtnHapus = New Button()
        BtnUpdate = New Button()
        BtnTambah = New Button()
        pnlHeader.SuspendLayout()
        pnlInput.SuspendLayout()
        pnlMain.SuspendLayout()
        pnlGrid.SuspendLayout()
        CType(dgvKursus, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlHeader.Size = New Size(984, 60)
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
        BtnKeluar.Location = New Point(869, 14)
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
        lblJudul.Size = New Size(213, 25)
        lblJudul.TabIndex = 0
        lblJudul.Text = "DATA MASTER KURSUS"
        ' 
        ' pnlInput
        ' 
        pnlInput.BackColor = Color.White
        pnlInput.BorderStyle = BorderStyle.FixedSingle
        pnlInput.Controls.Add(txtBiaya)
        pnlInput.Controls.Add(lblBiaya)
        pnlInput.Controls.Add(txtJadwal)
        pnlInput.Controls.Add(lblJadwal)
        pnlInput.Controls.Add(txtInstruktur)
        pnlInput.Controls.Add(lblInstruktur)
        pnlInput.Controls.Add(cmbLevel)
        pnlInput.Controls.Add(lblLevel)
        pnlInput.Controls.Add(txtNamaKursus)
        pnlInput.Controls.Add(lblNamaKursus)
        pnlInput.Controls.Add(txtKodeKursus)
        pnlInput.Controls.Add(lblKodeKursus)
        pnlInput.Dock = DockStyle.Left
        pnlInput.Location = New Point(0, 60)
        pnlInput.Name = "pnlInput"
        pnlInput.Size = New Size(270, 401)
        pnlInput.TabIndex = 1
        ' 
        ' txtBiaya
        ' 
        txtBiaya.Location = New Point(20, 340)
        txtBiaya.Name = "txtBiaya"
        txtBiaya.Size = New Size(226, 24)
        txtBiaya.TabIndex = 11
        ' 
        ' lblBiaya
        ' 
        lblBiaya.AutoSize = True
        lblBiaya.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblBiaya.Location = New Point(20, 318)
        lblBiaya.Name = "lblBiaya"
        lblBiaya.Size = New Size(66, 17)
        lblBiaya.TabIndex = 10
        lblBiaya.Text = "Biaya (Rp)"
        ' 
        ' txtJadwal
        ' 
        txtJadwal.Location = New Point(20, 280)
        txtJadwal.Name = "txtJadwal"
        txtJadwal.Size = New Size(226, 24)
        txtJadwal.TabIndex = 9
        ' 
        ' lblJadwal
        ' 
        lblJadwal.AutoSize = True
        lblJadwal.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblJadwal.Location = New Point(20, 258)
        lblJadwal.Name = "lblJadwal"
        lblJadwal.Size = New Size(47, 17)
        lblJadwal.TabIndex = 8
        lblJadwal.Text = "Jadwal"
        ' 
        ' txtInstruktur
        ' 
        txtInstruktur.Location = New Point(20, 220)
        txtInstruktur.Name = "txtInstruktur"
        txtInstruktur.Size = New Size(226, 24)
        txtInstruktur.TabIndex = 7
        ' 
        ' lblInstruktur
        ' 
        lblInstruktur.AutoSize = True
        lblInstruktur.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblInstruktur.Location = New Point(20, 198)
        lblInstruktur.Name = "lblInstruktur"
        lblInstruktur.Size = New Size(62, 17)
        lblInstruktur.TabIndex = 6
        lblInstruktur.Text = "Instruktur"
        ' 
        ' cmbLevel
        ' 
        cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLevel.FormattingEnabled = True
        cmbLevel.Items.AddRange(New Object() {"Pemula", "Menengah", "Lanjutan"})
        cmbLevel.Location = New Point(20, 160)
        cmbLevel.Name = "cmbLevel"
        cmbLevel.Size = New Size(226, 25)
        cmbLevel.TabIndex = 5
        ' 
        ' lblLevel
        ' 
        lblLevel.AutoSize = True
        lblLevel.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblLevel.Location = New Point(20, 138)
        lblLevel.Name = "lblLevel"
        lblLevel.Size = New Size(80, 17)
        lblLevel.TabIndex = 4
        lblLevel.Text = "Level Kursus"
        ' 
        ' txtNamaKursus
        ' 
        txtNamaKursus.Location = New Point(20, 100)
        txtNamaKursus.Name = "txtNamaKursus"
        txtNamaKursus.Size = New Size(226, 24)
        txtNamaKursus.TabIndex = 3
        ' 
        ' lblNamaKursus
        ' 
        lblNamaKursus.AutoSize = True
        lblNamaKursus.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblNamaKursus.Location = New Point(20, 78)
        lblNamaKursus.Name = "lblNamaKursus"
        lblNamaKursus.Size = New Size(86, 17)
        lblNamaKursus.TabIndex = 2
        lblNamaKursus.Text = "Nama Kursus"
        ' 
        ' txtKodeKursus
        ' 
        txtKodeKursus.Location = New Point(20, 40)
        txtKodeKursus.Name = "txtKodeKursus"
        txtKodeKursus.Size = New Size(226, 24)
        txtKodeKursus.TabIndex = 1
        ' 
        ' lblKodeKursus
        ' 
        lblKodeKursus.AutoSize = True
        lblKodeKursus.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblKodeKursus.Location = New Point(20, 18)
        lblKodeKursus.Name = "lblKodeKursus"
        lblKodeKursus.Size = New Size(82, 17)
        lblKodeKursus.TabIndex = 0
        lblKodeKursus.Text = "Kode Kursus"
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        pnlMain.Controls.Add(pnlGrid)
        pnlMain.Controls.Add(pnlToolbar)
        pnlMain.Dock = DockStyle.Fill
        pnlMain.Location = New Point(270, 60)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(714, 401)
        pnlMain.TabIndex = 2
        ' 
        ' pnlGrid
        ' 
        pnlGrid.Controls.Add(dgvKursus)
        pnlGrid.Dock = DockStyle.Fill
        pnlGrid.Location = New Point(0, 62)
        pnlGrid.Name = "pnlGrid"
        pnlGrid.Padding = New Padding(20, 4, 20, 20)
        pnlGrid.Size = New Size(714, 339)
        pnlGrid.TabIndex = 1
        ' 
        ' dgvKursus
        ' 
        dgvKursus.AllowUserToAddRows = False
        dgvKursus.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        dgvKursus.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvKursus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvKursus.BackgroundColor = Color.White
        dgvKursus.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvKursus.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvKursus.ColumnHeadersHeight = 36
        dgvKursus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(219), CByte(234), CByte(254))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvKursus.DefaultCellStyle = DataGridViewCellStyle3
        dgvKursus.Dock = DockStyle.Fill
        dgvKursus.EnableHeadersVisualStyles = False
        dgvKursus.GridColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        dgvKursus.Location = New Point(20, 4)
        dgvKursus.MultiSelect = False
        dgvKursus.Name = "dgvKursus"
        dgvKursus.ReadOnly = True
        dgvKursus.RowHeadersVisible = False
        dgvKursus.RowTemplate.Height = 30
        dgvKursus.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKursus.Size = New Size(674, 315)
        dgvKursus.TabIndex = 0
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
        pnlToolbar.Size = New Size(714, 62)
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
        ' Form2
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(984, 461)
        Controls.Add(pnlMain)
        Controls.Add(pnlInput)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.5F)
        MaximumSize = New Size(1000, 500)
        MinimumSize = New Size(860, 480)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Data Master Kursus"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlInput.ResumeLayout(False)
        pnlInput.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlGrid.ResumeLayout(False)
        CType(dgvKursus, ComponentModel.ISupportInitialize).EndInit()
        pnlToolbar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents BtnKeluar As System.Windows.Forms.Button
    Friend WithEvents pnlInput As System.Windows.Forms.Panel
    Friend WithEvents lblKodeKursus As System.Windows.Forms.Label
    Friend WithEvents txtKodeKursus As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaKursus As System.Windows.Forms.Label
    Friend WithEvents txtNamaKursus As System.Windows.Forms.TextBox
    Friend WithEvents lblLevel As System.Windows.Forms.Label
    Friend WithEvents cmbLevel As System.Windows.Forms.ComboBox
    Friend WithEvents lblInstruktur As System.Windows.Forms.Label
    Friend WithEvents txtInstruktur As System.Windows.Forms.TextBox
    Friend WithEvents lblJadwal As System.Windows.Forms.Label
    Friend WithEvents txtJadwal As System.Windows.Forms.TextBox
    Friend WithEvents lblBiaya As System.Windows.Forms.Label
    Friend WithEvents txtBiaya As System.Windows.Forms.TextBox
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents pnlToolbar As System.Windows.Forms.Panel
    Friend WithEvents BtnTambah As System.Windows.Forms.Button
    Friend WithEvents BtnUpdate As System.Windows.Forms.Button
    Friend WithEvents BtnHapus As System.Windows.Forms.Button
    Friend WithEvents BtnBersih As System.Windows.Forms.Button
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents dgvKursus As System.Windows.Forms.DataGridView
End Class