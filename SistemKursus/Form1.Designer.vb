<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        pnlHeader = New Panel()
        lblSubjudul = New Label()
        lblJudul = New Label()
        BtnKursus = New Button()
        BtnPeserta = New Button()
        BtnPendaftaran = New Button()
        BtnTesKoneksi = New Button()
        BtnKeluar = New Button()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        pnlHeader.Controls.Add(lblSubjudul)
        pnlHeader.Controls.Add(lblJudul)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(664, 85)
        pnlHeader.TabIndex = 0
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblSubjudul.Location = New Point(30, 48)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(239, 15)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Kelola data kursus, peserta, dan pendaftaran"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(28, 18)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(353, 25)
        lblJudul.TabIndex = 0
        lblJudul.Text = "SISTEM PENGELOLAAN DATA KURSUS"
        ' 
        ' BtnKursus
        ' 
        BtnKursus.BackColor = Color.White
        BtnKursus.Cursor = Cursors.Hand
        BtnKursus.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        BtnKursus.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        BtnKursus.FlatStyle = FlatStyle.Flat
        BtnKursus.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        BtnKursus.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        BtnKursus.Location = New Point(52, 115)
        BtnKursus.Name = "BtnKursus"
        BtnKursus.Size = New Size(264, 72)
        BtnKursus.TabIndex = 1
        BtnKursus.Text = "Data Kursus"
        BtnKursus.UseVisualStyleBackColor = False
        ' 
        ' BtnPeserta
        ' 
        BtnPeserta.BackColor = Color.White
        BtnPeserta.Cursor = Cursors.Hand
        BtnPeserta.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        BtnPeserta.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        BtnPeserta.FlatStyle = FlatStyle.Flat
        BtnPeserta.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        BtnPeserta.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        BtnPeserta.Location = New Point(348, 115)
        BtnPeserta.Name = "BtnPeserta"
        BtnPeserta.Size = New Size(264, 72)
        BtnPeserta.TabIndex = 2
        BtnPeserta.Text = "Data Peserta"
        BtnPeserta.UseVisualStyleBackColor = False
        ' 
        ' BtnPendaftaran
        ' 
        BtnPendaftaran.BackColor = Color.White
        BtnPendaftaran.Cursor = Cursors.Hand
        BtnPendaftaran.FlatAppearance.BorderColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        BtnPendaftaran.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        BtnPendaftaran.FlatStyle = FlatStyle.Flat
        BtnPendaftaran.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        BtnPendaftaran.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        BtnPendaftaran.Location = New Point(52, 207)
        BtnPendaftaran.Name = "BtnPendaftaran"
        BtnPendaftaran.Size = New Size(264, 72)
        BtnPendaftaran.TabIndex = 3
        BtnPendaftaran.Text = "Data Pendaftaran"
        BtnPendaftaran.UseVisualStyleBackColor = False
        ' 
        ' BtnTesKoneksi
        ' 
        BtnTesKoneksi.BackColor = Color.FromArgb(CByte(239), CByte(246), CByte(255))
        BtnTesKoneksi.Cursor = Cursors.Hand
        BtnTesKoneksi.FlatAppearance.BorderColor = Color.FromArgb(CByte(147), CByte(197), CByte(253))
        BtnTesKoneksi.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(219), CByte(234), CByte(254))
        BtnTesKoneksi.FlatStyle = FlatStyle.Flat
        BtnTesKoneksi.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        BtnTesKoneksi.ForeColor = Color.FromArgb(CByte(37), CByte(99), CByte(235))
        BtnTesKoneksi.Location = New Point(348, 207)
        BtnTesKoneksi.Name = "BtnTesKoneksi"
        BtnTesKoneksi.Size = New Size(264, 72)
        BtnTesKoneksi.TabIndex = 4
        BtnTesKoneksi.Text = "Tes Koneksi"
        BtnTesKoneksi.UseVisualStyleBackColor = False
        ' 
        ' BtnKeluar
        ' 
        BtnKeluar.BackColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        BtnKeluar.Cursor = Cursors.Hand
        BtnKeluar.FlatAppearance.BorderSize = 0
        BtnKeluar.FlatStyle = FlatStyle.Flat
        BtnKeluar.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        BtnKeluar.ForeColor = Color.White
        BtnKeluar.Location = New Point(492, 312)
        BtnKeluar.Name = "BtnKeluar"
        BtnKeluar.Size = New Size(120, 36)
        BtnKeluar.TabIndex = 6
        BtnKeluar.Text = "Keluar"
        BtnKeluar.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(664, 381)
        Controls.Add(BtnKeluar)
        Controls.Add(BtnTesKoneksi)
        Controls.Add(BtnPendaftaran)
        Controls.Add(BtnPeserta)
        Controls.Add(BtnKursus)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.5F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Sistem Pengelolaan Data Kursus"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents BtnKursus As System.Windows.Forms.Button
    Friend WithEvents BtnPeserta As System.Windows.Forms.Button
    Friend WithEvents BtnPendaftaran As System.Windows.Forms.Button
    Friend WithEvents BtnTesKoneksi As System.Windows.Forms.Button
    Friend WithEvents BtnKeluar As System.Windows.Forms.Button
End Class