Public Class Form1
    Private Sub BtnPeserta_Click(sender As Object, e As EventArgs) Handles BtnPeserta.Click
        Me.Hide()
        Dim frm As New Form3()
        frm.ShowDialog()
        Me.Show()
    End Sub

    Private Sub BtnTesKoneksi_Click(sender As Object, e As EventArgs) Handles BtnTesKoneksi.Click
        Koneksi.TestConnection()
    End Sub

    Private Sub BtnKursus_Click(sender As Object, e As EventArgs) Handles BtnKursus.Click
        Me.Hide()
        Dim frm As New Form2()
        frm.ShowDialog()
        Me.Show()
    End Sub

    Private Sub BtnPendaftaran_Click(sender As Object, e As EventArgs) Handles BtnPendaftaran.Click
        Me.Hide()
        Dim frm As New Form4()
        frm.ShowDialog()
        Me.Show()
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Application.Exit()
    End Sub
End Class
