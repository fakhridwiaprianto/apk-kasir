Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class formKasir
    Dim koneksi As New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
    Dim dtKeranjang As New DataTable()
    Private connDB As Object

    Private Sub HitungTotalBelanja()
        Dim total As Decimal = 0

        For Each row As DataRow In dtKeranjang.Rows
            total += row("Subtotal")
        Next

        txttotal.Text = FormatRupiah(total)
    End Sub

    '==============================
    ' FORMAT DAN KONVERSI UANG
    '==============================
    Function CleanCurrency(value As String) As Decimal
        If String.IsNullOrWhiteSpace(value) Then Return 0

        value = value.Replace("Rp", "") _
                     .Replace(".", "") _
                     .Replace(",", "") _
                     .Replace(" ", "")

        Dim result As Decimal = 0
        Decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, result)
        Return result
    End Function

    Function FormatRupiah(value As Decimal) As String
        Return "Rp " & value.ToString("N0", CultureInfo.CreateSpecificCulture("id-ID"))
    End Function


    '==============================
    ' LOAD FORM
    '==============================
    Private Sub formKasir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtKeranjang.Columns.Add("KodeBarang", GetType(String))
        dtKeranjang.Columns.Add("NamaBarang", GetType(String))
        dtKeranjang.Columns.Add("Harga", GetType(Decimal))
        dtKeranjang.Columns.Add("Jumlah", GetType(Integer))
        dtKeranjang.Columns.Add("Subtotal", GetType(Decimal))
        dgvkeranjang.DataSource = dtKeranjang
        TampilBarang()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    '==============================
    ' CARI BARANG
    '==============================
    Private Sub btnCari_Click(sender As Object, e As EventArgs)

    End Sub

    '==============================
    ' TAMBAH KE KERANJANG
    '==============================
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btntambah.Click

        If txtkodebarang.Text = "" Or txtnamabarang.Text = "" Or txthargabarang.Text = "" Or txtjumlah.Text = "" Then
            MessageBox.Show("Lengkapi data barang terlebih dahulu!")
            Return
        End If

        Dim jumlah As Integer = Val(txtjumlah.Text)

        ' ================================
        ' 🔍 CEK STOK DI DATABASE
        ' ================================
        If koneksi.State = ConnectionState.Closed Then
            koneksi.Open()
        End If

        Dim stokTersedia As Integer = 0

        Dim cmd As New SqlCommand("SELECT stok FROM barang WHERE id_barang=@id", koneksi)
        cmd.Parameters.AddWithValue("@id", txtkodebarang.Text)

        Dim rd As SqlDataReader = cmd.ExecuteReader()

        If rd.Read() Then
            stokTersedia = rd("stok")
        Else
            MessageBox.Show("Kode barang tidak ditemukan!")
            rd.Close()
            If koneksi.State = ConnectionState.Open Then koneksi.Close()
            Return
        End If

        rd.Close()
        If koneksi.State = ConnectionState.Open Then koneksi.Close()

        ' ================================
        ' ❗ CEK APAKAH STOK MENCUKUPI
        ' ================================
        If jumlah > stokTersedia Then
            MessageBox.Show("❌ Stok tidak mencukupi! Stok tersedia: " & stokTersedia)
            Return
        End If

        ' ================================
        ' ✅ MASUKKAN KE KERANJANG
        ' ================================
        Dim harga As Decimal = Val(txthargabarang.Text)
        Dim subtotal As Decimal = harga * jumlah

        Dim row As DataRow = dtKeranjang.NewRow()
        row("KodeBarang") = txtkodebarang.Text
        row("NamaBarang") = txtnamabarang.Text
        row("Harga") = harga
        row("Jumlah") = jumlah
        row("Subtotal") = subtotal

        dtKeranjang.Rows.Add(row)

        hitungtotalbelanja()

        txtkodebarang.Clear()
        txtnamabarang.Clear()
        txthargabarang.Clear()
        txtjumlah.Clear()

    End Sub

    '==============================
    ' PROSES TRANSAKSI
    '==============================

    Private Sub btnProses_Click(sender As Object, e As EventArgs) Handles btnproses.Click
        ' === VALIDASI AWAL ===
        If dgvkeranjang.Rows.Count = 0 Then
            MessageBox.Show("Keranjang masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtbayar.Text) Then
            MessageBox.Show("Masukkan jumlah bayar terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            ' === KONVERSI TEKS KE ANGKA ===
            Dim totalBelanja As Decimal = CleanCurrency(txttotal.Text)
            Dim bayar As Decimal = CleanCurrency(txtbayar.Text)
            Dim kembali As Decimal = 0D

            ' Hitung kembalian
            If bayar < totalBelanja Then
                MessageBox.Show("Uang pembayaran kurang!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtkembali.Text = FormatRupiah(0)
                Exit Sub
            Else
                kembali = bayar - totalBelanja
                txtkembali.Text = FormatRupiah(kembali)
            End If

            ' === SIMPAN TRANSAKSI KE DATABASE ===
            Using koneksi As New SqlConnection("Data Source=LAPTOP-9N6LA1OL;Initial Catalog=db_kasir;Integrated Security=True")
                koneksi.Open()

                ' Simpan data transaksi utama
                Dim metode As String = "Tunai"
                Dim queryTrans As String =
                "INSERT INTO transaksi (tanggal, total_belanja, bayar, kembalian, metode_pembayaran) " &
                "OUTPUT INSERTED.id_transaksi VALUES (@tanggal, @total, @bayar, @kembali, @metode)"

                Dim cmd As New SqlCommand(queryTrans, koneksi)
                cmd.Parameters.AddWithValue("@tanggal", DateTime.Now)
                cmd.Parameters.AddWithValue("@total", totalBelanja)
                cmd.Parameters.AddWithValue("@bayar", bayar)
                cmd.Parameters.AddWithValue("@kembali", kembali)
                cmd.Parameters.AddWithValue("@metode", metode)

                Dim idTransaksi As Integer = CInt(cmd.ExecuteScalar())

                ' === SIMPAN DETAIL TRANSAKSI ===
                For Each row As DataGridViewRow In dgvkeranjang.Rows
                    If row.IsNewRow Then Continue For

                    Dim qDetail As String =
                    "INSERT INTO detail_transaksi (id_transaksi, kode_barang, nama_barang, harga, jumlah, subtotal) " &
                    "VALUES (@id, @kode, @nama, @harga, @jumlah, @subtotal)"

                    Using cmdDetail As New SqlCommand(qDetail, koneksi)
                        cmdDetail.Parameters.AddWithValue("@id", idTransaksi)
                        cmdDetail.Parameters.AddWithValue("@kode", row.Cells("KodeBarang").Value.ToString())
                        cmdDetail.Parameters.AddWithValue("@nama", row.Cells("NamaBarang").Value.ToString())
                        cmdDetail.Parameters.AddWithValue("@harga", Val(row.Cells("Harga").Value))
                        cmdDetail.Parameters.AddWithValue("@jumlah", Val(row.Cells("Jumlah").Value))
                        cmdDetail.Parameters.AddWithValue("@subtotal", Val(row.Cells("Subtotal").Value))
                        cmdDetail.ExecuteNonQuery()
                    End Using
                Next

                ' === UPDATE STOK BARANG ===
                For Each row As DataGridViewRow In dgvkeranjang.Rows
                    If row.IsNewRow Then Continue For

                    Dim qUpdate As String = "UPDATE barang SET stok = stok - @qty WHERE id_barang = @kode"
                    Using cmdUpd As New SqlCommand(qUpdate, koneksi)
                        cmdUpd.Parameters.AddWithValue("@qty", Val(row.Cells("Jumlah").Value))
                        cmdUpd.Parameters.AddWithValue("@kode", row.Cells("KodeBarang").Value.ToString())
                        cmdUpd.ExecuteNonQuery()
                    End Using
                Next

                ' === PESAN SUKSES ===
                MessageBox.Show(
                "💰 Pembayaran berhasil!" & vbCrLf &
                "Total Belanja : " & FormatRupiah(totalBelanja) & vbCrLf &
                "Bayar         : " & FormatRupiah(bayar) & vbCrLf &
                "Kembalian     : " & FormatRupiah(kembali),
                "Transaksi Sukses",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
            End Using

            ' === RESET FORM DAN KERANJANG ===
            txttotal.Clear()
            txtbayar.Clear()
            txtkembali.Clear()


            ' Hapus isi keranjang dengan aman
            If dgvkeranjang.DataSource IsNot Nothing Then
                Dim dt As DataTable = TryCast(dgvkeranjang.DataSource, DataTable)
                If dt IsNot Nothing Then
                    dt.Rows.Clear()
                Else
                    dgvkeranjang.DataSource = Nothing
                    dgvkeranjang.Rows.Clear()
                End If
            Else
                dgvkeranjang.Rows.Clear()
            End If

            ' Tampilkan ulang daftar barang
            TampilBarang()

        Catch ex As Exception
            MessageBox.Show("Gagal proses transaksi:" & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub













    '==============================
    ' TAMPILKAN DATA BARANG
    '==============================
    Private Sub TampilBarang()
        Try
            If koneksi.State = ConnectionState.Open Then koneksi.Close()
            koneksi.Open()
            Dim query As String = "SELECT id_barang AS [Kode Barang], nama_barang AS [Nama Barang], harga AS [Harga], stok AS [Stok] FROM barang"
            Dim da As New SqlDataAdapter(query, koneksi)
            Dim ds As New DataSet()
            da.Fill(ds, "barang")
            dgvbarang.DataSource = ds.Tables("barang")
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data barang: " & ex.Message)
        Finally
            If koneksi.State = ConnectionState.Open Then koneksi.Close()
        End Try
    End Sub

    Private Sub btnkeluar_Click(sender As Object, e As EventArgs) Handles btnkeluar.Click
        Form1.Show()
        Me.Hide()

    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        txtkodebarang.Clear()
        txtnamabarang.Clear()
        txthargabarang.Clear()
        txtjumlah.Clear()
        txttotal.Clear()
        txtbayar.Clear()
        txtkembali.Clear()
        txtkodebarang.Focus()

    End Sub

    Private Sub dgvbarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbarang.CellContentClick

    End Sub

    Private Sub dgvbarang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvbarang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvbarang.Rows(e.RowIndex)

            txtkodebarang.Text = row.Cells(0).Value.ToString()
            txtnamabarang.Text = row.Cells(1).Value.ToString()
            txthargabarang.Text = row.Cells(2).Value.ToString()

        End If

    End Sub

    Private Sub MetodePembayaran_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
End Class


