<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form9
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.dgvusers1 = New System.Windows.Forms.DataGridView()
        Me.lbljam2 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Button4 = New System.Windows.Forms.Button()
        Me.btnstokdoang = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvusers1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Blue
        Me.Panel1.Controls.Add(Me.btnstokdoang)
        Me.Panel1.Controls.Add(Me.Button5)
        Me.Panel1.Controls.Add(Me.Button6)
        Me.Panel1.Controls.Add(Me.Button7)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(191, 750)
        Me.Panel1.TabIndex = 1
        '
        'dgvusers1
        '
        Me.dgvusers1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvusers1.Location = New System.Drawing.Point(221, 78)
        Me.dgvusers1.Name = "dgvusers1"
        Me.dgvusers1.RowHeadersWidth = 62
        Me.dgvusers1.RowTemplate.Height = 28
        Me.dgvusers1.Size = New System.Drawing.Size(767, 571)
        Me.dgvusers1.TabIndex = 20
        '
        'lbljam2
        '
        Me.lbljam2.AutoSize = True
        Me.lbljam2.Location = New System.Drawing.Point(989, 33)
        Me.lbljam2.Name = "lbljam2"
        Me.lbljam2.Size = New System.Drawing.Size(57, 20)
        Me.lbljam2.TabIndex = 21
        Me.lbljam2.Text = "Label1"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'Button4
        '
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.Location = New System.Drawing.Point(793, 684)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(101, 34)
        Me.Button4.TabIndex = 22
        Me.Button4.Text = "Logout"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'btnstokdoang
        '
        Me.btnstokdoang.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstokdoang.Location = New System.Drawing.Point(21, 514)
        Me.btnstokdoang.Name = "btnstokdoang"
        Me.btnstokdoang.Size = New System.Drawing.Size(131, 40)
        Me.btnstokdoang.TabIndex = 7
        Me.btnstokdoang.Text = "Stok"
        Me.btnstokdoang.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.LightCyan
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(3, 428)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(182, 44)
        Me.Button5.TabIndex = 6
        Me.Button5.Text = "Daftar Pengguna"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.Location = New System.Drawing.Point(21, 352)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(142, 44)
        Me.Button6.TabIndex = 5
        Me.Button6.Text = "Transaksi"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Button7
        '
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.Location = New System.Drawing.Point(21, 273)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(142, 44)
        Me.Button7.TabIndex = 4
        Me.Button7.Text = "Barang"
        Me.Button7.UseVisualStyleBackColor = True
        '
        'Form9
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(1302, 750)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.lbljam2)
        Me.Controls.Add(Me.dgvusers1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form9"
        Me.Text = "Form9"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dgvusers1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents dgvusers1 As DataGridView
    Friend WithEvents lbljam2 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Button4 As Button
    Friend WithEvents btnstokdoang As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
End Class
