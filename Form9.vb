Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Form9
    Private dgvusers As Object
    Dim da As SqlDataAdapter
    Dim ds As DataSet
    Dim conn As SqlConnection
    Public Property Button3 As Object

    Sub koneksi()
        ' Ganti nama server kamu di sini kalau berbeda
        conn = New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Sub tampilusers()
        Call koneksi()
        da = New SqlDataAdapter("SELECT * FROM users", conn)
        ds = New DataSet
        da.Fill(ds, "users")
        dgvusers1.DataSource = ds.Tables("users")
        conn.Close()
    End Sub

    Private Function SqlDataAdapter(v As String, conn As MySqlConnection) As SqlDataAdapter
        Throw New NotImplementedException()
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs)
        Button3.BackColor = Color.Green
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Me.Close()
        Form8.Show()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Me.Close()
        FormAdmin.Show()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lbljam2.Text = TimeOfDay
    End Sub

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call tampilusers()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Hide()
        Form8.Show()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

    End Sub

    Private Sub btnstokdoang_Click(sender As Object, e As EventArgs) Handles btnstokdoang.Click
        Me.Hide()
        Form10.Show()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

    End Sub
End Class