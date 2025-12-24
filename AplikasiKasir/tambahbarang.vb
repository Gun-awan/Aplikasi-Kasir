Imports System.Data.Odbc

Public Class tambahbarang
    Private Sub tambahbarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs)
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub stockbrg_KeyPress(sender As Object, e As KeyPressEventArgs) Handles stockbrg.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(8) Then
            e.Handled = True
        End If
    End Sub


    Private Sub harga_KeyPress(sender As Object, e As KeyPressEventArgs) Handles harga.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ChrW(8) Then
            e.Handled = True
        End If
    End Sub


    Private Sub namabrg_TextChanged(sender As Object, e As EventArgs) Handles namabrg.TextChanged

    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        Try
            ' Validasi input
            If namabrg.Text = "" Or harga.Text = "" Or stockbrg.Text = "" Then
                MessageBox.Show("Semua data wajib diisi!", "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            BukaKoneksi()

            Dim sql As String = "INSERT INTO barang (nama_barang, harga_barang, stock_barang) VALUES (?,?,?)"
            Dim cmd As New OdbcCommand(sql, Conn)

            cmd.Parameters.AddWithValue("@nama", namabrg.Text)
            cmd.Parameters.AddWithValue("@harga", Val(harga.Text))
            cmd.Parameters.AddWithValue("@stok", Val(stockbrg.Text))

            cmd.ExecuteNonQuery()

            MessageBox.Show("Data barang berhasil disimpan!", "Sukses",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Reset form
            namabrg.Clear()
            harga.Clear()
            stockbrg.Clear()
            namabrg.Focus()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        namabrg.Clear()
        harga.Clear()
        stockbrg.Clear()
        namabrg.Focus()

    End Sub
End Class

