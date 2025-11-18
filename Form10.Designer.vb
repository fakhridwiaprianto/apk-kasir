<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btntambahstok = New System.Windows.Forms.Button()
        Me.txttambahstok = New System.Windows.Forms.TextBox()
        Me.lblstok = New System.Windows.Forms.Label()
        Me.txtnamabarang = New System.Windows.Forms.TextBox()
        Me.lblnamabarang = New System.Windows.Forms.Label()
        Me.txtkodebarang = New System.Windows.Forms.TextBox()
        Me.lblkodebarang = New System.Windows.Forms.Label()
        Me.dgvbarang = New System.Windows.Forms.DataGridView()
        Me.btnstokdoang = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.btnlogout = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvbarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Blue
        Me.Panel1.Controls.Add(Me.btnstokdoang)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(242, 750)
        Me.Panel1.TabIndex = 27
        '
        'btntambahstok
        '
        Me.btntambahstok.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btntambahstok.Location = New System.Drawing.Point(395, 593)
        Me.btntambahstok.Name = "btntambahstok"
        Me.btntambahstok.Size = New System.Drawing.Size(197, 35)
        Me.btntambahstok.TabIndex = 35
        Me.btntambahstok.Text = "Tambah stok"
        Me.btntambahstok.UseVisualStyleBackColor = True
        '
        'txttambahstok
        '
        Me.txttambahstok.Location = New System.Drawing.Point(681, 524)
        Me.txttambahstok.Name = "txttambahstok"
        Me.txttambahstok.Size = New System.Drawing.Size(100, 26)
        Me.txttambahstok.TabIndex = 34
        '
        'lblstok
        '
        Me.lblstok.AutoSize = True
        Me.lblstok.Location = New System.Drawing.Point(521, 530)
        Me.lblstok.Name = "lblstok"
        Me.lblstok.Size = New System.Drawing.Size(105, 20)
        Me.lblstok.TabIndex = 33
        Me.lblstok.Text = "Tambah  stok"
        '
        'txtnamabarang
        '
        Me.txtnamabarang.Location = New System.Drawing.Point(681, 447)
        Me.txtnamabarang.Name = "txtnamabarang"
        Me.txtnamabarang.Size = New System.Drawing.Size(100, 26)
        Me.txtnamabarang.TabIndex = 32
        '
        'lblnamabarang
        '
        Me.lblnamabarang.AutoSize = True
        Me.lblnamabarang.Location = New System.Drawing.Point(519, 453)
        Me.lblnamabarang.Name = "lblnamabarang"
        Me.lblnamabarang.Size = New System.Drawing.Size(107, 20)
        Me.lblnamabarang.TabIndex = 31
        Me.lblnamabarang.Text = "Nama Barang"
        '
        'txtkodebarang
        '
        Me.txtkodebarang.Location = New System.Drawing.Point(681, 384)
        Me.txtkodebarang.Name = "txtkodebarang"
        Me.txtkodebarang.Size = New System.Drawing.Size(100, 26)
        Me.txtkodebarang.TabIndex = 30
        '
        'lblkodebarang
        '
        Me.lblkodebarang.AutoSize = True
        Me.lblkodebarang.Location = New System.Drawing.Point(519, 390)
        Me.lblkodebarang.Name = "lblkodebarang"
        Me.lblkodebarang.Size = New System.Drawing.Size(98, 20)
        Me.lblkodebarang.TabIndex = 29
        Me.lblkodebarang.Text = "kode barang"
        '
        'dgvbarang
        '
        Me.dgvbarang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvbarang.Location = New System.Drawing.Point(319, 128)
        Me.dgvbarang.Name = "dgvbarang"
        Me.dgvbarang.RowHeadersWidth = 62
        Me.dgvbarang.RowTemplate.Height = 28
        Me.dgvbarang.Size = New System.Drawing.Size(681, 247)
        Me.dgvbarang.TabIndex = 28
        '
        'btnstokdoang
        '
        Me.btnstokdoang.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstokdoang.Location = New System.Drawing.Point(42, 613)
        Me.btnstokdoang.Name = "btnstokdoang"
        Me.btnstokdoang.Size = New System.Drawing.Size(131, 40)
        Me.btnstokdoang.TabIndex = 7
        Me.btnstokdoang.Text = "Stok"
        Me.btnstokdoang.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.LightCyan
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(25, 533)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(182, 44)
        Me.Button3.TabIndex = 6
        Me.Button3.Text = "Daftar Pengguna"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(42, 449)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(142, 44)
        Me.Button2.TabIndex = 5
        Me.Button2.Text = "Transaksi"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(42, 355)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(142, 44)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "Barang"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnreset
        '
        Me.btnreset.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreset.Location = New System.Drawing.Point(839, 591)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(137, 37)
        Me.btnreset.TabIndex = 37
        Me.btnreset.Text = "Reset"
        Me.btnreset.UseVisualStyleBackColor = True
        '
        'btnrefresh
        '
        Me.btnrefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrefresh.Location = New System.Drawing.Point(625, 591)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(188, 37)
        Me.btnrefresh.TabIndex = 36
        Me.btnrefresh.Text = "Refresh"
        Me.btnrefresh.UseVisualStyleBackColor = True
        '
        'btnlogout
        '
        Me.btnlogout.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnlogout.Location = New System.Drawing.Point(986, 670)
        Me.btnlogout.Name = "btnlogout"
        Me.btnlogout.Size = New System.Drawing.Size(110, 41)
        Me.btnlogout.TabIndex = 38
        Me.btnlogout.Text = "logout"
        Me.btnlogout.UseVisualStyleBackColor = True
        '
        'Form10
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(1302, 750)
        Me.Controls.Add(Me.btnlogout)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Me.btntambahstok)
        Me.Controls.Add(Me.txttambahstok)
        Me.Controls.Add(Me.lblstok)
        Me.Controls.Add(Me.txtnamabarang)
        Me.Controls.Add(Me.lblnamabarang)
        Me.Controls.Add(Me.txtkodebarang)
        Me.Controls.Add(Me.lblkodebarang)
        Me.Controls.Add(Me.dgvbarang)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form10"
        Me.Text = "Form10"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dgvbarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btntambahstok As Button
    Friend WithEvents txttambahstok As TextBox
    Friend WithEvents lblstok As Label
    Friend WithEvents txtnamabarang As TextBox
    Friend WithEvents lblnamabarang As Label
    Friend WithEvents txtkodebarang As TextBox
    Friend WithEvents lblkodebarang As Label
    Friend WithEvents dgvbarang As DataGridView
    Friend WithEvents btnstokdoang As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btnrefresh As Button
    Friend WithEvents btnlogout As Button
End Class
