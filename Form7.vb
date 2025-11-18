Imports System.Data.SqlClient

Public Class Form7
    ' Variabel publik
    Public totalBayar As Decimal
    Public idTransaksi As Integer



    Private Sub FormPembayaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tampilkan total bayar
        lbltotal1.Text = "Total: Rp " & totalBayar.ToString("#,##0")

        ' Tampilkan gambar QR dari file lokal
        Dim pathQR As String = System.IO.Path.Combine(Application.StartupPath, "qr_dana.jpg")

        If System.IO.File.Exists(pathQR) Then
            picQR.Image = Image.FromFile(pathQR)
            picQR.SizeMode = PictureBoxSizeMode.Zoom
        Else
            MessageBox.Show("QR code tidak ditemukan di: " & pathQR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub


    Private Sub btnSudahBayar_Click(sender As Object, e As EventArgs) Handles btnsudahbayar.Click
        Try
            ' Update status transaksi jadi "Lunas"
            Using conn As New SqlConnection("Data Source=LAPTOP-9N6LA1OL.\SQLEXPRESS;Initial Catalog=db_kasir;Integrated Security=True")
                conn.Open()
                Dim cmd As New SqlCommand("UPDATE transaksi SET status='Lunas' WHERE id_transaksi=@id", conn)
                cmd.Parameters.AddWithValue("@id", idTransaksi)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Pembayaran berhasil dikonfirmasi!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        Me.Close()
    End Sub
End Class
