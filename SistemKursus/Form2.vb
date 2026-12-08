Imports MySql.Data.MySqlClient

Public Class Form2

    Private selectedId As Integer = 0

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Size = New Size(1200, 600)
        Me.CenterToScreen()
        TampilData()
        BersihkanForm()
    End Sub


    Private Sub TampilData()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String = "SELECT id_kursus, kode_kursus, nama_kursus, level_kursus, instruktur, jadwal, biaya FROM list_kursus ORDER BY id_kursus ASC"
                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvKursus.DataSource = dt
                    dgvKursus.Columns("id_kursus").HeaderText = "ID"
                    dgvKursus.Columns("kode_kursus").HeaderText = "Kode"
                    dgvKursus.Columns("nama_kursus").HeaderText = "Nama Kursus"
                    dgvKursus.Columns("level_kursus").HeaderText = "Level"
                    dgvKursus.Columns("instruktur").HeaderText = "Instruktur"
                    dgvKursus.Columns("jadwal").HeaderText = "Jadwal"
                    dgvKursus.Columns("biaya").HeaderText = "Biaya"

                    dgvKursus.Columns("id_kursus").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvKursus.Columns("kode_kursus").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvKursus.Columns("level_kursus").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvKursus.Columns("instruktur").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvKursus.Columns("biaya").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvKursus.Columns("biaya").DefaultCellStyle.Format = "N0"
                End Using
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data kursus: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BersihkanForm()
        selectedId = 0
        txtKodeKursus.Clear()
        txtNamaKursus.Clear()
        If cmbLevel.Items.Count > 0 Then cmbLevel.SelectedIndex = 0
        txtInstruktur.Clear()
        txtJadwal.Clear()
        txtBiaya.Clear()
        dgvKursus.ClearSelection()
        txtKodeKursus.Focus()
    End Sub

    Private Sub dgvKursus_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKursus.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvKursus.Rows(e.RowIndex)
        selectedId = Convert.ToInt32(row.Cells("id_kursus").Value)
        txtKodeKursus.Text = Convert.ToString(row.Cells("kode_kursus").Value)
        txtNamaKursus.Text = Convert.ToString(row.Cells("nama_kursus").Value)
        cmbLevel.Text = Convert.ToString(row.Cells("level_kursus").Value)
        txtInstruktur.Text = Convert.ToString(row.Cells("instruktur").Value)
        txtJadwal.Text = Convert.ToString(row.Cells("jadwal").Value)
        txtBiaya.Text = Convert.ToString(row.Cells("biaya").Value)
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If String.IsNullOrWhiteSpace(txtKodeKursus.Text) OrElse String.IsNullOrWhiteSpace(txtNamaKursus.Text) Then
            MessageBox.Show("Kode kursus dan nama kursus wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim biaya As Integer
        If Not Integer.TryParse(txtBiaya.Text.Trim(), biaya) OrElse biaya < 0 Then
            MessageBox.Show("Biaya harus berupa angka yang valid (contoh: 500000).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "INSERT INTO list_kursus (kode_kursus, nama_kursus, level_kursus, instruktur, jadwal, biaya) " &
                    "VALUES (@kode, @nama, @level, @instruktur, @jadwal, @biaya)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kode", txtKodeKursus.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNamaKursus.Text.Trim())
                    cmd.Parameters.AddWithValue("@level", cmbLevel.Text)
                    cmd.Parameters.AddWithValue("@instruktur", txtInstruktur.Text.Trim())
                    cmd.Parameters.AddWithValue("@jadwal", txtJadwal.Text.Trim())
                    cmd.Parameters.AddWithValue("@biaya", biaya)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data kursus berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilData()
                BersihkanForm()
            Catch ex As MySqlException When ex.Number = 1062
                MessageBox.Show("Kode kursus sudah digunakan! Masukkan kode lain.", "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Gagal menambah data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        If selectedId = 0 Then
            MessageBox.Show("Klik dulu baris data kursus di tabel yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtKodeKursus.Text) OrElse String.IsNullOrWhiteSpace(txtNamaKursus.Text) Then
            MessageBox.Show("Kode kursus dan nama kursus wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim biaya As Integer
        If Not Integer.TryParse(txtBiaya.Text.Trim(), biaya) OrElse biaya < 0 Then
            MessageBox.Show("Biaya harus berupa angka yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "UPDATE list_kursus SET kode_kursus=@kode, nama_kursus=@nama, level_kursus=@level, " &
                    "instruktur=@instruktur, jadwal=@jadwal, biaya=@biaya WHERE id_kursus=@id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kode", txtKodeKursus.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNamaKursus.Text.Trim())
                    cmd.Parameters.AddWithValue("@level", cmbLevel.Text)
                    cmd.Parameters.AddWithValue("@instruktur", txtInstruktur.Text.Trim())
                    cmd.Parameters.AddWithValue("@jadwal", txtJadwal.Text.Trim())
                    cmd.Parameters.AddWithValue("@biaya", biaya)
                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data kursus berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilData()
                BersihkanForm()
            Catch ex As MySqlException When ex.Number = 1062
                MessageBox.Show("Kode kursus sudah dipakai data lain!", "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Gagal memperbarui data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If selectedId = 0 Then
            MessageBox.Show("Klik dulu baris data kursus di tabel yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim tanya As DialogResult = MessageBox.Show(
            "Yakin ingin menghapus kursus '" & txtNamaKursus.Text & "'?",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            Using conn As MySqlConnection = Koneksi.GetConnection()
                Try
                    conn.Open()
                    Dim sql As String = "DELETE FROM list_kursus WHERE id_kursus = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", selectedId)
                        cmd.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Data kursus berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    TampilData()
                    BersihkanForm()
                Catch ex As MySqlException When ex.Number = 1451
                    MessageBox.Show("Kursus tidak bisa dihapus karena masih dipakai di data pendaftaran (Foreign Key).", "Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As Exception
                    MessageBox.Show("Gagal menghapus data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End If
    End Sub

End Class