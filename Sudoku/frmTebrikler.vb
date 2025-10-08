Imports System.ComponentModel

Public Class frmTebrikler
    Dim rlbl As Label()
    Dim Renkler(8) As Color

    Private Sub frmTebrikler_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Renkler(0) = Color.Red
        Renkler(1) = Color.Orange
        Renkler(2) = Color.Yellow
        Renkler(3) = Color.Green
        Renkler(4) = Color.Blue
        Renkler(5) = Color.Navy
        Renkler(6) = Color.Purple
        Renkler(7) = Color.Red
        Renkler(8) = Color.Orange

        If Oyun.DoğruÇözüldü = True Then
            lblDurum.Visible = False
            Timer1.Start()
            Label1.Text = "Sudokuyu Doğru Çözdünüz."
            picTebrikler.Visible = True
            picÜzgünüm.Visible = False
            butÇözümüGöster.Visible = False
            Me.Text = "Sudoku-Sudokuyu Doğru Çözdünüz."
            LBLleriYerleştir()
        Else
            lblDurum.Visible = True
            Label1.Text = "Sudokuyu Yanlış Çözdünüz."

            picTebrikler.Visible = False
            picÜzgünüm.Visible = True
            If Oyun.OyunDurum = nOyunDurumu.Kullanıcı Then
                butÇözümüGöster.Visible = False
            Else
                butÇözümüGöster.Visible = True
            End If
            Me.Text = "Sudoku-Sudokuyu Yanlış Çözdünüz."
            lblDurum.Text = "ÜZGÜNÜM"
        End If
        Select Case Oyun.OyunSeviye
            Case 0
                lblSeviye.Text = "Kolay"
            Case 1
                lblSeviye.Text = "Orta"
            Case 2
                lblSeviye.Text = "Zor"
            Case Else
                lblSeviye.Text = ""
        End Select
        lblSüre.Text = UzunZaman()
    End Sub
    Private Sub LBLleriYerleştir()
        rlbl = New Label(8) {}
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                rlbl(i) = New Label()
            Next
        Next
        Dim nFont As Font = New Font("Segoe UI", 21, FontStyle.Bold)
        Dim dw As Integer = 0
        Dim nLeft As Integer = 180
        Dim nTop As Integer = 0
        For i As Byte = 0 To 8
            Me.Controls.Add(rlbl(i))
            rlbl(i).AutoSize = False
            rlbl(i).Size = New Size(18, 40)
            rlbl(i).BorderStyle = BorderStyle.None
            rlbl(i).TextAlign = ContentAlignment.MiddleCenter
            rlbl(i).BackColor = SystemColors.Control
            rlbl(i).Font = nFont
            If i = 0 Then
                rlbl(i).Location = New Point(nLeft, nTop)
            Else
                dw += (rlbl(i - 1).Width)
                rlbl(i).Location = New Point(nLeft + dw, nTop)
            End If
            Select Case i
                Case 0
                    rlbl(i).Text = "T"
                    rlbl(i).ForeColor = Renkler(8)
                Case 1
                    rlbl(i).Text = "E"
                    rlbl(i).ForeColor = Renkler(7)
                Case 2
                    rlbl(i).Text = "B"
                    rlbl(i).ForeColor = Renkler(6)
                Case 3
                    rlbl(i).Text = "R"
                    rlbl(i).ForeColor = Renkler(5)
                Case 4
                    rlbl(i).Text = "İ"
                    rlbl(i).ForeColor = Renkler(4)
                Case 5
                    rlbl(i).Text = "K"
                    rlbl(i).ForeColor = Renkler(3)
                Case 6
                    rlbl(i).Text = "L"
                    rlbl(i).ForeColor = Renkler(2)
                Case 7
                    rlbl(i).Text = "E"
                    rlbl(i).ForeColor = Renkler(1)
                Case 8
                    rlbl(i).Text = "R"
                    rlbl(i).ForeColor = Renkler(0)
            End Select
        Next

    End Sub
    Private Sub butKapat_Click(sender As Object, e As EventArgs) Handles butKapat.Click
        Me.Close()
    End Sub

    Private Sub butÇözümüGöster_Click(sender As Object, e As EventArgs) Handles butÇözümüGöster.Click
        Application.DoEvents()
        frmÇözümüGöster.ShowDialog()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim IndexString As String = BelliAralıktaBirbirindenFarklıRasgeleSayıOluştur(0, 8)
        For i As Byte = 0 To 8
            rlbl(i).ForeColor = Renkler(Convert.ToByte(IndexString(i).ToString))
        Next
        'For i As Byte = 0 To 8
        '    Select Case rlbl(i).ForeColor
        '        Case Renkler(0)
        '            rlbl(i).ForeColor = Renkler(1)
        '        Case Renkler(1)
        '            rlbl(i).ForeColor = Renkler(2)
        '        Case Renkler(2)
        '            rlbl(i).ForeColor = Renkler(3)
        '        Case Renkler(3)
        '            rlbl(i).ForeColor = Renkler(4)
        '        Case Renkler(4)
        '            rlbl(i).ForeColor = Renkler(5)
        '        Case Renkler(5)
        '            rlbl(i).ForeColor = Renkler(6)
        '        Case Renkler(6)
        '            rlbl(i).ForeColor = Renkler(7)
        '        Case Renkler(7)
        '            rlbl(i).ForeColor = Renkler(8)
        '        Case Renkler(8)
        '            rlbl(i).ForeColor = Renkler(0)
        '    End Select
        'Next
    End Sub

    Private Sub frmTebrikler_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Timer1.Stop()
        If Oyun.DoğruÇözüldü = True Then
            For i As Byte = 0 To 8
                rlbl(i).Dispose()
            Next
        End If
    End Sub
End Class