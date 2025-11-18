<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form8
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
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.dgvTansaksi1 = New System.Windows.Forms.DataGridView()
        Me.lbljam = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.btnkeluar = New System.Windows.Forms.Button()
        Me.btnstokdoang = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvTansaksi1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.Panel1.Size = New System.Drawing.Size(191, 821)
        Me.Panel1.TabIndex = 0
        '
        'dgvTansaksi1
        '
        Me.dgvTansaksi1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTansaksi1.Location = New System.Drawing.Point(227, 57)
        Me.dgvTansaksi1.Name = "dgvTansaksi1"
        Me.dgvTansaksi1.RowHeadersWidth = 62
        Me.dgvTansaksi1.RowTemplate.Height = 28
        Me.dgvTansaksi1.Size = New System.Drawing.Size(1083, 672)
        Me.dgvTansaksi1.TabIndex = 19
        '
        'lbljam
        '
        Me.lbljam.AutoSize = True
        Me.lbljam.Location = New System.Drawing.Point(1184, 19)
        Me.lbljam.Name = "lbljam"
        Me.lbljam.Size = New System.Drawing.Size(51, 20)
        Me.lbljam.TabIndex = 20
        Me.lbljam.Text = "label1"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'btnkeluar
        '
        Me.btnkeluar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnkeluar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnkeluar.Location = New System.Drawing.Point(1160, 746)
        Me.btnkeluar.Name = "btnkeluar"
        Me.btnkeluar.Size = New System.Drawing.Size(96, 35)
        Me.btnkeluar.TabIndex = 21
        Me.btnkeluar.Text = "logout"
        Me.btnkeluar.UseVisualStyleBackColor = True
        '
        'btnstokdoang
        '
        Me.btnstokdoang.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstokdoang.Location = New System.Drawing.Point(22, 511)
        Me.btnstokdoang.Name = "btnstokdoang"
        Me.btnstokdoang.Size = New System.Drawing.Size(131, 40)
        Me.btnstokdoang.TabIndex = 11
        Me.btnstokdoang.Text = "Stok"
        Me.btnstokdoang.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.LightCyan
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(4, 425)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(182, 44)
        Me.Button5.TabIndex = 10
        Me.Button5.Text = "Daftar Pengguna"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.Location = New System.Drawing.Point(22, 349)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(142, 44)
        Me.Button6.TabIndex = 9
        Me.Button6.Text = "Transaksi"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Button7
        '
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.Location = New System.Drawing.Point(22, 270)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(142, 44)
        Me.Button7.TabIndex = 8
        Me.Button7.Text = "Barang"
        Me.Button7.UseVisualStyleBackColor = True
        '
        'Form8
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(1302, 821)
        Me.Controls.Add(Me.btnkeluar)
        Me.Controls.Add(Me.lbljam)
        Me.Controls.Add(Me.dgvTansaksi1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form8"
        Me.Text = "Form8"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dgvTansaksi1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents dgvTansaksi1 As DataGridView
    Friend WithEvents lbljam As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnkeluar As Button
    Friend WithEvents btnstokdoang As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
End Class
