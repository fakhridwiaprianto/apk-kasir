<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.btnsudahbayar = New System.Windows.Forms.Button()
        Me.btnbatal = New System.Windows.Forms.Button()
        Me.picQR = New System.Windows.Forms.PictureBox()
        Me.lbltotal1 = New System.Windows.Forms.Label()
        CType(Me.picQR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(89, 37)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(44, 20)
        Me.lbltotal.TabIndex = 0
        Me.lbltotal.Text = "Total"
        '
        'btnsudahbayar
        '
        Me.btnsudahbayar.Location = New System.Drawing.Point(186, 734)
        Me.btnsudahbayar.Name = "btnsudahbayar"
        Me.btnsudahbayar.Size = New System.Drawing.Size(119, 32)
        Me.btnsudahbayar.TabIndex = 2
        Me.btnsudahbayar.Text = "Sudah Bayar"
        Me.btnsudahbayar.UseVisualStyleBackColor = True
        '
        'btnbatal
        '
        Me.btnbatal.Location = New System.Drawing.Point(463, 739)
        Me.btnbatal.Name = "btnbatal"
        Me.btnbatal.Size = New System.Drawing.Size(75, 23)
        Me.btnbatal.TabIndex = 3
        Me.btnbatal.Text = "Batal"
        Me.btnbatal.UseVisualStyleBackColor = True
        '
        'picQR
        '
        Me.picQR.Image = Global.aplikasi_kasir.My.Resources.Resources.qr_dana
        Me.picQR.Location = New System.Drawing.Point(119, 84)
        Me.picQR.Name = "picQR"
        Me.picQR.Size = New System.Drawing.Size(628, 634)
        Me.picQR.TabIndex = 1
        Me.picQR.TabStop = False
        '
        'lbltotal1
        '
        Me.lbltotal1.AutoSize = True
        Me.lbltotal1.Location = New System.Drawing.Point(186, 37)
        Me.lbltotal1.Name = "lbltotal1"
        Me.lbltotal1.Size = New System.Drawing.Size(0, 20)
        Me.lbltotal1.TabIndex = 4
        '
        'Form7
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(869, 760)
        Me.Controls.Add(Me.lbltotal1)
        Me.Controls.Add(Me.btnbatal)
        Me.Controls.Add(Me.btnsudahbayar)
        Me.Controls.Add(Me.picQR)
        Me.Controls.Add(Me.lbltotal)
        Me.Name = "Form7"
        Me.Text = "Form7"
        CType(Me.picQR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbltotal As Label
    Friend WithEvents picQR As PictureBox
    Friend WithEvents btnsudahbayar As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents lbltotal1 As Label
End Class
