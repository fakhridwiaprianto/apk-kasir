Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Form8
    Private dgvTransaksi As Object
    Dim da As SqlDataAdapter
    Dim ds As DataSet
    Dim conn As SqlConnection
    Sub koneksi()
        ' Ganti nama server kamu di sini kalau berbeda
        conn = New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Sub tampilTransaksi()
        Call koneksi()
        da = New SqlDataAdapter("SELECT * FROM transaksi", conn)
        ds = New DataSet
        da.Fill(ds, "transaksi")
        dgvTansaksi1.DataSource = ds.Tables("transaksi")
        conn.Close()
    End Sub

    Private Function SqlDataAdapter(v As String, conn As MySqlConnection) As SqlDataAdapter
        Throw New NotImplementedException()
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Me.Close()
        FormAdmin.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Button5.BackColor = Color.DarkBlue
    End Sub

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call tampilTransaksi()

        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lbljam.Text = TimeOfDay
    End Sub

    Private Sub dgvTansaksi1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTansaksi1.CellContentClick

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)
        Me.Close()
        Form9.Show()
    End Sub

    Private Sub btnkeluar_Click(sender As Object, e As EventArgs) Handles btnkeluar.Click
        Me.Hide()
        Form1.Show()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Hide()
        Form9.Show()
    End Sub

    Private Sub btnstokdoang_Click(sender As Object, e As EventArgs) Handles btnstokdoang.Click
        Me.Hide()
        Form10.Show()
    End Sub
End Class