<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTebrikler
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTebrikler))
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblSeviye = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblDurum = New System.Windows.Forms.Label()
        Me.butÇözümüGöster = New System.Windows.Forms.Button()
        Me.butKapat = New System.Windows.Forms.Button()
        Me.lblSüre = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.picÜzgünüm = New System.Windows.Forms.PictureBox()
        Me.picTebrikler = New System.Windows.Forms.PictureBox()
        CType(Me.picÜzgünüm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picTebrikler, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(228, 78)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(14, 21)
        Me.Label5.TabIndex = 23
        Me.Label5.Text = ":"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(228, 102)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(14, 21)
        Me.Label4.TabIndex = 22
        Me.Label4.Text = ":"
        '
        'lblSeviye
        '
        Me.lblSeviye.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.lblSeviye.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblSeviye.Location = New System.Drawing.Point(236, 69)
        Me.lblSeviye.Name = "lblSeviye"
        Me.lblSeviye.Size = New System.Drawing.Size(140, 30)
        Me.lblSeviye.TabIndex = 21
        Me.lblSeviye.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(158, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 21)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Seviye"
        '
        'lblDurum
        '
        Me.lblDurum.AutoSize = True
        Me.lblDurum.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.lblDurum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblDurum.Location = New System.Drawing.Point(166, 2)
        Me.lblDurum.Name = "lblDurum"
        Me.lblDurum.Size = New System.Drawing.Size(187, 45)
        Me.lblDurum.TabIndex = 19
        Me.lblDurum.Text = "ÜZGÜNÜM"
        Me.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'butÇözümüGöster
        '
        Me.butÇözümüGöster.Location = New System.Drawing.Point(157, 146)
        Me.butÇözümüGöster.Name = "butÇözümüGöster"
        Me.butÇözümüGöster.Size = New System.Drawing.Size(102, 29)
        Me.butÇözümüGöster.TabIndex = 18
        Me.butÇözümüGöster.Text = "Çözümü Göster"
        Me.butÇözümüGöster.UseVisualStyleBackColor = True
        '
        'butKapat
        '
        Me.butKapat.Location = New System.Drawing.Point(271, 146)
        Me.butKapat.Name = "butKapat"
        Me.butKapat.Size = New System.Drawing.Size(102, 29)
        Me.butKapat.TabIndex = 17
        Me.butKapat.Text = "Kapat"
        Me.butKapat.UseVisualStyleBackColor = True
        '
        'lblSüre
        '
        Me.lblSüre.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.lblSüre.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblSüre.Location = New System.Drawing.Point(236, 102)
        Me.lblSüre.Name = "lblSüre"
        Me.lblSüre.Size = New System.Drawing.Size(140, 21)
        Me.lblSüre.TabIndex = 16
        Me.lblSüre.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(158, 102)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 21)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Süre"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(157, 49)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(214, 21)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Sudokuyu Doğru çözdünüz."
        '
        'Timer1
        '
        Me.Timer1.Interval = 20
        '
        'picÜzgünüm
        '
        Me.picÜzgünüm.Image = Global.Sudoku.My.Resources.Resources.üzgün
        Me.picÜzgünüm.Location = New System.Drawing.Point(10, 10)
        Me.picÜzgünüm.Name = "picÜzgünüm"
        Me.picÜzgünüm.Size = New System.Drawing.Size(128, 128)
        Me.picÜzgünüm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picÜzgünüm.TabIndex = 13
        Me.picÜzgünüm.TabStop = False
        '
        'picTebrikler
        '
        Me.picTebrikler.Image = Global.Sudoku.My.Resources.Resources.Mutlu
        Me.picTebrikler.Location = New System.Drawing.Point(10, 10)
        Me.picTebrikler.Name = "picTebrikler"
        Me.picTebrikler.Size = New System.Drawing.Size(128, 128)
        Me.picTebrikler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picTebrikler.TabIndex = 12
        Me.picTebrikler.TabStop = False
        '
        'frmTebrikler
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(387, 187)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.picÜzgünüm)
        Me.Controls.Add(Me.picTebrikler)
        Me.Controls.Add(Me.lblSeviye)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblDurum)
        Me.Controls.Add(Me.butÇözümüGöster)
        Me.Controls.Add(Me.butKapat)
        Me.Controls.Add(Me.lblSüre)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(403, 225)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(403, 225)
        Me.Name = "frmTebrikler"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmTebrikler"
        CType(Me.picÜzgünüm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picTebrikler, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents picÜzgünüm As PictureBox
    Friend WithEvents picTebrikler As PictureBox
    Friend WithEvents lblSeviye As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblDurum As Label
    Friend WithEvents butÇözümüGöster As Button
    Friend WithEvents butKapat As Button
    Friend WithEvents lblSüre As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
End Class
