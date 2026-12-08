Imports System.Configuration
Imports MySql.Data.MySqlClient

Module Koneksi
    Public Function GetConnection() As MySqlConnection
        Dim connStr As String = ConfigurationManager.ConnectionStrings("DbKursusConn").ConnectionString
        Return New MySqlConnection(connStr)
    End Function

    Public Sub TestConnection()
        Using conn As MySqlConnection = GetConnection()
            Try
                conn.Open()
                MessageBox.Show("Koneksi ke database db_kursus berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Koneksi gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Module