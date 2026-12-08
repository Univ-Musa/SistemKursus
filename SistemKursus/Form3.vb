Imports MySql.Data.MySqlClient

Public Class Form3

    Private selectedId As Integer = 0

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Width = 1200
        Me.Height = 600
        Me.CenterToScreen()

        TampilData()
        BersihkanForm()
    End Sub

    Private Sub TampilData()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String = "SELECT id_peserta, kode_peserta, nama_peserta, jenis_kelamin, alamat, no_hp, email FROM peserta ORDER BY id_peserta ASC"
                Using adapter As New MySqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvPeserta.DataSource = dt
                    dgvPeserta.Columns("id_peserta").HeaderText = "ID"
                    dgvPeserta.Columns("kode_peserta").HeaderText = "Kode"
                    dgvPeserta.Columns("nama_peserta").HeaderText = "Nama Peserta"
                    dgvPeserta.Columns("jenis_kelamin").HeaderText = "Jenis Kelamin"
                    dgvPeserta.Columns("alamat").HeaderText = "Alamat"
                    dgvPeserta.Columns("no_hp").HeaderText = "No. HP"
                    dgvPeserta.Columns("email").HeaderText = "Email"
                    dgvPeserta.Columns("id_peserta").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPeserta.Columns("kode_peserta").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPeserta.Columns("jenis_kelamin").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    dgvPeserta.Columns("no_hp").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                End Using
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data peserta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BersihkanForm()
        selectedId = 0
        txtKodePeserta.Clear()
        txtNamaPeserta.Clear()
        If cmbJenisKelamin.Items.Count > 0 Then cmbJenisKelamin.SelectedIndex = 0
        txtAlamat.Clear()
        txtNoHp.Clear()
        txtEmail.Clear()
        dgvPeserta.ClearSelection()
        txtKodePeserta.Focus()
    End Sub

    Private Sub dgvPeserta_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPeserta.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvPeserta.Rows(e.RowIndex)
        selectedId = Convert.ToInt32(row.Cells("id_peserta").Value)
        txtKodePeserta.Text = Convert.ToString(row.Cells("kode_peserta").Value)
        txtNamaPeserta.Text = Convert.ToString(row.Cells("nama_peserta").Value)
        cmbJenisKelamin.Text = Convert.ToString(row.Cells("jenis_kelamin").Value)
        txtAlamat.Text = Convert.ToString(row.Cells("alamat").Value)
        txtNoHp.Text = Convert.ToString(row.Cells("no_hp").Value)
        txtEmail.Text = Convert.ToString(row.Cells("email").Value)
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If String.IsNullOrWhiteSpace(txtKodePeserta.Text) OrElse String.IsNullOrWhiteSpace(txtNamaPeserta.Text) Then
            MessageBox.Show("Kode peserta dan nama peserta wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "INSERT INTO peserta (kode_peserta, nama_peserta, jenis_kelamin, alamat, no_hp, email) " &
                    "VALUES (@kode, @nama, @jk, @alamat, @hp, @email)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kode", txtKodePeserta.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNamaPeserta.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", cmbJenisKelamin.Text)
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim())
                    cmd.Parameters.AddWithValue("@hp", txtNoHp.Text.Trim())
                    cmd.Parameters.AddWithValue("@email", If(String.IsNullOrWhiteSpace(txtEmail.Text), CObj(DBNull.Value), txtEmail.Text.Trim()))
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data peserta berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilData()
                BersihkanForm()
            Catch ex As MySqlException When ex.Number = 1062
                MessageBox.Show("Kode peserta atau email sudah terdaftar! Gunakan data yang berbeda.", "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Gagal menambah data peserta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        If selectedId = 0 Then
            MessageBox.Show("Klik dulu baris data peserta di tabel yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtKodePeserta.Text) OrElse String.IsNullOrWhiteSpace(txtNamaPeserta.Text) Then
            MessageBox.Show("Kode peserta dan nama peserta wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            Try
                conn.Open()
                Dim sql As String =
                    "UPDATE peserta SET kode_peserta=@kode, nama_peserta=@nama, jenis_kelamin=@jk, " &
                    "alamat=@alamat, no_hp=@hp, email=@email WHERE id_peserta=@id"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kode", txtKodePeserta.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNamaPeserta.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", cmbJenisKelamin.Text)
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim())
                    cmd.Parameters.AddWithValue("@hp", txtNoHp.Text.Trim())
                    cmd.Parameters.AddWithValue("@email", If(String.IsNullOrWhiteSpace(txtEmail.Text), CObj(DBNull.Value), txtEmail.Text.Trim()))
                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data peserta berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TampilData()
                BersihkanForm()
            Catch ex As MySqlException When ex.Number = 1062
                MessageBox.Show("Kode peserta atau email sudah dipakai peserta lain!", "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Gagal memperbarui data peserta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If selectedId = 0 Then
            MessageBox.Show("Klik dulu baris data peserta di tabel yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim tanya As DialogResult = MessageBox.Show(
            "Yakin ingin menghapus peserta '" & txtNamaPeserta.Text & "'?",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            Using conn As MySqlConnection = Koneksi.GetConnection()
                Try
                    conn.Open()
                    Dim sql As String = "DELETE FROM peserta WHERE id_peserta = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", selectedId)
                        cmd.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Data peserta berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    TampilData()
                    BersihkanForm()
                Catch ex As MySqlException When ex.Number = 1451
                    MessageBox.Show("Peserta tidak bisa dihapus karena masih tercatat di data pendaftaran (Foreign Key).", "Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As Exception
                    MessageBox.Show("Gagal menghapus data peserta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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