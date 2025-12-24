Imports System.Data.Odbc

Module Koneksidb
    Public Conn As OdbcConnection

    Public Sub BukaKoneksi()
        If Conn Is Nothing Then
            Conn = New OdbcConnection("DSN=db_kasir")
        End If

        If Conn.State = ConnectionState.Closed Then
            Conn.Open()
        End If
    End Sub
End Module
