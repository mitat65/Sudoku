Imports System.ComponentModel
Imports System.Data.SqlClient
Public Class frmÇözümüGöster
    Private Sub frmÇözümüGöster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        frmTebrikler.Hide()
        frmTebrikler.Close()
    End Sub
    Private Sub Çerçeve(ByRef nGrafik As System.Drawing.Graphics)
        Dim ÇerçeveGenişliği As Integer = 544
        Dim solBaşlangıçX As Integer = 24
        Dim üstBaşlangıçY As Integer = 24
        Dim parçaSayısı As Byte = 25
        Dim R(parçaSayısı - 1) As Byte
        Dim G(parçaSayısı - 1) As Byte
        Dim B(parçaSayısı - 1) As Byte
        For i As Integer = 0 To R.Count - 1
            R(i) = Math.Round((i + 1) * ((nFormRengi.R - nÇerçeveRengi.R) / parçaSayısı), 0)
        Next
        For i As Integer = 0 To G.Count - 1
            G(i) = Math.Round((i + 1) * ((nFormRengi.G - nÇerçeveRengi.G) / parçaSayısı), 0)
        Next
        For i As Integer = 0 To B.Count - 1
            B(i) = Math.Round((i + 1) * ((nFormRengi.B - nÇerçeveRengi.B) / parçaSayısı), 0)
        Next
        '---------------1----------------------------------------------------------------
        Dim X As Integer = solBaşlangıçX
        Dim Y As Integer = üstBaşlangıçY
        Dim Uzunluk As Integer = ÇerçeveGenişliği - üstBaşlangıçY

        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X - i, Y + +Uzunluk + i)
        Next
        '----------------------------2--------------------------------
        X = solBaşlangıçX
        Y = üstBaşlangıçY
        Uzunluk = ÇerçeveGenişliği - solBaşlangıçX

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X + Uzunluk + i, Y - i)
        Next
        '-----------------------------------13---------------------------------------------------------------
        X = ÇerçeveGenişliği
        Y = üstBaşlangıçY
        Uzunluk = ÇerçeveGenişliği - üstBaşlangıçY
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + i, Y + Uzunluk + i)
        Next
        '-----------------------------------------  --------------------------------
        X = solBaşlangıçX
        Y = ÇerçeveGenişliği
        Uzunluk = ÇerçeveGenişliği - solBaşlangıçX
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y + i, X + Uzunluk + i, Y + i)
        Next


    End Sub
    Private Sub TabloyuOluştur(sender As Object, e As PaintEventArgs, ByVal X As Integer, ByVal Y As Integer)
        Dim HücreWidth As Integer = 55
        Dim KolonAralığı As Integer = 3
        Dim ÇerçeveWidth As Byte = 8
        Dim TabloAralığı = 40
        Dim En As Integer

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

        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth, Y + ÇerçeveWidth, HücreWidth * 3, HücreWidth * 3)
        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2, Y + ÇerçeveWidth, HücreWidth * 3 + 1, HücreWidth * 3)

        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı, Y + ÇerçeveWidth + HücreWidth * 3 + KolonAralığı, HücreWidth * 3, HücreWidth * 3 - 1)

        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2, HücreWidth * 3, HücreWidth * 3 + 1)
        e.Graphics.FillRectangle(nBursh, X + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2, Y + ÇerçeveWidth + HücreWidth * 6 + KolonAralığı * 2, HücreWidth * 3 + 1, HücreWidth * 3 + 1)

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

    End Sub
    Private Sub frmÇözümüGöster_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        Tablo = e.Graphics
        Çerçeve(Tablo)
        TabloyuOluştur(sender, e, 26, 26)
        DoluSudokuyuTabloyaAktar(e)
    End Sub
    Private Sub DoluSudokuyuTabloyaAktar(e As PaintEventArgs)

        Dim K As String = ""
        Dim nFont As Font = New Font("Segoe UI", 22, FontStyle.Bold)
        Dim nBrushSabit As SolidBrush = New SolidBrush(Color.FromArgb(42, 58, 86))
        Dim nBrushDeğişen As SolidBrush = New SolidBrush(DeğişenRakamRengi)
        Dim ÇerçeveWidth As Byte = 8
        Dim HücreWidth As Integer = 55
        Dim KolonAralığı As Integer = 3
        Dim nKolonAralıkW As Integer = 0
        Dim nKolonAralıkH As Integer = 0

        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Oyun WHERE Id=" + Oyun.KayıtNo.ToString, Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Bağlantı.Open()
        Adaptör.Fill(Tablo)
        Bağlantı.Close()
        For i As Byte = 0 To 8
            If (i + 1) Mod 4 = 0 Then
                nKolonAralıkH += 1
            End If
            Select Case i
                Case 0
                    K = Tablo.Rows(0)("d1").ToString
                Case 1
                    K = Tablo.Rows(0)("d2").ToString
                Case 2
                    K = Tablo.Rows(0)("d3").ToString
                Case 3
                    K = Tablo.Rows(0)("d4").ToString
                Case 4
                    K = Tablo.Rows(0)("d5").ToString
                Case 5
                    K = Tablo.Rows(0)("d6").ToString
                Case 6
                    K = Tablo.Rows(0)("d7").ToString
                Case 7
                    K = Tablo.Rows(0)("d8").ToString
                Case 8
                    K = Tablo.Rows(0)("d9").ToString
            End Select
            For j As Byte = 0 To 8
                If (j + 1) Mod 4 = 0 Then
                    nKolonAralıkW += 1
                End If
                If sabitLBLler(i, j) = True Then
                    e.Graphics.DrawString(K(j).ToString, nFont, nBrushSabit, 26 + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, 26 + ÇerçeveWidth + HücreWidth * i + KolonAralığı * nKolonAralıkH + 5)
                Else
                    e.Graphics.DrawString(K(j).ToString, nFont, nBrushDeğişen, 26 + ÇerçeveWidth + 13 + HücreWidth * j + KolonAralığı * nKolonAralıkW, 26 + ÇerçeveWidth + HücreWidth * i + KolonAralığı * nKolonAralıkH + 5)
                End If
            Next
            nKolonAralıkW = 0

        Next
    End Sub
End Class