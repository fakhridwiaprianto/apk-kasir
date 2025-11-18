Imports System.Data.SqlClient

Public Class Form1
    Dim conn As SqlConnection
    Dim cmd As SqlCommand
    Dim dr As SqlDataReader

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtpass.UseSystemPasswordChar = True

        Me.WindowState = FormWindowState.Maximized
    End Sub




    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Try
            '==== KONEKSI LANGSUNG TANPA MODUL ====
            conn = New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
            conn.Open()

            cmd = New SqlCommand("SELECT * FROM users WHERE username=@user AND password=@pass", conn)
            cmd.Parameters.AddWithValue("@user", txtuser.Text)
            cmd.Parameters.AddWithValue("@pass", txtpass.Text)

            dr = cmd.ExecuteReader

            If dr.HasRows Then
                dr.Read()
                Dim role As String = dr("role").ToString()
                MsgBox("Login Berhasil sebagai " & role)

                If role = "Admin" Then
                    FormAdmin.Show()
                ElseIf role = "Kasir" Then
                    formKasir.Show()
                End If

                Me.Hide()
            Else
                MsgBox("Username atau Password salah!", vbCritical)
            End If

        Catch ex As Exception
            MsgBox("Error login: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        txtuser.Text = ""
        txtpass.Text = ""
        txtuser.Focus()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Private Sub cbtampil_CheckedChanged(sender As Object, e As EventArgs) Handles cbtampil.CheckedChanged
        If cbtampil.Checked Then
            txtpass.UseSystemPasswordChar = False
        Else
            txtpass.UseSystemPasswordChar = True
        End If
    End Sub
End Class
