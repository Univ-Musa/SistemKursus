Imports MySql.Data.MySqlClient

Public Class Form4

    Private selectedId As Integer = 0
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Width = 1200
        Me.Height = 600
        Me.CenterToScreen()

        LoadComboPeserta()
        LoadComboKursus()
        TampilData()
        BersihkanForm()
    End Sub

    Private Sub LoadComboPeserta()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String = "SELECT id_peserta, CONCAT(kode_peserta, ' - ', nama_peserta) AS tampil_peserta FROM peserta ORDER BY nama_peserta ASC"
                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    cmbPeserta.DisplayMember = "tampil_peserta"
                    cmbPeserta.ValueMember = "id_peserta"
                    cmbPeserta.DataSource = dt
                End Using
            Catch ex As Exception
                MessageBox.Show("Gagal memuat daftar peserta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub LoadComboKursus()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String = "SELECT id_kursus, CONCAT(kode_kursus, ' - ', nama_kursus) AS tampil_kursus FROM list_kursus ORDER BY nama_kursus ASC"
                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    cmbKursus.DisplayMember = "tampil_kursus"
                    cmbKursus.ValueMember = "id_kursus"
                    cmbKursus.DataSource = dt
                End Using
            Catch ex As Exception
                MessageBox.Show("Gagal memuat daftar kursus: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub TampilData()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "SELECT d.id_pendaftaran, d.no_pendaftaran, d.id_peserta, p.nama_peserta, " &
                    "d.id_kursus, k.nama_kursus, k.biaya, d.tanggal_daftar, d.status_bayar " &
                    "FROM pendaftaran_kursus d " &
                    "INNER JOIN peserta p ON d.id_peserta = p.id_peserta " &
                    "INNER JOIN list_kursus k ON d.id_kursus = k.id_kursus " &
                    "ORDER BY d.id_pendaftaran ASC"

                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvPendaftaran.DataSource = dt

                    ' Sembunyikan kolom ID relasi (tetap dipakai di belakang layar saat CellClick)
                    dgvPendaftaran.Columns("id_peserta").Visible = False
                    dgvPendaftaran.Columns("id_kursus").Visible = False

                    ' Rapikan judul header
                    dgvPendaftaran.Columns("id_pendaftaran").HeaderText = "ID"
                    dgvPendaftaran.Columns("no_pendaftaran").HeaderText = "No. Daftar"
                    dgvPendaftaran.Columns("nama_peserta").HeaderText = "Nama Peserta"
                    dgvPendaftaran.Columns("nama_kursus").HeaderText = "Nama Kursus"
                    dgvPendaftaran.Columns("biaya").HeaderText = "Biaya"
                    dgvPendaftaran.Columns("tanggal_daftar").HeaderText = "Tanggal Daftar"
                    dgvPendaftaran.Columns("status_bayar").HeaderText = "Status Bayar"

                    ' Atur lebar kolom & format angka/tanggal
                    dgvPendaftaran.Columns("id_pendaftaran").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPendaftaran.Columns("no_pendaftaran").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPendaftaran.Columns("biaya").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPendaftaran.Columns("tanggal_daftar").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPendaftaran.Columns("status_bayar").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells

                    dgvPendaftaran.Columns("biaya").DefaultCellStyle.Format = "N0"
                    dgvPendaftaran.Columns("tanggal_daftar").DefaultCellStyle.Format = "yyyy-MM-dd"
                End Using
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data pendaftaran: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BersihkanForm()
        selectedId = 0
        txtNoDaftar.Clear()
        If cmbPeserta.Items.Count > 0 Then cmbPeserta.SelectedIndex = 0
        If cmbKursus.Items.Count > 0 Then cmbKursus.SelectedIndex = 0
        dtpTanggal.Value = DateTime.Now
        If cmbStatusBayar.Items.Count > 0 Then cmbStatusBayar.SelectedIndex = 0
        dgvPendaftaran.ClearSelection()
        txtNoDaftar.Focus()
    End Sub

    Private Sub dgvPendaftaran_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPendaftaran.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvPendaftaran.Rows(e.RowIndex)
        selectedId = Convert.ToInt32(row.Cells("id_pendaftaran").Value)
        txtNoDaftar.Text = Convert.ToString(row.Cells("no_pendaftaran").Value)
        cmbPeserta.SelectedValue = Convert.ToInt32(row.Cells("id_peserta").Value)
        cmbKursus.SelectedValue = Convert.ToInt32(row.Cells("id_kursus").Value)
        dtpTanggal.Value = Convert.ToDateTime(row.Cells("tanggal_daftar").Value)
        cmbStatusBayar.Text = Convert.ToString(row.Cells("status_bayar").Value)
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If String.IsNullOrWhiteSpace(txtNoDaftar.Text) Then
            MessageBox.Show("Nomor pendaftaran wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbPeserta.SelectedValue Is Nothing OrElse cmbKursus.SelectedValue Is Nothing Then
            MessageBox.Show("Pastikan data peserta dan data kursus sudah tersedia!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "INSERT INTO pendaftaran_kursus (no_pendaftaran, id_peserta, id_kursus, tanggal_daftar, status_bayar) " &
                    "VALUES (@no, @idPeserta, @idKursus, @tgl, @status)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@no", txtNoDaftar.Text.Trim())
                    cmd.Parameters.AddWithValue("@idPeserta", Convert.ToInt32(cmbPeserta.SelectedValue))
                    cmd.Parameters.AddWithValue("@idKursus", Convert.ToInt32(cmbKursus.SelectedValue))
                    cmd.Parameters.AddWithValue("@tgl", dtpTanggal.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@status", cmbStatusBayar.Text)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data pendaftaran berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilData()
                BersihkanForm()
            Catch ex As MySqlException When ex.Number = 1062
                If ex.Message.Contains("unik_peserta_kursus") Then
                    MessageBox.Show("Peserta tersebut sudah terdaftar pada kursus yang sama!", "Duplikat Pendaftaran", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Nomor pendaftaran sudah digunakan! Masukkan nomor lain.", "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal menambah data pendaftaran: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        If selectedId = 0 Then
            MessageBox.Show("Klik dulu baris data pendaftaran di tabel yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtNoDaftar.Text) Then
            MessageBox.Show("Nomor pendaftaran wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "UPDATE pendaftaran_kursus SET no_pendaftaran=@no, id_peserta=@idPeserta, " &
                    "id_kursus=@idKursus, tanggal_daftar=@tgl, status_bayar=@status " &
                    "WHERE id_pendaftaran=@id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@no", txtNoDaftar.Text.Trim())
                    cmd.Parameters.AddWithValue("@idPeserta", Convert.ToInt32(cmbPeserta.SelectedValue))
                    cmd.Parameters.AddWithValue("@idKursus", Convert.ToInt32(cmbKursus.SelectedValue))
                    cmd.Parameters.AddWithValue("@tgl", dtpTanggal.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@status", cmbStatusBayar.Text)
                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data pendaftaran berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilData()
                BersihkanForm()
            Catch ex As MySqlException When ex.Number = 1062
                If ex.Message.Contains("unik_peserta_kursus") Then
                    MessageBox.Show("Peserta tersebut sudah terdaftar pada kursus yang dipilih!", "Duplikat Pendaftaran", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Nomor pendaftaran sudah dipakai data lain!", "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal memperbarui data pendaftaran: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If selectedId = 0 Then
            MessageBox.Show("Klik dulu baris data pendaftaran di tabel yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim tanya As DialogResult = MessageBox.Show(
            "Yakin ingin menghapus pendaftaran '" & txtNoDaftar.Text & "'?",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            Using conn As MySqlConnection = Koneksi.GetConnection()
                Try
                    conn.Open()
                    Dim sql As String = "DELETE FROM pendaftaran_kursus WHERE id_pendaftaran = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", selectedId)
                        cmd.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Data pendaftaran berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    TampilData()
                    BersihkanForm()
                Catch ex As Exception
                    MessageBox.Show("Gagal menghapus data pendaftaran: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End If
    End Sub

    Private Sub BtnBersih_Click(sender As Object, e As EventArgs) Handles BtnBersih.Click
        BersihkanForm()
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Me.Close()
    End Sub

End Class