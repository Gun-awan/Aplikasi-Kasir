Imports System.Data.Odbc

Public Class Daftar
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Daftar_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btndaftar_Click(sender As Object, e As EventArgs) Handles btndaftar.Click
        Try
            ' Validasi input
            If shortname.Text = "" Or username.Text = "" Or password.Text = "" Or kode.Text = "" Then
                MessageBox.Show("Semua data wajib diisi!", "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            BukaKoneksi()

            Dim sql As String = "INSERT INTO users (shortname, username, password, kode) VALUES (?,?,?,?)"
            Dim cmd As New OdbcCommand(sql, Conn)

            cmd.Parameters.AddWithValue("@shortname", shortname.Text)
            cmd.Parameters.AddWithValue("@username", username.Text)
            cmd.Parameters.AddWithValue("@password", password.Text)
            cmd.Parameters.AddWithValue("@kode", kode.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Daftar berhasil!", "Sukses",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Reset form
            shortname.Clear()
            username.Clear()
            password.Clear()
            kode.Clear()
            shortname.Focus()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class