Imports System.Drawing.Printing
Imports System.Data.SqlClient
Public Class frmYazdır
    Dim HücreWidth As Integer = 55
    Dim KolonAralığı As Integer = 3
    Dim ÇerçeveWidth As Byte = 8
    Dim TabloAralığı = 40
    Dim En As Integer
    Dim ÜstYazdırıldı As Boolean = False
    Dim AltYazdırıldı As Boolean = False
    Dim üstY As Integer
    Dim altY As Integer
    Dim YazdırılanÖğelerString As String = ""
    Dim SayfaSayısı As Byte = 1

    Private Sub frmYazdır_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.Size = New Size(Screen.PrimaryScreen.WorkingArea.Width * (50 / 100), Screen.PrimaryScreen.WorkingArea.Height * (95 / 100))
        'Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) / 2, (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) / 2)
        If Oyun.OyunDurum = nOyunDurumu.Kullanıcı Then
            If Oyun.RakamSayısı = 0 Then
                chcTablo.Enabled = False
                chcTablo.Checked = False
            Else
                chcTablo.Enabled = True
                chcTablo.Checked = True

            End If
            chcBoşTablo.Enabled = True
            chcBoşTablo.Checked = True
            chcKolaySudoku.Enabled = False
            chcKolaySudoku.Checked = False
            chcOrtaSudoku.Enabled = False
            chcOrtaSudoku.Checked = False
            chcZorSudoku.Enabled = False
            chcZorSudoku.Checked = False
            chcÇözüm.Enabled = False
            chcÇözüm.Checked = False
        Else
            If YeniOyunİlkHalindenFarklı(Oyun.OyunSeviye) = True Then
                If Oyun.DoğruÇözüldü = True Then
                    chcTablo.Enabled = False
                    chcTablo.Checked = False
                Else
                    chcTablo.Enabled = True
                    chcTablo.Checked = True
                End If
            Else
                chcTablo.Enabled = False
                chcTablo.Checked = False
            End If
            chcBoşTablo.Enabled = True
            chcBoşTablo.Checked = True
            chcKolaySudoku.Enabled = True
            chcKolaySudoku.Checked = True
            chcOrtaSudoku.Enabled = True
            chcOrtaSudoku.Checked = True
            chcZorSudoku.Enabled = True
            chcZorSudoku.Checked = True
            chcÇözüm.Enabled = True
            chcÇözüm.Checked = True
        End If
        ÜstYazdırıldı = False
        AltYazdırıldı = False
        YazdırılanÖğelerString = ""
        SayfaSayısı = 1
        PageSetupDialog1.PageSettings.Landscape = False
        PageSetupDialog1.PageSettings.Margins = New Margins(50, 50, 50, 50)
        PrintPreviewControl1.Rows = 1
        PrintPreviewControl1.InvalidatePreview()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim nFont As Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Dim Fırça As SolidBrush = New SolidBrush(Color.Black)
        Dim Kalem As Pen = New Pen(Brushes.Black)
        üstY = e.MarginBounds.Top + (e.MarginBounds.Height - (((ÇerçeveWidth * 2 + HücreWidth * 9 + KolonAralığı * 2) * 2) + TabloAralığı)) / 2
        altY = üstY + ÇerçeveWidth * 2 + HücreWidth * 9 + KolonAralığı * 2 + TabloAralığı
        Dim nX As Integer = e.MarginBounds.Left + ((e.MarginBounds.Right - e.MarginBounds.Left) - (ÇerçeveWidth * 2 + HücreWidth * 9 + KolonAralığı * 2)) / 2
        lblSayfaSayısı.Text = SayfaSayısı.ToString
        If chcTablo.Checked = True And YazdırılanÖğelerString.IndexOf("0") = -1 Then
            TabloyuOluştur(sender, e, nX, üstY, 0)
            YazdırılanÖğelerString = "0"
            ÜstYazdırıldı = True
        End If
        If chcKolaySudoku.Checked = True And YazdırılanÖğelerString.IndexOf("1") = -1 Then
            If ÜstYazdırıldı = True Then
                TabloyuOluştur(sender, e, nX, altY, 1)
                AltYazdırıldı = True
            Else
                TabloyuOluştur(sender, e, nX, üstY, 1)
                ÜstYazdırıldı = True
            End If
            YazdırılanÖğelerString += "1"
        End If
        If chcOrtaSudoku.Checked = True And YazdırılanÖğelerString.IndexOf("2") = -1 Then
            If ÜstYazdırıldı = True And AltYazdırıldı = True Then
                ÜstYazdırıldı = False
                AltYazdırıldı = False
                PrintPreviewControl1.Rows += 1
                SayfaSayısı += 1
                lblSayfaSayısı.Text = SayfaSayısı.ToString
                e.HasMorePages = True
                Exit Sub
            ElseIf ÜstYazdırıldı = True Then
                TabloyuOluştur(sender, e, nX, altY, 2)
                AltYazdırıldı = True
            Else
                TabloyuOluştur(sender, e, nX, üstY, 2)
                ÜstYazdırıldı = True
            End If
            YazdırılanÖğelerString += "2"
        End If
        If chcZorSudoku.Checked = True And YazdırılanÖğelerString.IndexOf("3") = -1 Then
            If ÜstYazdırıldı = True And AltYazdırıldı = True Then
                ÜstYazdırıldı = False
                AltYazdırıldı = False
                SayfaSayısı += 1
                lblSayfaSayısı.Text = SayfaSayısı.ToString
                PrintPreviewControl1.Rows += 1
                e.HasMorePages = True
                Exit Sub
            ElseIf ÜstYazdırıldı = True Then
                TabloyuOluştur(sender, e, nX, altY, 3)
                AltYazdırıldı = True
            Else
                TabloyuOluştur(sender, e, nX, üstY, 3)
                ÜstYazdırıldı = True
            End If
            YazdırılanÖğelerString += "3"
        End If
        If chcÇözüm.Checked = True And YazdırılanÖğelerString.IndexOf("4") = -1 Then
            If ÜstYazdırıldı = True And AltYazdırıldı = True Then
                ÜstYazdırıldı = False
                AltYazdırıldı = False
                PrintPreviewControl1.Rows += 1
                SayfaSayısı += 1
                lblSayfaSayısı.Text = SayfaSayısı.ToString
                e.HasMorePages = True
                Exit Sub
            ElseIf ÜstYazdırıldı = True Then
                TabloyuOluştur(sender, e, nX, altY, 4)
                AltYazdırıldı = True
            Else
                TabloyuOluştur(sender, e, nX, üstY, 4)
                ÜstYazdırıldı = True
            End If
            YazdırılanÖğelerString += "4"
        End If
        If chcBoşTablo.Checked = True Then
            If ÜstYazdırıldı = True And AltYazdırıldı = True Then
                ÜstYazdırıldı = False
                AltYazdırıldı = False
                PrintPreviewControl1.Rows += 1
                SayfaSayısı += 1
                lblSayfaSayısı.Text = SayfaSayısı.ToString
                e.HasMorePages = True
                Exit Sub
            ElseIf ÜstYazdırıldı = True Then
                TabloyuOluştur(sender, e, nX, altY, 5)
                AltYazdırıldı = True
            Else
                TabloyuOluştur(sender, e, nX, üstY, 5)
                TabloyuOluştur(sender, e, nX, altY, 5)
                ÜstYazdırıldı = True
            End If
        End If
    End Sub
    Private Sub TabloyuOluştur(sender As Object, e As PrintPageEventArgs, ByVal X As Integer, ByVal Y As Integer, ByVal Öğe As nYazdırılacakÖğeler)
        En = ÇerçeveWidth * 2 + HücreWidth * 9 + KolonAralığı * 2

        Dim nBursh As New SolidBrush(Color.FromArgb(211, 227, 255))
        Dim nBurshRakam As New SolidBrush(Color.FromArgb(0, 58, 86))

        Dim nFont As Font = New Font("Segoe UI", 22, FontStyle.Bold)
        Dim nFontBaşlık As Font = New Font("Segoe UI", 14, FontStyle.Bold)

        Dim Kalem As Pen = New Pen(Color.FromArgb(0, 58, 86))
        Dim K As String = ""
        Dim nRakam As String = ""
        For i As Byte = 0 To ÇerçeveWidth - 1
            e.Graphics.DrawLine(Kalem, X + i, Y + i, X + i, Y + En - i)
            e.Graphics.DrawLine(Kalem, X + i, Y + i, X - i + En, Y + i)
            e.Graphics.DrawLine(Kalem, X + En - i, Y + i, X + En - i, Y + En - i)
            e.Graphics.DrawLine(Kalem, X + i, Y - i + En, X - i + En, Y + En - i)
        Next
        For i As Integer = 0 To KolonAralığı - 1
            e.Graphics.DrawLine(Kalem, X, Y + ÇerçeveWidth + HücreWidth * 3 + i, X + En, Y + ÇerçeveWidth + HücreWidth * 3 + i)
            e.Graphics.DrawLine(Kalem, X, Y + ÇerçeveWidth + HücreWidth * 6 + i + KolonAralığı, X + En, Y + ÇerçeveWidth + HücreWidth * 6 + i + KolonAralığı)
            e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth + HücreWidth * 3 + i, Y, X + ÇerçeveWidth + HücreWidth * 3 + i, Y + En)
            e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth + HücreWidth * 6 + i + KolonAralığı, Y, X + ÇerçeveWidth + HücreWidth * 6 + i + KolonAralığı, Y + En)
        Next

        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth, Y + ÇerçeveWidth - 1, HücreWidth * 3 - 1, HücreWidth * 3)
        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2 - 1, Y + ÇerçeveWidth - 1, HücreWidth * 3 + 1, HücreWidth * 3)

        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı, Y + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı - 1, HücreWidth * 3 - 1, HücreWidth * 3 - 1)

        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2, HücreWidth * 3 - 1, HücreWidth * 3 - 1)
        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2 - 1, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2, HücreWidth * 3 + 1, HücreWidth * 3 + 1)

        e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth, X + En, Y + ÇerçeveWidth + HücreWidth)
        e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 2, X + En, Y + ÇerçeveWidth + HücreWidth * 2)

        e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 4 + KolonAralığı, X + En, Y + ÇerçeveWidth + HücreWidth * 4 + KolonAralığı)
        e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 5 + KolonAralığı, X + En, Y + ÇerçeveWidth + HücreWidth * 5 + KolonAralığı)

        e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 7 + KolonAralığı * 2, X + En, Y + ÇerçeveWidth + HücreWidth * 7 + KolonAralığı * 2)
        e.Graphics.DrawLine(Kalem, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 8 + KolonAralığı * 2, X + En, Y + ÇerçeveWidth + HücreWidth * 8 + KolonAralığı * 2)

        e.Graphics.DrawLine(Kalem, X + HücreWidth + ÇerçeveWidth, Y + ÇerçeveWidth - 1, X + HücreWidth + ÇerçeveWidth, Y + En - ÇerçeveWidth)
        e.Graphics.DrawLine(Kalem, X + HücreWidth * 2 + ÇerçeveWidth, Y + ÇerçeveWidth - 1, X + HücreWidth * 2 + ÇerçeveWidth, Y + En - ÇerçeveWidth)

        e.Graphics.DrawLine(Kalem, X + HücreWidth * 4 + ÇerçeveWidth + KolonAralığı, Y + ÇerçeveWidth - 1, X + HücreWidth * 4 + ÇerçeveWidth + KolonAralığı, Y + En - ÇerçeveWidth)
        e.Graphics.DrawLine(Kalem, X + HücreWidth * 5 + ÇerçeveWidth + KolonAralığı, Y + ÇerçeveWidth - 1, X + HücreWidth * 5 + ÇerçeveWidth + KolonAralığı, Y + En - ÇerçeveWidth)

        e.Graphics.DrawLine(Kalem, X + HücreWidth * 7 + ÇerçeveWidth + KolonAralığı * 2, Y + ÇerçeveWidth - 1, X + HücreWidth * 7 + ÇerçeveWidth + KolonAralığı * 2, Y + En - ÇerçeveWidth)
        e.Graphics.DrawLine(Kalem, X + HücreWidth * 8 + ÇerçeveWidth + KolonAralığı * 2, Y + ÇerçeveWidth - 1, X + HücreWidth * 8 + ÇerçeveWidth + KolonAralığı * 2, Y + En - ÇerçeveWidth)
        Dim nKolonAralıkW As Integer = 0
        Dim nKolonAralıkH As Integer = 0
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Oyun WHERE Id=" + Oyun.KayıtNo.ToString, Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Bağlantı.Open()
        Adaptör.Fill(Tablo)
        Bağlantı.Close()
        Select Case Öğe
            Case 0
                e.Graphics.DrawString("TABLO", nFontBaşlık, nBurshRakam, X, Y - 24)
                For i As Byte = 0 To 8
                    If (i + 1) Mod 4 = 0 Then
                        nKolonAralıkH += 1
                    End If
                    For j As Byte = 0 To 8
                        If (j + 1) Mod 4 = 0 Then
                            nKolonAralıkW += 1
                        End If
                        e.Graphics.DrawString(lbl(i, j).Text, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * i + KolonAralığı * nKolonAralıkH + 5)
                    Next
                    nKolonAralıkW = 0
                Next
            Case 1
                e.Graphics.DrawString("KOLAY SUDOKU", nFontBaşlık, nBurshRakam, X, Y - 24)

                K = Tablo.Rows(0)("k1").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + 5)
                Next

                K = Tablo.Rows(0)("k2").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth + 5)
                Next

                K = Tablo.Rows(0)("k3").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 2 + 5)
                Next

                K = Tablo.Rows(0)("k4").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("k5").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 4 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("k6").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 5 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("k7").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("k8").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 7 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("k9").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 8 + KolonAralığı * 2 + 5)
                Next
            Case 2
                e.Graphics.DrawString("ORTA SUDOKU", nFontBaşlık, nBurshRakam, X, Y - 24)
                K = Tablo.Rows(0)("o1").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + 5)
                Next

                K = Tablo.Rows(0)("o2").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth + 5)
                Next

                K = Tablo.Rows(0)("o3").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 2 + 5)
                Next

                K = Tablo.Rows(0)("o4").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("o5").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 4 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("o6").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 5 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("o7").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("o8").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 7 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("o9").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 8 + KolonAralığı * 2 + 5)
                Next
            Case 3
                e.Graphics.DrawString("ZOR SUDOKU", nFontBaşlık, nBurshRakam, X, Y - 24)
                K = Tablo.Rows(0)("z1").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + 5)
                Next

                K = Tablo.Rows(0)("z2").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth + 5)
                Next

                K = Tablo.Rows(0)("z3").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 2 + 5)
                Next

                K = Tablo.Rows(0)("z4").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("z5").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 4 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("z6").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 5 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("z7").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("z8").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 7 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("z9").ToString
                K = DokuzaYuvarla(K)
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    nRakam = If(K(j).ToString = "0", "", K(j).ToString)
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(nRakam, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 8 + KolonAralığı * 2 + 5)
                Next
            Case 4
                e.Graphics.DrawString("ÇÖZÜM", nFontBaşlık, nBurshRakam, X, Y - 24)
                K = Tablo.Rows(0)("d1").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + 5)
                Next

                K = Tablo.Rows(0)("d2").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth + 5)
                Next

                K = Tablo.Rows(0)("d3").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 2 + 5)
                Next

                K = Tablo.Rows(0)("d4").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("d5").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 4 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("d6").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 5 + KolonAralığı + 5)
                Next

                K = Tablo.Rows(0)("d7").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("d8").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 7 + KolonAralığı * 2 + 5)
                Next

                K = Tablo.Rows(0)("d9").ToString
                nKolonAralıkW = 0
                For j As Byte = 0 To 8
                    If (j + 1) Mod 4 = 0 Then nKolonAralıkW += 1
                    e.Graphics.DrawString(K(j).ToString, nFont, nBurshRakam, X + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, Y + ÇerçeveWidth + HücreWidth * 8 + KolonAralığı * 2 + 5)
                Next
            Case Else
                e.Graphics.DrawString("BOŞ TABLO", nFontBaşlık, nBurshRakam, X, Y - 24)
        End Select
    End Sub

    Private Sub butYenile_Click(sender As Object, e As EventArgs) Handles butYenile.Click
        ÜstYazdırıldı = False
        AltYazdırıldı = False
        YazdırılanÖğelerString = ""
        SayfaSayısı = 1
        PrintPreviewControl1.InvalidatePreview()
    End Sub
    Private Sub ÖğelerinDurumu()
        Dim Index As Byte = 0
        If chcTablo.Checked = True Then
            Index += 1
        End If
        If chcKolaySudoku.Checked = True Then
            Index += 1
        End If
        If chcOrtaSudoku.Checked = True Then
            Index += 1
        End If
        If chcZorSudoku.Checked = True Then
            Index += 1
        End If
        If chcÇözüm.Checked = True Then
            Index += 1
        End If
        If chcBoşTablo.Checked = True Then
            Index += 1
        End If
        If Index = 0 Then
            butYazdır.Enabled = False
        Else
            butYazdır.Enabled = True
        End If

    End Sub

    Private Sub chcTablo_CheckedChanged(sender As Object, e As EventArgs) Handles chcTablo.CheckedChanged
        ÖğelerinDurumu()
    End Sub

    Private Sub chcKolaySudoku_CheckedChanged(sender As Object, e As EventArgs) Handles chcKolaySudoku.CheckedChanged
        ÖğelerinDurumu()
    End Sub

    Private Sub chcOrtaSudoku_CheckedChanged(sender As Object, e As EventArgs) Handles chcOrtaSudoku.CheckedChanged
        ÖğelerinDurumu()
    End Sub

    Private Sub chcZorSudoku_CheckedChanged(sender As Object, e As EventArgs) Handles chcZorSudoku.CheckedChanged
        ÖğelerinDurumu()
    End Sub

    Private Sub chcÇözüm_CheckedChanged(sender As Object, e As EventArgs) Handles chcÇözüm.CheckedChanged
        ÖğelerinDurumu()
    End Sub

    Private Sub chcBoşTablo_CheckedChanged(sender As Object, e As EventArgs) Handles chcBoşTablo.CheckedChanged
        ÖğelerinDurumu()
    End Sub

    Private Sub butYazdır_Click(sender As Object, e As EventArgs) Handles butYazdır.Click
        Dim Seçim As DialogResult = PrintDialog1.ShowDialog
        If Seçim = DialogResult.OK Then
            ÜstYazdırıldı = False
            AltYazdırıldı = False
            YazdırılanÖğelerString = ""
            SayfaSayısı = 1
            PrintDocument1.Print()
            Me.Close()
        End If

    End Sub
End Class