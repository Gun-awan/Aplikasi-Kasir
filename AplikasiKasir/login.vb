Imports System.Data.Odbc

Public Class login
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Call BukaKoneksi()

        Dim cmd As OdbcCommand
        Dim rd As OdbcDataReader
        Dim sql As String

        sql = "SELECT shortname, kode FROM users WHERE username=? AND password=?"
        cmd = New OdbcCommand(sql, Conn)
        cmd.Parameters.AddWithValue("?", username.Text)
        cmd.Parameters.AddWithValue("?", password.Text)

        rd = cmd.ExecuteReader()

        If rd.Read() Then
            petugas = rd("shortname").ToString()
            KodeUser = rd("kode").ToString()

            MessageBox.Show("Login berhasil")

            If KodeUser.Trim() = "1" Then
                Dashboard.Show()
            ElseIf KodeUser.Trim() = "2025" Then
                Kasir.Show()


            End If

            Me.Hide()
        Else
            MessageBox.Show("Username atau Password salah")

            password.Clear()
            username.Clear()
            kode.Clear()
            username.Focus()
        End If
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Daftar.Show()
    End Sub

End Class