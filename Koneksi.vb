Imports System.Data.SqlClient

Module Koneksi
    Public conn As SqlConnection
    Public cmd As SqlCommand
    Public dr As SqlDataReader

    Public Sub koneksiDatabase()
        Try
            If conn Is Nothing Then
                conn = New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
            End If
        Catch ex As Exception
            MsgBox("Error membuat koneksi: " & ex.Message)
        End Try
    End Sub
End Module
