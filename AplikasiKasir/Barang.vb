Imports System.Data.Odbc

Public Class Barang
    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label2_Click_1(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        tambahbarang.Show()
    End Sub

    Sub TampilData()
        Call BukaKoneksi()

        Dim da As OdbcDataAdapter
        Dim ds As DataSet
        Dim sql As String

        sql = "SELECT nama_barang, harga_barang, stock_barang FROM barang"
        da = New OdbcDataAdapter(sql, Conn)
        ds = New DataSet
        da.Fill(ds, "barang")

        dgvBarang.DataSource = ds.Tables("barang")

        ' Ubah Judul Kolom
        dgvBarang.Columns(0).HeaderText = "Nama Barang"
        dgvBarang.Columns(1).HeaderText = "Harga"
        dgvBarang.Columns(2).HeaderText = "Stok"
        dgvBarang.Columns(0).Width = 150
        dgvBarang.Columns(1).Width = 100
        dgvBarang.Columns(2).Width = 80
        dgvBarang.Columns(1).DefaultCellStyle.Format = "N0"



    End Sub

    Private Sub refresh_Click(sender As Object, e As EventArgs) Handles refresh.Click
        Call TampilData()
    End Sub

    Private Sub dgvBarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBarang.CellContentClick

    End Sub
End Class