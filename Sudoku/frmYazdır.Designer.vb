<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmYazdır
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmYazdır))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblSayfaSayısı = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.butYenile = New System.Windows.Forms.Button()
        Me.chcÇözüm = New System.Windows.Forms.CheckBox()
        Me.chcZorSudoku = New System.Windows.Forms.CheckBox()
        Me.chcOrtaSudoku = New System.Windows.Forms.CheckBox()
        Me.chcKolaySudoku = New System.Windows.Forms.CheckBox()
        Me.chcTablo = New System.Windows.Forms.CheckBox()
        Me.chcBoşTablo = New System.Windows.Forms.CheckBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.butYazdır = New System.Windows.Forms.Button()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PageSetupDialog1 = New System.Windows.Forms.PageSetupDialog()
        Me.PrintPreviewControl1 = New System.Windows.Forms.PrintPreviewControl()
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(191, 619)
        Me.Panel1.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.lblSayfaSayısı)
        Me.GroupBox2.ForeColor = System.Drawing.Color.Red
        Me.GroupBox2.Location = New System.Drawing.Point(4, 245)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(181, 67)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Sayfa Sayısı"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(92, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(14, 21)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = ":"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(14, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 17)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Sayfa Sayısı"
        '
        'lblSayfaSayısı
        '
        Me.lblSayfaSayısı.AutoSize = True
        Me.lblSayfaSayısı.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.lblSayfaSayısı.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSayfaSayısı.Location = New System.Drawing.Point(112, 24)
        Me.lblSayfaSayısı.Name = "lblSayfaSayısı"
        Me.lblSayfaSayısı.Size = New System.Drawing.Size(19, 21)
        Me.lblSayfaSayısı.TabIndex = 7
        Me.lblSayfaSayısı.Text = "3"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.butYenile)
        Me.GroupBox1.Controls.Add(Me.chcÇözüm)
        Me.GroupBox1.Controls.Add(Me.chcZorSudoku)
        Me.GroupBox1.Controls.Add(Me.chcOrtaSudoku)
        Me.GroupBox1.Controls.Add(Me.chcKolaySudoku)
        Me.GroupBox1.Controls.Add(Me.chcTablo)
        Me.GroupBox1.Controls.Add(Me.chcBoşTablo)
        Me.GroupBox1.ForeColor = System.Drawing.Color.Red
        Me.GroupBox1.Location = New System.Drawing.Point(4, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(181, 230)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Yazdırılacak Öğeler"
        '
        'butYenile
        '
        Me.butYenile.ForeColor = System.Drawing.SystemColors.ControlText
        Me.butYenile.Image = Global.Sudoku.My.Resources.Resources.Yenile_20x20
        Me.butYenile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.butYenile.Location = New System.Drawing.Point(30, 187)
        Me.butYenile.Name = "butYenile"
        Me.butYenile.Size = New System.Drawing.Size(117, 27)
        Me.butYenile.TabIndex = 7
        Me.butYenile.Text = "Önizlemeyi Yenile"
        Me.butYenile.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.butYenile.UseVisualStyleBackColor = True
        '
        'chcÇözüm
        '
        Me.chcÇözüm.AutoSize = True
        Me.chcÇözüm.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.chcÇözüm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chcÇözüm.Location = New System.Drawing.Point(30, 130)
        Me.chcÇözüm.Name = "chcÇözüm"
        Me.chcÇözüm.Size = New System.Drawing.Size(104, 17)
        Me.chcÇözüm.TabIndex = 6
        Me.chcÇözüm.Text = "Çözümü Yazdır"
        Me.chcÇözüm.UseVisualStyleBackColor = True
        '
        'chcZorSudoku
        '
        Me.chcZorSudoku.AutoSize = True
        Me.chcZorSudoku.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.chcZorSudoku.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chcZorSudoku.Location = New System.Drawing.Point(30, 107)
        Me.chcZorSudoku.Name = "chcZorSudoku"
        Me.chcZorSudoku.Size = New System.Drawing.Size(135, 17)
        Me.chcZorSudoku.TabIndex = 4
        Me.chcZorSudoku.Text = "Zor Sudokuyu Yazdır"
        Me.chcZorSudoku.UseVisualStyleBackColor = True
        '
        'chcOrtaSudoku
        '
        Me.chcOrtaSudoku.AutoSize = True
        Me.chcOrtaSudoku.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.chcOrtaSudoku.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chcOrtaSudoku.Location = New System.Drawing.Point(30, 84)
        Me.chcOrtaSudoku.Name = "chcOrtaSudoku"
        Me.chcOrtaSudoku.Size = New System.Drawing.Size(139, 17)
        Me.chcOrtaSudoku.TabIndex = 3
        Me.chcOrtaSudoku.Text = "Orta Sudokuyu Yazdır"
        Me.chcOrtaSudoku.UseVisualStyleBackColor = True
        '
        'chcKolaySudoku
        '
        Me.chcKolaySudoku.AutoSize = True
        Me.chcKolaySudoku.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.chcKolaySudoku.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chcKolaySudoku.Location = New System.Drawing.Point(30, 61)
        Me.chcKolaySudoku.Name = "chcKolaySudoku"
        Me.chcKolaySudoku.Size = New System.Drawing.Size(146, 17)
        Me.chcKolaySudoku.TabIndex = 2
        Me.chcKolaySudoku.Text = "Kolay Sudokuyu Yazdır"
        Me.chcKolaySudoku.UseVisualStyleBackColor = True
        '
        'chcTablo
        '
        Me.chcTablo.AutoSize = True
        Me.chcTablo.Checked = True
        Me.chcTablo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chcTablo.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.chcTablo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chcTablo.Location = New System.Drawing.Point(30, 38)
        Me.chcTablo.Name = "chcTablo"
        Me.chcTablo.Size = New System.Drawing.Size(103, 17)
        Me.chcTablo.TabIndex = 1
        Me.chcTablo.Text = "Tabloyu Yazdır"
        Me.chcTablo.UseVisualStyleBackColor = True
        '
        'chcBoşTablo
        '
        Me.chcBoşTablo.AutoSize = True
        Me.chcBoşTablo.Checked = True
        Me.chcBoşTablo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chcBoşTablo.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.chcBoşTablo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.chcBoşTablo.Location = New System.Drawing.Point(30, 155)
        Me.chcBoşTablo.Name = "chcBoşTablo"
        Me.chcBoşTablo.Size = New System.Drawing.Size(112, 17)
        Me.chcBoşTablo.TabIndex = 0
        Me.chcBoşTablo.Text = "Boş Tablo Yazdır"
        Me.chcBoşTablo.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.Window
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.butYazdır)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 619)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(719, 63)
        Me.Panel2.TabIndex = 3
        '
        'butYazdır
        '
        Me.butYazdır.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.butYazdır.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.butYazdır.Image = Global.Sudoku.My.Resources.Resources.Yazdır_45x43
        Me.butYazdır.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.butYazdır.Location = New System.Drawing.Point(574, 6)
        Me.butYazdır.Name = "butYazdır"
        Me.butYazdır.Size = New System.Drawing.Size(93, 50)
        Me.butYazdır.TabIndex = 5
        Me.butYazdır.Text = "          Yazdır"
        Me.butYazdır.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.butYazdır.UseVisualStyleBackColor = True
        '
        'PrintDocument1
        '
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'PageSetupDialog1
        '
        Me.PageSetupDialog1.Document = Me.PrintDocument1
        '
        'PrintPreviewControl1
        '
        Me.PrintPreviewControl1.AutoZoom = False
        Me.PrintPreviewControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PrintPreviewControl1.Document = Me.PrintDocument1
        Me.PrintPreviewControl1.Location = New System.Drawing.Point(191, 0)
        Me.PrintPreviewControl1.Name = "PrintPreviewControl1"
        Me.PrintPreviewControl1.Size = New System.Drawing.Size(528, 619)
        Me.PrintPreviewControl1.TabIndex = 4
        Me.PrintPreviewControl1.Zoom = 0.53464499572284008R
        '
        'frmYazdır
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(719, 682)
        Me.Controls.Add(Me.PrintPreviewControl1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmYazdır"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Yazdır"
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents butYenile As Button
    Friend WithEvents chcÇözüm As CheckBox
    Friend WithEvents chcZorSudoku As CheckBox
    Friend WithEvents chcOrtaSudoku As CheckBox
    Friend WithEvents chcKolaySudoku As CheckBox
    Friend WithEvents chcTablo As CheckBox
    Friend WithEvents chcBoşTablo As CheckBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblSayfaSayısı As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents butYazdır As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PageSetupDialog1 As PageSetupDialog
    Friend WithEvents PrintPreviewControl1 As PrintPreviewControl
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox2 As GroupBox
End Class
