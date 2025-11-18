Imports System.Data.SqlClient

Public Class FormAdmin
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim ds As DataSet
    Dim cmd As SqlCommand
    Dim rd As SqlDataReader
    Dim dgvTransaksi As Object

    Sub koneksi()
        ' Ganti nama server kamu di sini kalau berbeda
        conn = New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Sub tampilBarang()
        Call koneksi()
        da = New SqlDataAdapter("SELECT * FROM barang", conn)
        ds = New DataSet
        da.Fill(ds, "barang")
        dgvbarang.DataSource = ds.Tables("barang")
        conn.Close()
    End Sub

    Private Sub FormAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call tampilBarang()

        Me.WindowState = FormWindowState.Maximized
    End Sub





    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        Call tampilBarang()

    End Sub

    Private Sub btnTambahStok_Click(sender As Object, e As EventArgs)


    End Sub

    Sub tampildata()
        Call koneksi()
        Dim da As New SqlClient.SqlDataAdapter("SELECT * FROM barang", conn)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvbarang.DataSource = dt
    End Sub

    Private Sub btnTambahBarang_Click(sender As Object, e As EventArgs) Handles btntambahbarang.Click
        Try
            Call koneksi()
            cmd = New SqlCommand("INSERT INTO barang (id_barang, nama_barang, stok, harga) VALUES (@id, @nama, @stok, @harga)", conn)
            cmd.Parameters.AddWithValue("@id", txtkode.Text)
            cmd.Parameters.AddWithValue("@nama", txtnama.Text)
            cmd.Parameters.AddWithValue("@stok", Val(txtstok2.Text))
            cmd.Parameters.AddWithValue("@harga", Val(txtharga.Text))
            cmd.ExecuteNonQuery()

            MessageBox.Show("✅ Barang baru berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Refresh tabel barang
            Call tampilBarang()

            ' 🔹 Kosongkan semua textbox setelah tambah data
            txtkode.Clear()
            txtnama.Clear()
            txtstok2.Clear()
            txtharga.Clear()

            ' Opsional: kembalikan fokus ke textbox pertama
            txtkode.Focus()

            conn.Close()

        Catch ex As Exception
            MessageBox.Show("❌ Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnlogout.Click
        Form1.Show()
        Me.Hide()

    End Sub

    Private Sub dgvriwayat_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.BackColor = Color.DarkBlue
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        Form8.Show()
    End Sub

    Private Sub dgvbarang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbarang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvbarang.Rows(e.RowIndex)

            ' Ambil hanya kode & nama
            txtkode.Text = row.Cells("id_barang").Value.ToString()
            txtnama.Text = row.Cells("nama_barang").Value.ToString()

            ' kosongkan jumlah tambah stok
            txtharga.Text = ""
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lbltanggal.Text = TimeOfDay
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Form9.Show()
    End Sub

    Private Sub dgvbarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbarang.CellContentClick

    End Sub

    Private Sub btnstokdoang_Click(sender As Object, e As EventArgs) Handles btnstokdoang.Click
        Me.Hide()
        Form10.Show()
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        txtkode.Clear()
        txtnama.Clear()
        txtharga.Clear()
        txtstok2.Clear()
        txtkode.Focus()

    End Sub
End Class
