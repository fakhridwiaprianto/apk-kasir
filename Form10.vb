Imports System.Data.SqlClient

Public Class Form10
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim ds As DataSet
    Dim cmd As SqlCommand
    Dim rd As SqlDataReader

    Sub tampilBarang()
        Call koneksi()
        da = New SqlDataAdapter("SELECT * FROM barang", conn)
        ds = New DataSet
        da.Fill(ds, "barang")
        dgvbarang.DataSource = ds.Tables("barang")
        conn.Close()
    End Sub

    Private Sub btntambahstok_Click(sender As Object, e As EventArgs) Handles btntambahstok.Click
        If txtkodebarang.Text = "" Or txtnamabarang.Text = "" Then
            MsgBox("Pilih barang dulu dari tabel!", vbExclamation)
            Exit Sub
        End If

        If txttambahstok.Text = "" Or Val(txttambahstok.Text) <= 0 Then
            MsgBox("Masukkan jumlah stok yang benar!", vbExclamation)
            Exit Sub
        End If

        Try
            Call koneksi()

            Dim cmd As New SqlClient.SqlCommand
            cmd.Connection = conn
            cmd.CommandText = "UPDATE barang SET stok = stok + @tambah WHERE id_barang = @id"
            cmd.Parameters.AddWithValue("@tambah", Val(txttambahstok.Text))
            cmd.Parameters.AddWithValue("@id", txtkodebarang.Text)

            cmd.ExecuteNonQuery()

            MsgBox("Stok berhasil ditambahkan!", vbInformation)

            ' RESET setelah update
            txtkodebarang.Clear()
            txtnamabarang.Clear()
            txttambahstok.Clear()

            ' refresh tabel
            Call tampildata()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Sub tampildata()
        Call koneksi()
        Dim da As New SqlClient.SqlDataAdapter("SELECT * FROM barang", conn)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvbarang.DataSource = dt
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        FormAdmin.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        Form8.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Form9.Show()

    End Sub

    Sub koneksi()
        ' Ganti nama server kamu di sini kalau berbeda
        conn = New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call tampilBarang()

        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub dgvbarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbarang.CellContentClick

    End Sub

    Private Sub dgvbarang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbarang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvbarang.Rows(e.RowIndex)

            ' Ambil hanya kode & nama
            txtkodebarang.Text = row.Cells("id_barang").Value.ToString()
            txtnamabarang.Text = row.Cells("nama_barang").Value.ToString()

            ' kosongkan jumlah tambah stok
            txttambahstok.Text = ""
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        Call tampilBarang()
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        txtkodebarang.Clear()
        txttambahstok.Clear()
        txtnamabarang.Clear()
        txtkodebarang.Focus()

    End Sub

    Private Sub btnlogout_Click(sender As Object, e As EventArgs) Handles btnlogout.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class