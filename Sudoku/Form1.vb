Imports System.ComponentModel
Imports System.Data.SqlClient
Public Class Form1
    Dim dy As Byte = 60
    Dim silinenRakam As Byte = 0
    Dim AynıRakamlarınRengi As Color = Color.FromArgb(215, 132, 143)
    Dim seçiliKutuRengi As Color = Color.FromArgb(255, 240, 112)
    Dim IGIndex As Integer = -1
    Dim rakamHafıza As New ArrayList
    Dim sabitFont As Font = New Font("Segoe UI", 22, FontStyle.Bold)
    Dim değişenFont As Font
    Dim DosyaYol As String
    Dim BitmapÇerçeve As Bitmap
    Dim ProgramİlkAçıldı As Boolean = True
    Private Sub Form1_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Me.Hide()
        FileClose(1)
        FileClose(2)
        FileClose(3)
        For i As Integer = 0 To 8
            For j As Integer = 0 To 8
                lbl(i, j).Dispose()
            Next
        Next
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Bağlantı = New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Sudoku.mdf;Integrated Security=True")
        Try
            Bağlantı.Open()
        Catch ex As sqlException
            MessageBox.Show(ex.Message)
        Finally
            Bağlantı.Close()
        End Try

        Dim Komut As SqlCommand = New SqlCommand("SELECT COUNT(KayıtNO) FROM [Kayıt No]", Bağlantı)
        Bağlantı.Open()
        Dim KayıtSayısı As Integer = Komut.ExecuteScalar

        If KayıtSayısı = 0 Then
            KayıtNo = 0
        Else
            Dim Tablo As New DataTable
            Dim nKomut As SqlCommand = New SqlCommand("SELECT * FROM [Kayıt No] WHERE Id=1", Bağlantı)
            Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(nKomut)
            Adaptör.Fill(Tablo)
            KayıtNo = Convert.ToInt32(Tablo.Rows(0)("KayıtNo").ToString)
        End If
        Bağlantı.Close()


        nFormRengi = Me.BackColor

        BitmapÇerçeve = New Bitmap(pnlÇerçeve.Width, pnlÇerçeve.Height)
        Tablo = Graphics.FromImage(BitmapÇerçeve)
        Çerçeve(Tablo)
        pnlÇerçeve.BackgroundImage = BitmapÇerçeve
        değişenFont = Label11.Font
        lblKayıtNo.Text = ""
        TabloyuOluştur()
        BeşKolonuRenklendir()
        tspOyunuYenidenBaşlat.Enabled = False
        tspAnaOyunuYenidenBaşlat.Enabled = False
        tspOyunuKaydet.Enabled = False
        tspAnaOyunuKaydet.Enabled = False
        tspİleriAl.Enabled = False
        tspGeriAl.Enabled = False
        tspAnaGeriAl.Enabled = False
        tspAnaİleriAl.Enabled = False
        tspTabloyuTemizle.Enabled = False
        tspAnaTabloyuTemizle.Enabled = False
        tspSudokuyuÇöz.Enabled = False
        tspAnaSudokuyuÇöz.Enabled = False
        cmbSeviye.SelectedIndex = 0
        Oyun.OyunDurum = nOyunDurumu.Kullanıcı
        Oyun.RakamSayısı = 0
        Oyun.Hafıza = False
        Oyun.SeçilenSeviye = nSeviye.Kolay
        Oyun.KayıtNo = 0
        Oyun.OyunSeviye = 3
        Saniye = 0
        Dakika = 0
        Saat = 0
        Işaretleyici.Rakam = 0
        Işaretleyici.EskiRenk = Label1.BackColor
        Işaretleyici.SeçiliReng = Color.FromArgb(255, 240, 112)
        Işaretleyici.EskiSeçiliRakam = 0
        geçerliLBL.Satır = 10
        geçerliLBL.Sütun = 10
        Hata.HataRengi = Color.FromArgb(255, 60, 60)
        Hata.HataOluştu = False
        lbl(0, 0).Select()
        tspDuraklat.Enabled = False
        tspSıfırla.Enabled = False
    End Sub
    Private Sub TabloyuOluştur()
        Dim başlangıçLeft As Integer = 11
        Dim başlangıçTop As Integer = 12
        Dim txtHeight As Integer = 56
        Dim txtWidth As Integer = 56
        Dim lblWidth As Byte = txtWidth
        Dim lblHeight As Byte = txtHeight
        Dim nLeft As Integer = başlangıçLeft
        Dim nTop As Integer = başlangıçTop
        Dim Boşluk As Integer = 4
        Dim Index As Integer = 0
        lbl = New Label(8, 8) {}
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                lbl(i, j) = New Label()
            Next
        Next
        For i As Byte = 0 To 8
            If i > 0 Then
                If i Mod 3 = 0 Then
                    nTop += txtHeight + Boşluk
                    nLeft = başlangıçLeft
                Else
                    nTop += txtHeight + 1
                    nLeft = başlangıçLeft
                End If
            End If
            For j As Byte = 0 To 8
                Panel1.Controls.Add(lbl(i, j))
                lbl(i, j).Name = i.ToString + j.ToString
                lbl(i, j).Location = New Point(nLeft, nTop)
                lbl(i, j).Size = New Size(lblWidth, lblHeight)
                lbl(i, j).BorderStyle = BorderStyle.None
                lbl(i, j).TextAlign = ContentAlignment.MiddleCenter
                lbl(i, j).BackColor = Color.White
                lbl(i, j).ForeColor = DeğişenRakamRengi
                lbl(i, j).Font = değişenFont
                AddHandler lbl(i, j).Click, AddressOf lbl_Click
                AddHandler lbl(i, j).TextChanged, AddressOf lbl_TextChanged
                If (j + 1) Mod 3 = 0 Then
                    nLeft += txtWidth + Boşluk
                Else
                    nLeft += txtWidth + 1
                End If
            Next
        Next
    End Sub
    Private Sub LBLiUygunRrengeÇevir()
        If Işaretleyici.Rakam > 0 Then
            If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text <> "" Then
                If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = Işaretleyici.Rakam Then
                    lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor = AynıRakamlarınRengi
                Else
                    LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
                End If
            Else
                LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
            End If
        Else
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
    End Sub
    Private Sub lbl_Click(sender As Object, e As EventArgs)
        If YordamıEsGeç = True Then Exit Sub
        Dim Kontrol As Label = CType(sender, Label)
        Dim G As String = Kontrol.Name
        Dim nSatır As Byte = Convert.ToByte(G(0).ToString)
        Dim nSütun As Byte = Convert.ToByte(G(1).ToString)
        Dim afa As Integer = geçerliLBL.yeniRakam
        If Hata.HataOluştu = True Then
            If Not ((Hata.Hücre1.Satır = nSatır And Hata.Hücre1.Sütun = nSütun) Or (Hata.Hücre2.Satır = nSatır And Hata.Hücre2.Sütun = nSütun)) Then
                Exit Sub
            End If
        End If
        Dim HareketliRakamlarıGörüntüle As Boolean = False
        Dim nPoint As Point
        If nSatır = 8 Or nSatır = 7 Then
            nPoint = New Point(Panel1.Left + lbl(nSatır, nSütun).Left - (pnlRakamlar.Width - lbl(nSatır, nSütun).Width) / 2, Panel1.Top + lbl(nSatır, nSütun).Top - pnlRakamlar.Height + 1)
        Else
            nPoint = New Point(Panel1.Left + lbl(nSatır, nSütun).Left - (pnlRakamlar.Width - lbl(nSatır, nSütun).Width) / 2, Panel1.Top + lbl(nSatır, nSütun).Bottom - 1)
        End If
        If Oyun.OyunDurum = nOyunDurumu.YeniOyun Then
            If sabitLBLler(nSatır, nSütun) = True Then
                If geçerliLBL.Seçildi = True Then
                    LBLiUygunRrengeÇevir()
                    pnlRakamlar.Visible = False
                    geçerliLBL.Seçildi = False
                End If
            Else
                If geçerliLBL.Seçildi = False Then
                    lbl(nSatır, nSütun).BackColor = seçiliKutuRengi
                    HareketliRakamlarıGörüntüle = True
                    geçerliLBL.Satır = nSatır
                    geçerliLBL.Sütun = nSütun
                    geçerliLBL.Seçildi = True
                Else
                    If geçerliLBL.Satır = nSatır And geçerliLBL.Sütun = nSütun Then
                        LBLiUygunRrengeÇevir()
                        geçerliLBL.Seçildi = False
                        pnlRakamlar.Visible = False
                    Else
                        LBLiUygunRrengeÇevir()
                        lbl(nSatır, nSütun).BackColor = seçiliKutuRengi
                        HareketliRakamlarıGörüntüle = True
                        geçerliLBL.Satır = nSatır
                        geçerliLBL.Sütun = nSütun
                    End If
                End If
            End If
        Else
            If geçerliLBL.Seçildi = False Then
                lbl(nSatır, nSütun).BackColor = seçiliKutuRengi
                HareketliRakamlarıGörüntüle = True
                geçerliLBL.Satır = nSatır
                geçerliLBL.Sütun = nSütun
                geçerliLBL.Seçildi = True

            Else
                If geçerliLBL.Satır = nSatır And geçerliLBL.Sütun = nSütun Then
                    LBLiUygunRrengeÇevir()
                    geçerliLBL.Seçildi = False
                    pnlRakamlar.Visible = False
                Else
                    LBLiUygunRrengeÇevir()
                    lbl(nSatır, nSütun).BackColor = seçiliKutuRengi
                    HareketliRakamlarıGörüntüle = True
                    geçerliLBL.Satır = nSatır
                    geçerliLBL.Sütun = nSütun
                End If
            End If
        End If
        If HareketliRakamlarıGörüntüle = True Then
            pnlRakamlar.Location = nPoint
            pnlRakamlar.Visible = True
            HareketliRakamlardanFalseOlanlarıTrueYap()
            If lbl(nSatır, nSütun).Text = "" Then
                butSil.Enabled = False
            Else
                HareketliRakamıFalseYap(lbl(nSatır, nSütun).Text)
            End If
        Else
            pnlRakamlar.Visible = False
        End If
    End Sub
    Private Sub HareketliRakamlardanFalseOlanlarıTrueYap()
        If butBir.Enabled = False Then butBir.Enabled = True
        If butİki.Enabled = False Then butİki.Enabled = True
        If butÜç.Enabled = False Then butÜç.Enabled = True
        If butDört.Enabled = False Then butDört.Enabled = True
        If butBeş.Enabled = False Then butBeş.Enabled = True
        If butAltı.Enabled = False Then butAltı.Enabled = True
        If butYedi.Enabled = False Then butYedi.Enabled = True
        If butSekiz.Enabled = False Then butSekiz.Enabled = True
        If butDokuz.Enabled = False Then butDokuz.Enabled = True
        If butSil.Enabled = False Then butSil.Enabled = True
    End Sub
    Private Sub HareketliRakamıFalseYap(ByVal nRakam As String)
        Select Case nRakam
            Case "1"
                butBir.Enabled = False
            Case "2"
                butİki.Enabled = False
            Case "3"
                butÜç.Enabled = False
            Case "4"
                butDört.Enabled = False
            Case "5"
                butBeş.Enabled = False
            Case "6"
                butAltı.Enabled = False
            Case "7"
                butYedi.Enabled = False
            Case "8"
                butSekiz.Enabled = False
            Case "9"
                butDokuz.Enabled = False
        End Select
    End Sub
    Private Sub YandakiRakamıFalseYap(ByVal nRakam As Byte)
        Select Case nRakam
            Case 1
                Label1.Enabled = False
            Case 2
                Label2.Enabled = False
            Case 3
                Label3.Enabled = False
            Case 4
                Label4.Enabled = False
            Case 5
                Label5.Enabled = False
            Case 6
                Label6.Enabled = False
            Case 7
                Label7.Enabled = False
            Case 8
                Label8.Enabled = False
            Case 9
                Label9.Enabled = False
        End Select
    End Sub
    Private Sub YandakiRakamıTrueYap(ByVal nRakam As Byte)
        Select Case nRakam
            Case 1
                Label1.Enabled = True
            Case 2
                Label2.Enabled = True
            Case 3
                Label3.Enabled = True
            Case 4
                Label4.Enabled = True
            Case 5
                Label5.Enabled = True
            Case 6
                Label6.Enabled = True
            Case 7
                Label7.Enabled = True
            Case 8
                Label8.Enabled = True
            Case 9
                Label9.Enabled = True
        End Select
    End Sub
    Private Function İşaretleyiciIsFalse(ByVal nRakam As Byte) As Boolean
        Select Case nRakam
            Case 1
                If Label1.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 2
                If Label2.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 3
                If Label3.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 4
                If Label4.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 5
                If Label5.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 6
                If Label6.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 7
                If Label7.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 8
                If Label8.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case 9
                If Label9.Enabled = False Then
                    Return True
                Else
                    Return False
                End If
            Case Else
                Return True
        End Select
    End Function
    Private Sub lbl_TextChanged(sender As Object, e As EventArgs)
        If YordamıEsGeç = True Then Exit Sub
        If geçerliLBL.eskiRakamTXT = "" Then
            Oyun.RakamSayısı += 1
        End If
        If geçerliLBL.yeniRakamTXT = "" Then
            Oyun.RakamSayısı -= 1
        End If
        If geçerliLBL.eskiRakamTXT = "" Then
            If RakamHerKolondaVar(geçerliLBL.yeniRakam) = True Then
                YandakiRakamıFalseYap(geçerliLBL.yeniRakam)
                If Işaretleyici.Rakam = geçerliLBL.yeniRakam Then
                    IşaretleyiciyiEskiRengeÇevir(geçerliLBL.yeniRakam)
                    Işaretleyici.Rakam = 0
                    Işaretleyici.EskiSeçiliRakam = 0
                    TümKutularıOrjinalRengeÇevir()
                End If
            Else
                If Işaretleyici.Rakam = geçerliLBL.yeniRakam Then
                    lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor = AynıRakamlarınRengi
                End If
            End If
        ElseIf geçerliLBL.yeniRakamTXT = "" Then
            If RakamHerKolondaVar(geçerliLBL.eskiRakam) = True Then
                YandakiRakamıFalseYap(geçerliLBL.eskiRakam)
                If Işaretleyici.Rakam = geçerliLBL.eskiRakam Then
                    IşaretleyiciyiEskiRengeÇevir(geçerliLBL.eskiRakam)
                    Işaretleyici.Rakam = 0
                    Işaretleyici.EskiSeçiliRakam = 0
                    TümKutularıOrjinalRengeÇevir()
                End If
            Else
                If İşaretleyiciIsFalse(geçerliLBL.eskiRakam) = True Then
                    YandakiRakamıTrueYap(geçerliLBL.eskiRakam)
                End If
                If Işaretleyici.Rakam = geçerliLBL.eskiRakam Then
                    LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
                End If
            End If
        Else
            If RakamHerKolondaVar(geçerliLBL.eskiRakam) = True Then
                YandakiRakamıFalseYap(geçerliLBL.eskiRakam)
                If Işaretleyici.Rakam = geçerliLBL.eskiRakam Then
                    IşaretleyiciyiEskiRengeÇevir(geçerliLBL.eskiRakam)
                    Işaretleyici.Rakam = 0
                    Işaretleyici.EskiSeçiliRakam = 0
                    TümKutularıOrjinalRengeÇevir()
                End If
            Else
                If İşaretleyiciIsFalse(geçerliLBL.eskiRakam) = True Then
                    YandakiRakamıTrueYap(geçerliLBL.eskiRakam)
                End If
            End If
            If RakamHerKolondaVar(geçerliLBL.yeniRakam) = True Then
                YandakiRakamıFalseYap(geçerliLBL.yeniRakam)
                If Işaretleyici.Rakam = geçerliLBL.yeniRakam Then
                    IşaretleyiciyiEskiRengeÇevir(geçerliLBL.yeniRakam)
                    Işaretleyici.Rakam = 0
                    Işaretleyici.EskiSeçiliRakam = 0
                    TümKutularıOrjinalRengeÇevir()
                End If
            Else
                If Işaretleyici.Rakam = geçerliLBL.yeniRakam Then
                    lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor = AynıRakamlarınRengi
                End If
            End If
        End If
        If Oyun.OyunDurum = nOyunDurumu.YeniOyun Then
            If YeniOyunİlkHalindenFarklı(Oyun.OyunSeviye) Then
                tspOyunuYenidenBaşlat.Enabled = True
                tspAnaOyunuYenidenBaşlat.Enabled = True
            Else
                tspOyunuYenidenBaşlat.Enabled = False
                tspAnaOyunuYenidenBaşlat.Enabled = False
            End If
            If HafızaDolu = False Then
                If Oyun.RakamSayısı = 0 Or Oyun.RakamSayısı = 81 Then
                    tspOyunuKaydet.Enabled = False
                    tspAnaOyunuKaydet.Enabled = False
                Else
                    tspOyunuKaydet.Enabled = True
                    tspAnaOyunuKaydet.Enabled = True
                End If
            Else
                If TabloİleHafızaFarklı() = True Then
                    tspOyunuKaydet.Enabled = True
                    tspAnaOyunuKaydet.Enabled = True
                    tspKaydedilenOyunuAç.Enabled = True
                    tspAnaKaydedilenOyunuAç.Enabled = True
                Else
                    tspOyunuKaydet.Enabled = False
                    tspAnaOyunuKaydet.Enabled = False
                    tspKaydedilenOyunuAç.Enabled = False
                    tspAnaKaydedilenOyunuAç.Enabled = False
                End If
            End If
        Else
            If Oyun.Hafıza = True Then
                If TabloİleHafızaFarklı() = True Then
                    tspOyunuKaydet.Enabled = True
                    tspAnaOyunuKaydet.Enabled = True
                    tspOyunuYenidenBaşlat.Enabled = True
                    tspAnaOyunuYenidenBaşlat.Enabled = True
                    tspKaydedilenOyunuAç.Enabled = True
                    tspAnaKaydedilenOyunuAç.Enabled = True
                Else
                    tspOyunuYenidenBaşlat.Enabled = False
                    tspAnaOyunuYenidenBaşlat.Enabled = False
                    tspOyunuKaydet.Enabled = False
                    tspAnaOyunuKaydet.Enabled = False
                    tspKaydedilenOyunuAç.Enabled = False
                    tspAnaKaydedilenOyunuAç.Enabled = False
                End If
            Else
                If Oyun.RakamSayısı > 0 Then
                    tspOyunuKaydet.Enabled = True
                    tspAnaOyunuKaydet.Enabled = True
                Else
                    tspOyunuKaydet.Enabled = False
                    tspAnaOyunuKaydet.Enabled = False
                End If
            End If
        End If
        If Oyun.OyunDurum = nOyunDurumu.Kullanıcı And Oyun.RakamSayısı > 0 And Oyun.RakamSayısı < 81 Then
            tspSudokuyuÇöz.Enabled = True
            tspAnaSudokuyuÇöz.Enabled = True
        Else
            tspSudokuyuÇöz.Enabled = False
            tspAnaSudokuyuÇöz.Enabled = False
        End If
        If Oyun.RakamSayısı > 0 Then
            tspTabloyuTemizle.Enabled = True
            tspAnaTabloyuTemizle.Enabled = True
        Else
            tspTabloyuTemizle.Enabled = False
            tspAnaTabloyuTemizle.Enabled = False
        End If
        If Oyun.RakamSayısı = 81 Then
            tspOyunuKaydet.Enabled = False
            tspAnaOyunuKaydet.Enabled = False
        Else
            If TabloİleHafızaFarklı() = True Then
                tspOyunuKaydet.Enabled = True
                tspAnaOyunuKaydet.Enabled = True
            Else
                tspOyunuKaydet.Enabled = False
                tspAnaOyunuKaydet.Enabled = False
            End If
        End If
        HatalıRakamlarıİşaretle()

        If Oyun.RakamSayısı = 81 Then
            Timer1.Stop()
            tspBaşlat.Enabled = False
            tspDuraklat.Enabled = False
            tspSıfırla.Enabled = False
            If SudokuDoğruDizilmiş() = True Then
                YordamıEsGeç = True
                Oyun.DoğruÇözüldü = True
                tspOyunuKaydet.Enabled = False
                tspAnaOyunuKaydet.Enabled = False
                tspOyunuYenidenBaşlat.Enabled = False
                tspAnaOyunuYenidenBaşlat.Enabled = False
                tspOyunuKaydet.Enabled = False
                tspAnaOyunuKaydet.Enabled = False
                LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
                lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = geçerliLBL.yeniRakamTXT
                frmTebrikler.ShowDialog()
            Else
                Oyun.DoğruÇözüldü = False
                frmTebrikler.ShowDialog()
                Timer1.Start()
            End If
        End If

    End Sub
    Private Function TablodaRakamVar(ByVal nRakam As Byte) As Boolean
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If lbl(i, j).Text = nRakam.ToString Then
                    Return True
                End If
            Next
        Next
        Return False
    End Function
    Private Sub BeşKolonuRenklendir()
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If (j >= 0 And j <= 2 And ((i >= 0 And i <= 2) Or (i >= 6))) Or ((j >= 3 And j <= 5) And (i >= 3 And i <= 5)) Or (j >= 6 And (i >= 6 Or i <= 2)) Then
                    lbl(i, j).BackColor = BeşKolonRenk
                End If
            Next
        Next
    End Sub

    Private Sub KolaySudokuyuLBLlereYaz(ByVal nKayıtNo As Integer)
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Oyun WHERE Id=" + nKayıtNo.ToString, Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Adaptör.Fill(Tablo)
        Dim RakamSayısı = 0
        Dim K As String = Tablo.Rows(0)("k1").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(0, j).Text = ""
                lbl(0, j).ForeColor = DeğişenRakamRengi
                lbl(0, j).Font = değişenFont
                sabitLBLler(0, j) = False
            Else
                lbl(0, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(0, j).ForeColor = SabitRakamRengi
                lbl(0, j).Font = sabitFont
                sabitLBLler(0, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k2").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(1, j).Text = ""
                lbl(1, j).ForeColor = DeğişenRakamRengi
                lbl(1, j).Font = değişenFont
                sabitLBLler(1, j) = False
            Else
                lbl(1, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(1, j).ForeColor = SabitRakamRengi
                lbl(1, j).Font = sabitFont
                sabitLBLler(1, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k3").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(2, j).Text = ""
                lbl(2, j).ForeColor = DeğişenRakamRengi
                lbl(2, j).Font = değişenFont
                sabitLBLler(2, j) = False
            Else
                lbl(2, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(2, j).ForeColor = SabitRakamRengi
                lbl(2, j).Font = sabitFont
                sabitLBLler(2, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k4").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(3, j).Text = ""
                lbl(3, j).ForeColor = DeğişenRakamRengi
                lbl(3, j).Font = değişenFont
                sabitLBLler(3, j) = False
            Else
                lbl(3, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(3, j).ForeColor = SabitRakamRengi
                lbl(3, j).Font = sabitFont
                sabitLBLler(3, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k5").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(4, j).Text = ""
                lbl(4, j).ForeColor = DeğişenRakamRengi
                lbl(4, j).Font = değişenFont
                sabitLBLler(4, j) = False
            Else
                lbl(4, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(4, j).ForeColor = SabitRakamRengi
                lbl(4, j).Font = sabitFont
                sabitLBLler(4, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k6").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(5, j).Text = ""
                lbl(5, j).ForeColor = DeğişenRakamRengi
                lbl(5, j).Font = değişenFont
                sabitLBLler(5, j) = False
            Else
                lbl(5, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(5, j).ForeColor = SabitRakamRengi
                lbl(5, j).Font = sabitFont
                sabitLBLler(5, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k7").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(6, j).Text = ""
                lbl(6, j).ForeColor = DeğişenRakamRengi
                lbl(6, j).Font = değişenFont
                sabitLBLler(6, j) = False
            Else
                lbl(6, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(6, j).ForeColor = SabitRakamRengi
                lbl(6, j).Font = sabitFont
                sabitLBLler(6, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k8").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(7, j).Text = ""
                lbl(7, j).ForeColor = DeğişenRakamRengi
                lbl(7, j).Font = değişenFont
                sabitLBLler(7, j) = False
            Else
                lbl(7, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(7, j).ForeColor = SabitRakamRengi
                lbl(7, j).Font = sabitFont
                sabitLBLler(7, j) = True
            End If
        Next

        K = Tablo.Rows(0)("k9").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(8, j).Text = ""
                lbl(8, j).ForeColor = DeğişenRakamRengi
                lbl(8, j).Font = değişenFont
                sabitLBLler(8, j) = False
            Else
                lbl(8, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(8, j).ForeColor = SabitRakamRengi
                lbl(8, j).Font = sabitFont
                sabitLBLler(8, j) = True
            End If
        Next
        Oyun.RakamSayısı = RakamSayısı
    End Sub
    Private Sub OrtaSudokuyuLBLlereYaz(ByVal nKayıtNo As Integer)
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Oyun WHERE Id=" + nKayıtNo.ToString, Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Adaptör.Fill(Tablo)
        Dim RakamSayısı = 0
        Dim K As String = Tablo.Rows(0)("o1").ToString
        K = DokuzaYuvarla(K)

        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(0, j).Text = ""
                lbl(0, j).ForeColor = DeğişenRakamRengi
                lbl(0, j).Font = değişenFont
                sabitLBLler(0, j) = False
            Else
                lbl(0, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(0, j).ForeColor = SabitRakamRengi
                lbl(0, j).Font = sabitFont
                sabitLBLler(0, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o2").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(1, j).Text = ""
                lbl(1, j).ForeColor = DeğişenRakamRengi
                lbl(1, j).Font = değişenFont
                sabitLBLler(1, j) = False
            Else
                lbl(1, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(1, j).ForeColor = SabitRakamRengi
                lbl(1, j).Font = sabitFont
                sabitLBLler(1, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o3").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(2, j).Text = ""
                lbl(2, j).ForeColor = DeğişenRakamRengi
                lbl(2, j).Font = değişenFont
                sabitLBLler(2, j) = False
            Else
                lbl(2, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(2, j).ForeColor = SabitRakamRengi
                lbl(2, j).Font = sabitFont
                sabitLBLler(2, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o4").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(3, j).Text = ""
                lbl(3, j).ForeColor = DeğişenRakamRengi
                lbl(3, j).Font = değişenFont
                sabitLBLler(3, j) = False
            Else
                lbl(3, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(3, j).ForeColor = SabitRakamRengi
                lbl(3, j).Font = sabitFont
                sabitLBLler(3, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o5").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(4, j).Text = ""
                lbl(4, j).ForeColor = DeğişenRakamRengi
                lbl(4, j).Font = değişenFont
                sabitLBLler(4, j) = False
            Else
                lbl(4, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(4, j).ForeColor = SabitRakamRengi
                lbl(4, j).Font = sabitFont
                sabitLBLler(4, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o6").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(5, j).Text = ""
                lbl(5, j).ForeColor = DeğişenRakamRengi
                lbl(5, j).Font = değişenFont
                sabitLBLler(5, j) = False
            Else
                lbl(5, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(5, j).ForeColor = SabitRakamRengi
                lbl(5, j).Font = sabitFont
                sabitLBLler(5, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o7").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(6, j).Text = ""
                lbl(6, j).ForeColor = DeğişenRakamRengi
                lbl(6, j).Font = değişenFont
                sabitLBLler(6, j) = False
            Else
                lbl(6, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(6, j).ForeColor = SabitRakamRengi
                lbl(6, j).Font = sabitFont
                sabitLBLler(6, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o8").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(7, j).Text = ""
                lbl(7, j).ForeColor = DeğişenRakamRengi
                lbl(7, j).Font = değişenFont
                sabitLBLler(7, j) = False
            Else
                lbl(7, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(7, j).ForeColor = SabitRakamRengi
                lbl(7, j).Font = sabitFont
                sabitLBLler(7, j) = True
            End If
        Next

        K = Tablo.Rows(0)("o9").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(8, j).Text = ""
                lbl(8, j).ForeColor = DeğişenRakamRengi
                lbl(8, j).Font = değişenFont
                sabitLBLler(8, j) = False
            Else
                lbl(8, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(8, j).ForeColor = SabitRakamRengi
                lbl(8, j).Font = sabitFont
                sabitLBLler(8, j) = True
            End If
        Next
        Oyun.RakamSayısı = RakamSayısı
    End Sub
    Private Sub ZorSudokuyuLBLlereYaz(ByVal nKayıtNo As Integer)
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Oyun WHERE Id=" + nKayıtNo.ToString, Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Adaptör.Fill(Tablo)
        Dim RakamSayısı = 0
        Dim K As String = Tablo.Rows(0)("z1").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(0, j).Text = ""
                lbl(0, j).ForeColor = DeğişenRakamRengi
                lbl(0, j).Font = değişenFont
                sabitLBLler(0, j) = False
            Else
                lbl(0, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(0, j).ForeColor = SabitRakamRengi
                lbl(0, j).Font = sabitFont
                sabitLBLler(0, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z2").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(1, j).Text = ""
                lbl(1, j).ForeColor = DeğişenRakamRengi
                lbl(1, j).Font = değişenFont
                sabitLBLler(1, j) = False
            Else
                lbl(1, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(1, j).ForeColor = SabitRakamRengi
                lbl(1, j).Font = sabitFont
                sabitLBLler(1, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z3").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(2, j).Text = ""
                lbl(2, j).ForeColor = DeğişenRakamRengi
                lbl(2, j).Font = değişenFont
                sabitLBLler(2, j) = False
            Else
                lbl(2, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(2, j).ForeColor = SabitRakamRengi
                lbl(2, j).Font = sabitFont
                sabitLBLler(2, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z4").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(3, j).Text = ""
                lbl(3, j).ForeColor = DeğişenRakamRengi
                lbl(3, j).Font = değişenFont
                sabitLBLler(3, j) = False
            Else
                lbl(3, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(3, j).ForeColor = SabitRakamRengi
                lbl(3, j).Font = sabitFont
                sabitLBLler(3, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z5").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(4, j).Text = ""
                lbl(4, j).ForeColor = DeğişenRakamRengi
                lbl(4, j).Font = değişenFont
                sabitLBLler(4, j) = False
            Else
                lbl(4, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(4, j).ForeColor = SabitRakamRengi
                lbl(4, j).Font = sabitFont
                sabitLBLler(4, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z6").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(5, j).Text = ""
                lbl(5, j).ForeColor = DeğişenRakamRengi
                lbl(5, j).Font = değişenFont
                sabitLBLler(5, j) = False
            Else
                lbl(5, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(5, j).ForeColor = SabitRakamRengi
                lbl(5, j).Font = sabitFont
                sabitLBLler(5, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z7").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(6, j).Text = ""
                lbl(6, j).ForeColor = DeğişenRakamRengi
                lbl(6, j).Font = değişenFont
                sabitLBLler(6, j) = False
            Else
                lbl(6, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(6, j).ForeColor = SabitRakamRengi
                lbl(6, j).Font = sabitFont
                sabitLBLler(6, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z8").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(7, j).Text = ""
                lbl(7, j).ForeColor = DeğişenRakamRengi
                lbl(7, j).Font = değişenFont
                sabitLBLler(7, j) = False
            Else
                lbl(7, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(7, j).ForeColor = SabitRakamRengi
                lbl(7, j).Font = sabitFont
                sabitLBLler(7, j) = True
            End If
        Next

        K = Tablo.Rows(0)("z9").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(8, j).Text = ""
                lbl(8, j).ForeColor = DeğişenRakamRengi
                lbl(8, j).Font = değişenFont
                sabitLBLler(8, j) = False
            Else
                lbl(8, j).Text = K(j).ToString
                RakamSayısı += 1
                lbl(8, j).ForeColor = SabitRakamRengi
                lbl(8, j).Font = sabitFont
                sabitLBLler(8, j) = True
            End If
        Next
        Oyun.RakamSayısı = RakamSayısı
    End Sub
    Private Sub YeniOyunBaşlat()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        If (Oyun.OyunDurum = nOyunDurumu.YeniOyun And Oyun.DoğruÇözüldü = False) Or (Oyun.OyunDurum = nOyunDurumu.Kullanıcı And Oyun.RakamSayısı > 0 And Oyun.DoğruÇözüldü = False) Then
            Dim Seçim As DialogResult = MessageBox.Show("Yeni bir '" + cmbSeviye.Text + "' oyun başlatılsın mı?", "Yeni OyunBaşlatma", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If Seçim = DialogResult.No Then
                Exit Sub
            End If
        End If
        TümKutularıOrjinalRengeÇevir()
        rakamHafıza = New ArrayList
        IGIndex = -1
        tspGeriAl.Enabled = False
        tspİleriAl.Enabled = False
        tspAnaGeriAl.Enabled = False
        tspAnaİleriAl.Enabled = False
        tspTabloyuTemizle.Enabled = True
        tspAnaTabloyuTemizle.Enabled = True
        tspSudokuyuÇöz.Enabled = False
        tspAnaSudokuyuÇöz.Enabled = False
        tspOyunuKaydet.Enabled = True
        tspAnaOyunuKaydet.Enabled = True
        Oyun.Hafıza = False
        If Işaretleyici.Rakam > 0 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
        HatalarıKaldır()
        If KayıtNo < 1000 Then
            KayıtNo += 1
        Else
            KayıtNo = 1
        End If
        Oyun.KayıtNo = KayıtNo
        YordamıEsGeç = True '------------------------------------------
        Dim Komut As SqlCommand = New SqlCommand("SELECT COUNT(KayıtNO) FROM [Kayıt No]", Bağlantı)
        Bağlantı.Open()
        Dim KayıtSayısı As Integer = Komut.ExecuteScalar
        If KayıtSayısı = 0 Then
            Dim nKomut As SqlCommand = New SqlCommand("INSERT INTO [Kayıt No] (Id,KayıtNo) VALUES (1," + KayıtNo.ToString + ")", Bağlantı)
            nKomut.ExecuteNonQuery()
        Else
            Dim mKomut As SqlCommand = New SqlCommand("UPDATE [Kayıt No] SET Kayıtno=" + KayıtNo.ToString + " WHERE Id=1", Bağlantı)
            mKomut.ExecuteNonQuery()
        End If
        Bağlantı.Close()

        If Oyun.SeçilenSeviye = nSeviye.Kolay Then
            Oyun.OyunSeviye = nSeviye.Kolay
            KolaySudokuyuLBLlereYaz(Oyun.KayıtNo)
        ElseIf Oyun.SeçilenSeviye = nSeviye.Orta Then
            Oyun.OyunSeviye = nSeviye.Orta
            OrtaSudokuyuLBLlereYaz(Oyun.KayıtNo)
        Else
            Oyun.OyunSeviye = nSeviye.Zor
            ZorSudokuyuLBLlereYaz(Oyun.KayıtNo)
        End If
        lblKayıtNo.Text = "Kayıt No : " + Oyun.KayıtNo.ToString
        For i As Byte = 1 To 9
            If RakamHerKolondaVar(i) = True Then
                YandakiRakamıFalseYap(i)
            Else
                YandakiRakamıTrueYap(i)
            End If
        Next
        Oyun.DoğruÇözüldü = False
        YordamıEsGeç = False '---------------------------------------------
        Oyun.OyunDurum = nOyunDurumu.YeniOyun
        Timer1.Stop()
        Saat = 0
        Dakika = 0
        Saniye = 0
        lblSaat.Text = "00:00:00"
        tspBaşlat.Enabled = False
        tspDuraklat.Enabled = True
        tspSıfırla.Enabled = False
        Timer1.Start()
    End Sub
    Private Sub YandakiRakamlarınEnabletleriniTrueYap()
        Label1.Enabled = True
        Label2.Enabled = True
        Label3.Enabled = True
        Label4.Enabled = True
        Label5.Enabled = True
        Label6.Enabled = True
        Label7.Enabled = True
        Label8.Enabled = True
        Label9.Enabled = True
    End Sub
    Public Sub Çerçeve(ByRef nGrafik As System.Drawing.Graphics)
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
        '---------------1----------------------------------
        'Dim X As Integer = Label1.Left
        'Dim Y As Integer = Label1.Top
        Dim X As Integer = 26
        Dim Y As Integer = Label1.Top - pnlÇerçeve.Top
        Dim Uzunluk As Integer = Label9.Bottom - Label1.Top

        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X - i, Y + +Uzunluk + i)
        Next
        '----------------------------2--------------------------------
        'X = Label1.Left
        'Y = Label1.Top
        X = 26
        Y = Label1.Top - pnlÇerçeve.Top
        Uzunluk = Label1.Width

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X + Uzunluk - i, Y - i)
        Next
        '---------------------------3-------------------------------------
        X = Panel1.Left - pnlÇerçeve.Left
        Y = Panel1.Top - pnlÇerçeve.Top
        Uzunluk = Label1.Top - Panel1.Top

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X - i, Y + Uzunluk - i)
        Next
        '-------------------------------4------------------------------------
        X = Panel1.Left - pnlÇerçeve.Left
        Y = Panel3.Top - pnlÇerçeve.Top + Panel3.Height
        Uzunluk = Panel3.Left - Panel1.Left

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X + Uzunluk - i, Y - i)
        Next
        '------------------------------------5------------------------------
        X = Panel3.Left - pnlÇerçeve.Left
        Y = Panel3.Top - pnlÇerçeve.Top
        Uzunluk = Panel3.Height

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X - i, Y + Uzunluk - i)
        Next
        '-------------6---------------------------------------------------------------
        X = Panel3.Left - pnlÇerçeve.Left
        Y = Panel3.Top - pnlÇerçeve.Top
        Uzunluk = Panel3.Width

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X + Uzunluk + i, Y - i)
        Next
        '-----------------------------------7---------------------------------------------------------------
        X = Panel3.Right - pnlÇerçeve.Left
        Y = Panel3.Top - pnlÇerçeve.Top
        Uzunluk = Panel3.Height
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + i, Y + +Uzunluk - i)
        Next
        '----------------------------8--------------------------------
        X = Panel3.Right - pnlÇerçeve.Left
        Y = Panel1.Top - pnlÇerçeve.Top
        Uzunluk = Panel4.Left - Panel3.Right

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + Uzunluk - i, Y - i)
        Next
        '---------------------------9-------------------------------------
        X = Panel4.Left - pnlÇerçeve.Left
        Y = Panel4.Top - pnlÇerçeve.Top
        Uzunluk = Panel4.Height

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X - i, Y + Uzunluk - i)
        Next
        '-------------10---------------------------------------------------------------
        X = Panel4.Left - pnlÇerçeve.Left
        Y = Panel4.Top - pnlÇerçeve.Top
        Uzunluk = Panel4.Width

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y - i, X + Uzunluk + i, Y - i)
        Next
        '-----------------------------------11---------------------------------------------------------------
        X = Panel4.Right - pnlÇerçeve.Left
        Y = Panel4.Top - pnlÇerçeve.Top
        Uzunluk = Panel4.Height
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + i, Y + +Uzunluk - i)
        Next
        '----------------------------12--------------------------------
        X = Panel4.Right - pnlÇerçeve.Left
        Y = Panel1.Top - pnlÇerçeve.Top
        Uzunluk = Panel1.Right - Panel4.Right

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + Uzunluk + i, Y - i)
        Next

        '-----------------------------------13---------------------------------------------------------------
        X = Panel1.Right - pnlÇerçeve.Left
        Y = Panel1.Top - pnlÇerçeve.Top
        Uzunluk = Panel2.Top - Panel1.Top
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + i, Y + Uzunluk - i)
        Next

        '----------------------------14--------------------------------
        X = Panel1.Right - pnlÇerçeve.Left
        Y = Panel2.Top - pnlÇerçeve.Top
        Uzunluk = Panel2.Width - 3

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + Uzunluk + i, Y - i)
        Next

        '-----------------------------------15---------------------------------------------------------------
        X = Panel2.Right - pnlÇerçeve.Left
        Y = Panel2.Top - pnlÇerçeve.Top
        Uzunluk = Panel2.Height
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y - i, X + i, Y + +Uzunluk + i)
        Next

        '----------------------------16--------------------------------
        X = Panel2.Left - pnlÇerçeve.Left
        Y = Panel2.Bottom - pnlÇerçeve.Top
        Uzunluk = Panel2.Width

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y + i, X + i + Uzunluk, Y + i)
        Next

        '-----------------------------------17---------------------------------------------------------------
        X = Panel1.Right - pnlÇerçeve.Left
        Y = Panel2.Bottom - pnlÇerçeve.Top
        Uzunluk = Panel1.Bottom - Panel2.Bottom
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X + i, Y + i, X + i, Y + +Uzunluk + i)
        Next
        '----------------------------18--------------------------------
        X = Label9.Left - pnlÇerçeve.Left
        Y = Label9.Bottom - pnlÇerçeve.Top
        Uzunluk = Label9.Width

        For i As Integer = parçaSayısı - 1 To 0 Step -1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y + i, X + Uzunluk - i, Y + i)
        Next

        X = Panel1.Left - pnlÇerçeve.Left
        Y = Label9.Bottom - pnlÇerçeve.Top
        Uzunluk = Panel1.Bottom - Label9.Bottom

        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y + i, X - i, Y + +Uzunluk + i)
        Next
        '-------------------------------------------------------------------------------------------------------------------
        X = Panel1.Left - pnlÇerçeve.Left
        Y = Panel1.Bottom - pnlÇerçeve.Top
        Uzunluk = Panel1.Width
        For i As Integer = 0 To parçaSayısı - 1
            Dim nPen As Pen = New Pen(Color.FromArgb(nFormRengi.R - R(i), nFormRengi.G - G(i), nFormRengi.B - B(i)))
            nGrafik.DrawLine(nPen, X - i, Y + i, X + Uzunluk + i, Y + i)
        Next
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Saniye = 59 Then
            Saniye = 0
            If Dakika = 59 Then
                Dakika = 0
                Saat += 1
            Else
                Dakika += 1
            End If
        Else
            Saniye += 1
        End If
        Dim nSaniye As String = ""
        Dim nDakika As String = ""
        Dim nSaat As String = ""

        If Saniye <= 9 Then
            nSaniye = "0" + Saniye.ToString
        Else
            nSaniye = Saniye.ToString
        End If

        If Dakika <= 9 Then
            nDakika = "0" + Dakika.ToString
        Else
            nDakika = Dakika.ToString
        End If

        If Saat <= 9 Then
            nSaat = "0" + Saat.ToString
        Else
            nSaat = Saat.ToString
        End If
        GeçenSüre = nSaat + ":" + nDakika + ":" + nSaniye
        lblSaat.Text = GeçenSüre

    End Sub
    Private Function LBLKutusunuOrjinalRenginiVer(ByVal nSatır As Byte, ByVal nSütun As Byte) As Color
        If (nSütun >= 0 And nSütun <= 2 And ((nSatır >= 0 And nSatır <= 2) Or (nSatır >= 6))) Or ((nSütun >= 3 And nSütun <= 5) And (nSatır >= 3 And nSatır <= 5)) Or (nSütun >= 6 And (nSatır >= 6 Or nSatır <= 2)) Then
            Return BeşKolonRenk
        Else
            Return Color.White
        End If
    End Function
    Private Sub LBLKutusunuOrjinalRengineÇevir(ByVal nSatır As Byte, ByVal nSütun As Byte)
        If (nSütun >= 0 And nSütun <= 2 And ((nSatır >= 0 And nSatır <= 2) Or (nSatır >= 6))) Or ((nSütun >= 3 And nSütun <= 5) And (nSatır >= 3 And nSatır <= 5)) Or (nSütun >= 6 And (nSatır >= 6 Or nSatır <= 2)) Then
            lbl(nSatır, nSütun).BackColor = BeşKolonRenk
        Else
            lbl(nSatır, nSütun).BackColor = Color.White
        End If
    End Sub
    Private Sub RedoDizisiniOluştur(ByVal nSatır As Byte, ByVal nSütun As Byte, ByVal ÖncekiTxt As String, geçerliTxt As String)
        Dim Hücre As nIleriGeri
        If IGIndex = -1 Then
            Hücre = New nIleriGeri(ÖncekiTxt, nSatır, nSütun)
            rakamHafıza.Add(Hücre)
        Else
            If rakamHafıza.Count - 1 > IGIndex Then
                For i As Integer = rakamHafıza.Count - 1 To IGIndex Step -1
                    rakamHafıza.RemoveAt(i)
                Next
            End If
            If rakamHafıza.Count > 0 Then
                If lbl(nSatır, nSütun).Text <> ÖncekiTxt Then
                    Hücre = New nIleriGeri(ÖncekiTxt, nSatır, nSütun)
                    rakamHafıza.Add(Hücre)
                End If
            Else
                Hücre = New nIleriGeri(ÖncekiTxt, nSatır, nSütun)
                rakamHafıza.Add(Hücre)
            End If
        End If
        Hücre = New nIleriGeri(geçerliTxt, nSatır, nSütun)
        rakamHafıza.Add(Hücre)
        IGIndex = rakamHafıza.Count - 1
        tspGeriAl.Enabled = True
        tspİleriAl.Enabled = False
        tspAnaGeriAl.Enabled = True
        tspAnaİleriAl.Enabled = False
    End Sub
    Private Sub butBir_Click(sender As Object, e As EventArgs) Handles butBir.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 1
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "1"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butİki_Click(sender As Object, e As EventArgs) Handles butİki.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 2
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "2"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butÜç_Click(sender As Object, e As EventArgs) Handles butÜç.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 3
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "3"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butDört_Click(sender As Object, e As EventArgs) Handles butDört.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 4
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "4"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butBeş_Click(sender As Object, e As EventArgs) Handles butBeş.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 5
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "5"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub

    Private Sub butAltı_Click(sender As Object, e As EventArgs) Handles butAltı.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 6
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "6"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butYedi_Click(sender As Object, e As EventArgs) Handles butYedi.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 7
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "7"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        pnlRakamlar.Visible = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butSekiz_Click(sender As Object, e As EventArgs) Handles butSekiz.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 8
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "8"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butDokuz_Click(sender As Object, e As EventArgs) Handles butDokuz.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "" Then
            geçerliLBL.eskiRakamTXT = ""
            geçerliLBL.eskiRakam = 0
        Else
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
        End If
        geçerliLBL.yeniRakam = 9
        geçerliLBL.yeniRakamTXT = geçerliLBL.yeniRakam.ToString
        lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = "9"
        RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
        If Oyun.DoğruÇözüldü = True Then
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
    End Sub
    Private Sub butSil_Click(sender As Object, e As EventArgs) Handles butSil.Click
        pnlRakamlar.Visible = False
        geçerliLBL.Seçildi = False

        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text <> "" Then
            silinenRakam = Convert.ToByte(lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text)
            geçerliLBL.eskiRakamTXT = lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text
            geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
            geçerliLBL.yeniRakam = 0
            geçerliLBL.yeniRakamTXT = ""
            lbl(geçerliLBL.Satır, geçerliLBL.Sütun).Text = ""
            RedoDizisiniOluştur(geçerliLBL.Satır, geçerliLBL.Sütun, geçerliLBL.eskiRakamTXT, geçerliLBL.yeniRakamTXT)
            If Oyun.DoğruÇözüldü = True Then
                rakamHafıza = New ArrayList
                IGIndex = -1
                tspGeriAl.Enabled = False
                tspİleriAl.Enabled = False
                tspAnaGeriAl.Enabled = False
                tspAnaİleriAl.Enabled = False
            End If
        End If
        If lbl(geçerliLBL.Satır, geçerliLBL.Sütun).BackColor <> AynıRakamlarınRengi Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
        End If
    End Sub
    Private Sub RakamıTümKolonlardaİşaretle(ByVal nRakam As Byte)
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If lbl(i, j).Text = nRakam.ToString Then
                    lbl(i, j).BackColor = AynıRakamlarınRengi
                End If
            Next
        Next
    End Sub
    Private Sub IşaretleyiciyiEskiRengeÇevir(ByVal nRakam As Byte)
        Select Case nRakam
            Case 1
                Label1.BackColor = Işaretleyici.EskiRenk
            Case 2
                Label2.BackColor = Işaretleyici.EskiRenk
            Case 3
                Label3.BackColor = Işaretleyici.EskiRenk
            Case 4
                Label4.BackColor = Işaretleyici.EskiRenk
            Case 5
                Label5.BackColor = Işaretleyici.EskiRenk
            Case 6
                Label6.BackColor = Işaretleyici.EskiRenk
            Case 7
                Label7.BackColor = Işaretleyici.EskiRenk
            Case 8
                Label8.BackColor = Işaretleyici.EskiRenk
            Case 9
                Label9.BackColor = Işaretleyici.EskiRenk
        End Select
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(1) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 1 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 1
        TümKutularıOrjinalRengeÇevir()
        If Label1.BackColor = Işaretleyici.EskiRenk Then
            Label1.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 1
            RakamıTümKolonlardaİşaretle(1)
        Else
            Label1.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(2) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 2 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 2
        TümKutularıOrjinalRengeÇevir()
        If Label2.BackColor = Işaretleyici.EskiRenk Then
            Label2.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 2
            RakamıTümKolonlardaİşaretle(2)
        Else
            Label2.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(3) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 3 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 3
        TümKutularıOrjinalRengeÇevir()
        If Label3.BackColor = Işaretleyici.EskiRenk Then
            Label3.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 3
            RakamıTümKolonlardaİşaretle(3)
        Else
            Label3.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(4) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 4 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 4
        TümKutularıOrjinalRengeÇevir()
        If Label4.BackColor = Işaretleyici.EskiRenk Then
            Label4.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 4
            RakamıTümKolonlardaİşaretle(4)
        Else
            Label4.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(5) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 5 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 5
        TümKutularıOrjinalRengeÇevir()
        If Label5.BackColor = Işaretleyici.EskiRenk Then
            Label5.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 5
            RakamıTümKolonlardaİşaretle(5)
        Else
            Label5.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(6) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 6 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 6
        TümKutularıOrjinalRengeÇevir()
        If Label6.BackColor = Işaretleyici.EskiRenk Then
            Label6.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 6
            RakamıTümKolonlardaİşaretle(6)
        Else
            Label6.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(7) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 7 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 7
        TümKutularıOrjinalRengeÇevir()
        If Label7.BackColor = Işaretleyici.EskiRenk Then
            Label7.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 7
            RakamıTümKolonlardaİşaretle(7)
        Else
            Label7.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(8) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 8 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 8
        TümKutularıOrjinalRengeÇevir()
        If Label8.BackColor = Işaretleyici.EskiRenk Then
            Label8.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 8
            RakamıTümKolonlardaİşaretle(8)
        Else
            Label8.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        'If TablodaRakamVar(9) = False Then Exit Sub
        If Işaretleyici.EskiSeçiliRakam > 0 And Işaretleyici.Rakam <> 9 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
        End If
        Işaretleyici.Rakam = 9
        TümKutularıOrjinalRengeÇevir()
        If Label9.BackColor = Işaretleyici.EskiRenk Then
            Label9.BackColor = Işaretleyici.SeçiliReng
            Işaretleyici.EskiSeçiliRakam = 9
            RakamıTümKolonlardaİşaretle(9)
        Else
            Label9.BackColor = Işaretleyici.EskiRenk
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
    End Sub
    Private Sub TümKutularıOrjinalRengeÇevir()
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                LBLKutusunuOrjinalRengineÇevir(i, j)
            Next
        Next
    End Sub
    Private Function RakamHerKolondaVar(ByVal nRakam As Byte) As Boolean
        Dim Index As Byte = 0
        Dim SonDögüdenÇık As Boolean = False
        For i As Byte = 0 To 2
            For j As Byte = 0 To 2
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 0 To 2
            For j As Byte = 3 To 5
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 0 To 2
            For j As Byte = 6 To 8
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 3 To 5
            For j As Byte = 0 To 2
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 3 To 5
            For j As Byte = 3 To 5
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 3 To 5
            For j As Byte = 6 To 8
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 6 To 8
            For j As Byte = 0 To 2
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 6 To 8
            For j As Byte = 3 To 5
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next

        SonDögüdenÇık = False
        For i As Byte = 6 To 8
            For j As Byte = 6 To 8
                If lbl(i, j).Text = nRakam.ToString Then
                    Index += 1
                    SonDögüdenÇık = True
                    Exit For
                End If
            Next
            If SonDögüdenÇık = True Then Exit For
        Next
        If Index = 9 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub GeriAl()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        IGIndex -= 1
        Dim Hücre As nIleriGeri = rakamHafıza(IGIndex)
        If lbl(Hücre.Satır, Hücre.Sütun).Text = Hücre.Rakam Then
            If IGIndex > 0 Then
                IGIndex -= 1
                Hücre = rakamHafıza(IGIndex)
                If lbl(Hücre.Satır, Hücre.Sütun).Text = "" Then
                    geçerliLBL.eskiRakamTXT = ""
                    geçerliLBL.eskiRakam = 0
                Else
                    geçerliLBL.eskiRakamTXT = lbl(Hücre.Satır, Hücre.Sütun).Text
                    geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
                End If
                If Hücre.Rakam = "" Then
                    geçerliLBL.yeniRakamTXT = ""
                    geçerliLBL.yeniRakam = 0
                Else
                    geçerliLBL.yeniRakamTXT = Hücre.Rakam
                    geçerliLBL.yeniRakam = Convert.ToByte(geçerliLBL.yeniRakamTXT)
                End If
                geçerliLBL.Satır = Hücre.Satır
                geçerliLBL.Sütun = Hücre.Sütun
                lbl(Hücre.Satır, Hücre.Sütun).Text = Hücre.Rakam
            End If
        Else
            Hücre = rakamHafıza(IGIndex)
            If lbl(Hücre.Satır, Hücre.Sütun).Text = "" Then
                geçerliLBL.eskiRakamTXT = ""
                geçerliLBL.eskiRakam = 0
            Else
                geçerliLBL.eskiRakamTXT = lbl(Hücre.Satır, Hücre.Sütun).Text
                geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
            End If
            If Hücre.Rakam = "" Then
                geçerliLBL.yeniRakamTXT = ""
                geçerliLBL.yeniRakam = 0
            Else
                geçerliLBL.yeniRakamTXT = Hücre.Rakam
                geçerliLBL.yeniRakam = Convert.ToByte(geçerliLBL.yeniRakamTXT)
            End If
            geçerliLBL.Satır = Hücre.Satır
            geçerliLBL.Sütun = Hücre.Sütun
            lbl(Hücre.Satır, Hücre.Sütun).Text = Hücre.Rakam
        End If
        If IGIndex = 0 Then
            tspGeriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
        End If
        tspİleriAl.Enabled = True
        tspAnaİleriAl.Enabled = True
    End Sub
    Private Sub tspGeriAl_Click(sender As Object, e As EventArgs) Handles tspGeriAl.Click
        GeriAl()
    End Sub
    Private Sub İleriAl()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        IGIndex += 1
        Dim Hücre As nIleriGeri = rakamHafıza(IGIndex)
        If lbl(Hücre.Satır, Hücre.Sütun).Text = Hücre.Rakam Then
            If IGIndex < rakamHafıza.Count - 1 Then
                IGIndex += 1
                Hücre = rakamHafıza(IGIndex)
                If lbl(Hücre.Satır, Hücre.Sütun).Text = "" Then
                    geçerliLBL.eskiRakamTXT = ""
                    geçerliLBL.eskiRakam = 0
                Else
                    geçerliLBL.eskiRakamTXT = lbl(Hücre.Satır, Hücre.Sütun).Text
                    geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
                End If
                If Hücre.Rakam = "" Then
                    geçerliLBL.yeniRakamTXT = ""
                    geçerliLBL.yeniRakam = 0
                Else
                    geçerliLBL.yeniRakamTXT = Hücre.Rakam
                    geçerliLBL.yeniRakam = Convert.ToByte(geçerliLBL.yeniRakamTXT)
                End If
                geçerliLBL.Satır = Hücre.Satır
                geçerliLBL.Sütun = Hücre.Sütun
                lbl(Hücre.Satır, Hücre.Sütun).Text = Hücre.Rakam
            End If
        Else
            Hücre = rakamHafıza(IGIndex)
            If lbl(Hücre.Satır, Hücre.Sütun).Text = "" Then
                geçerliLBL.eskiRakamTXT = ""
                geçerliLBL.eskiRakam = 0
            Else
                geçerliLBL.eskiRakamTXT = lbl(Hücre.Satır, Hücre.Sütun).Text
                geçerliLBL.eskiRakam = Convert.ToByte(geçerliLBL.eskiRakamTXT)
            End If
            If Hücre.Rakam = "" Then
                geçerliLBL.yeniRakamTXT = ""
                geçerliLBL.yeniRakam = 0
            Else
                geçerliLBL.yeniRakamTXT = Hücre.Rakam
                geçerliLBL.yeniRakam = Convert.ToByte(geçerliLBL.yeniRakamTXT)
            End If
            geçerliLBL.Satır = Hücre.Satır
            geçerliLBL.Sütun = Hücre.Sütun
            lbl(Hücre.Satır, Hücre.Sütun).Text = Hücre.Rakam
        End If
        If IGIndex = rakamHafıza.Count - 1 Then
            tspİleriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
        End If
        tspGeriAl.Enabled = True
        tspAnaGeriAl.Enabled = True
    End Sub
    Private Sub tspİleriAl_Click(sender As Object, e As EventArgs) Handles tspİleriAl.Click
        İleriAl()
    End Sub
    Private Sub HatalıRakamlarıİşaretle()
        Timer2.Stop()
        If Hata.HataOluştu = True Then
            If Işaretleyici.Rakam > 0 Then
                If lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).Text = Işaretleyici.Rakam.ToString Then
                    lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = AynıRakamlarınRengi
                Else
                    lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.Hücre1.BackColor
                End If
                If lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).Text = Işaretleyici.Rakam.ToString Then
                    lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = AynıRakamlarınRengi
                Else
                    lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.Hücre2.BackColor
                End If
            Else
                lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.Hücre1.BackColor
                lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.Hücre2.BackColor
            End If
        End If
        Hata.HataOluştu = False
        For i As Byte = 0 To 8
            For j As Byte = 0 To 7
                For j2 As Byte = j + 1 To 8
                    If lbl(i, j).Text <> "" And lbl(i, j).Text = lbl(i, j2).Text Then
                        Hata.Hücre1.Rakam = lbl(i, j).Text
                        Hata.Hücre1.Satır = i
                        Hata.Hücre1.Sütun = j
                        Hata.Hücre2.Rakam = lbl(i, j2).Text
                        Hata.Hücre2.Satır = i
                        Hata.Hücre2.Sütun = j2
                        Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(i, j2)
                        Hata.HataOluştu = True
                        Exit For
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
            If Hata.HataOluştu = True Then Exit For
        Next
        '--------------------------------------------------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For j As Byte = 0 To 8
                For i As Byte = 0 To 7
                    For i2 As Byte = i + 1 To 8
                        If lbl(i, j).Text <> "" And lbl(i, j).Text = lbl(i2, j).Text Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre2.Rakam = lbl(i2, j).Text
                            Hata.Hücre2.Satır = i2
                            Hata.Hücre2.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(i2, j)
                            Hata.HataOluştu = True
                            Exit For
                        End If
                    Next
                    If Hata.HataOluştu = True Then Exit For
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 1. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 0 To 2
                For j As Byte = 0 To 2
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 0 To 2
                                For sü As Byte = 0 To 2
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 2. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 0 To 2
                For j As Byte = 3 To 5
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 0 To 2
                                For sü As Byte = 3 To 5
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 3. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 0 To 2
                For j As Byte = 6 To 8
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 0 To 2
                                For sü As Byte = 6 To 8
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 4. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 3 To 5
                For j As Byte = 0 To 2
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 3 To 5
                                For sü As Byte = 0 To 2
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 5. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 3 To 5
                For j As Byte = 3 To 5
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 3 To 5
                                For sü As Byte = 3 To 5
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 6. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 3 To 5
                For j As Byte = 6 To 8
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 3 To 5
                                For sü As Byte = 6 To 8
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 7. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 6 To 8
                For j As Byte = 0 To 2
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 6 To 8
                                For sü As Byte = 0 To 2
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 8. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 6 To 8
                For j As Byte = 3 To 5
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 6 To 8
                                For sü As Byte = 3 To 5
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        '-------------------------- 9. Kolon --------------------------------------------------------------
        If Hata.HataOluştu = False Then
            For i As Byte = 6 To 8
                For j As Byte = 6 To 8
                    If lbl(i, j).Text <> "" Then
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Hata.Hücre1.Rakam = lbl(i, j).Text
                            Hata.Hücre1.Satır = i
                            Hata.Hücre1.Sütun = j
                            Hata.Hücre1.BackColor = LBLKutusunuOrjinalRenginiVer(i, j)
                            For sa As Byte = 6 To 8
                                For sü As Byte = 6 To 8
                                    If sa <> i And sü <> j And lbl(sa, sü).Text = lbl(i, j).Text Then
                                        Hata.Hücre2.Rakam = lbl(sa, sü).Text
                                        Hata.Hücre2.Satır = sa
                                        Hata.Hücre2.Sütun = sü
                                        Hata.Hücre2.BackColor = LBLKutusunuOrjinalRenginiVer(sa, sü)
                                        Hata.HataOluştu = True
                                        Exit For
                                    End If
                                Next
                                If Hata.HataOluştu = True Then Exit For
                            Next
                            If Hata.HataOluştu = True Then Exit For
                        End If
                    End If
                Next
                If Hata.HataOluştu = True Then Exit For
            Next
        End If
        If Hata.HataOluştu = True Then
            tspSudokuyuÇöz.Enabled = False
            tspAnaSudokuyuÇöz.Enabled = False
            Timer2.Start()
            If Oyun.OyunDurum = nOyunDurumu.Kullanıcı And Oyun.RakamSayısı > 0 And Oyun.RakamSayısı < 81 Then
                tspSudokuyuÇöz.Enabled = False
                tspAnaSudokuyuÇöz.Enabled = False
            End If
        Else
            If Oyun.OyunDurum = nOyunDurumu.Kullanıcı And Oyun.RakamSayısı > 0 And Oyun.RakamSayısı < 81 Then
                tspSudokuyuÇöz.Enabled = True
                tspAnaSudokuyuÇöz.Enabled = True
            End If
        End If
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Static isKırmızı As Boolean = True
        If isKırmızı = True Then
            lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.HataRengi
            lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.HataRengi
            isKırmızı = False
        Else
            If geçerliLBL.Seçildi = True Then
                If geçerliLBL.Satır = Hata.Hücre1.Satır And geçerliLBL.Sütun = Hata.Hücre1.Sütun Then
                    lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = seçiliKutuRengi
                    If Işaretleyici.Rakam = Hata.Hücre2.Rakam Then
                        lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = AynıRakamlarınRengi
                    Else
                        lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.Hücre2.BackColor
                    End If
                ElseIf geçerliLBL.Satır = Hata.Hücre2.Satır And geçerliLBL.Sütun = Hata.Hücre2.Sütun Then
                    lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = seçiliKutuRengi
                    If Işaretleyici.Rakam = Hata.Hücre1.Rakam Then
                        lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = AynıRakamlarınRengi
                    Else
                        lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.Hücre1.BackColor
                    End If

                Else
                    lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.Hücre1.BackColor
                    lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.Hücre2.BackColor
                End If
            ElseIf Işaretleyici.Rakam > 0 Then
                If Işaretleyici.Rakam = Hata.Hücre1.Rakam Then
                    lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = AynıRakamlarınRengi
                Else
                    lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.Hücre1.BackColor
                End If
                If Işaretleyici.Rakam = Hata.Hücre2.Rakam Then
                    lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = AynıRakamlarınRengi
                Else
                    lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.Hücre2.BackColor
                End If
            Else
                lbl(Hata.Hücre1.Satır, Hata.Hücre1.Sütun).BackColor = Hata.Hücre1.BackColor
                lbl(Hata.Hücre2.Satır, Hata.Hücre2.Sütun).BackColor = Hata.Hücre2.BackColor
            End If
            isKırmızı = True
        End If
    End Sub
    Private Sub miKolay_Click(sender As Object, e As EventArgs) Handles miAnaKolay.Click
        miAnaKolay.Checked = True
        miAnaOrta.Checked = False
        miAnaZor.Checked = False
        cmbSeviye.SelectedIndex = 0
        Oyun.SeçilenSeviye = nSeviye.Kolay
    End Sub

    Private Sub tspAnaYeniOyun_Click(sender As Object, e As EventArgs) Handles tspAnaYeniOyun.Click
        YeniOyunBaşlat()
    End Sub
    Private Sub miAnaOrta_Click(sender As Object, e As EventArgs) Handles miAnaOrta.Click
        miAnaKolay.Checked = False
        miAnaOrta.Checked = True
        miAnaZor.Checked = False
        Oyun.SeçilenSeviye = nSeviye.Orta
        cmbSeviye.SelectedIndex = 1
    End Sub

    Private Sub miAnaZor_Click(sender As Object, e As EventArgs) Handles miAnaZor.Click
        miAnaKolay.Checked = False
        miAnaOrta.Checked = False
        miAnaZor.Checked = True
        Oyun.SeçilenSeviye = nSeviye.Zor
        cmbSeviye.SelectedIndex = 2
    End Sub

    Private Sub tspYeniOyun_Click(sender As Object, e As EventArgs) Handles tspYeniOyun.Click
        YeniOyunBaşlat()
    End Sub

    Private Sub cmbSeviye_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSeviye.SelectedIndexChanged
        Select Case cmbSeviye.SelectedIndex
            Case 0
                miAnaKolay.Checked = True
                miAnaOrta.Checked = False
                miAnaZor.Checked = False
                Oyun.SeçilenSeviye = nSeviye.Kolay
            Case 1
                miAnaKolay.Checked = False
                miAnaOrta.Checked = True
                miAnaZor.Checked = False
                Oyun.SeçilenSeviye = nSeviye.Orta
            Case 2
                miAnaKolay.Checked = False
                miAnaOrta.Checked = False
                miAnaZor.Checked = True
                Oyun.SeçilenSeviye = nSeviye.Zor
        End Select
    End Sub

    Private Sub TabloyuTemizle()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        If Oyun.DoğruÇözüldü = False Or (Oyun.RakamSayısı > 0 And Oyun.RakamSayısı < 81) Then
            Dim Seçim As DialogResult = MessageBox.Show("Oyundan çıkmak istediğinizden emin misiniz?", "Oyun İptal Ediliyor", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If Seçim = DialogResult.No Then
                Exit Sub
            End If
        End If
        Timer2.Stop()
        Timer1.Stop()
        TümKutularıOrjinalRengeÇevir()
        rakamHafıza = New ArrayList
        IGIndex = -1
        tspGeriAl.Enabled = False
        tspİleriAl.Enabled = False
        tspAnaGeriAl.Enabled = False
        tspAnaİleriAl.Enabled = False
        For i As Byte = 1 To 9
            YandakiRakamıTrueYap(i)
        Next
        If Işaretleyici.Rakam > 0 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
        lblSaat.Text = "00:00:00"
        Saat = 0
        Dakika = 0
        Saniye = 0
        tspBaşlat.Enabled = True
        tspDuraklat.Enabled = False
        tspSıfırla.Enabled = False
        YordamıEsGeç = True
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                LBLKutusunuOrjinalRengineÇevir(i, j)
                lbl(i, j).Text = ""
                lbl(i, j).ForeColor = DeğişenRakamRengi
                lbl(i, j).Font = değişenFont
            Next
        Next

        YordamıEsGeç = False
        HatalıRakamlarıİşaretle()
        Oyun.OyunDurum = nOyunDurumu.Kullanıcı
        Oyun.RakamSayısı = 0
        Oyun.Hafıza = False
        Oyun.DoğruÇözüldü = False
        tspSudokuyuÇöz.Enabled = False
        tspAnaSudokuyuÇöz.Enabled = False
        tspOyunuYenidenBaşlat.Enabled = False
        tspAnaOyunuYenidenBaşlat.Enabled = False
        tspOyunuKaydet.Enabled = False
        tspAnaOyunuKaydet.Enabled = False
        tspTabloyuTemizle.Enabled = False
        tspAnaTabloyuTemizle.Enabled = False
        If HafızaDolu = True Then
            tspKaydedilenOyunuAç.Enabled = True
            tspAnaKaydedilenOyunuAç.Enabled = False
        End If
        lblKayıtNo.Text = ""
    End Sub
    Private Sub tspTabloyuTemizle_Click(sender As Object, e As EventArgs) Handles tspTabloyuTemizle.Click
        TabloyuTemizle()
    End Sub
    Private Sub TabloyuKaydet()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        Dim h1, h2, h3, h4, h5, h6, h7, h8, h9 As String
        Dim K As String = ""
        For j As Byte = 0 To 8
            If lbl(0, j).Text = "" Then
                K += "0"
            Else
                K += lbl(0, j).Text
            End If
        Next
        h1 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(1, j).Text = "" Then
                K += "0"
            Else
                K += lbl(1, j).Text
            End If
        Next
        h2 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(2, j).Text = "" Then
                K += "0"
            Else
                K += lbl(2, j).Text
            End If
        Next
        h3 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(3, j).Text = "" Then
                K += "0"
            Else
                K += lbl(3, j).Text
            End If
        Next
        h4 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(4, j).Text = "" Then
                K += "0"
            Else
                K += lbl(4, j).Text
            End If
        Next
        h5 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(5, j).Text = "" Then
                K += "0"
            Else
                K += lbl(5, j).Text
            End If
        Next
        h6 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(6, j).Text = "" Then
                K += "0"
            Else
                K += lbl(6, j).Text
            End If
        Next
        h7 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(7, j).Text = "" Then
                K += "0"
            Else
                K += lbl(7, j).Text
            End If
        Next
        h8 = K

        K = ""
        For j As Byte = 0 To 8
            If lbl(8, j).Text = "" Then
                K += "0"
            Else
                K += lbl(8, j).Text
            End If
        Next
        h9 = K
        Dim nSeviye As Integer
        Dim nKayıtNo As Integer
        Dim nSaniye As Integer
        Dim nDakika As Integer
        Dim nSaat As Integer

        If Oyun.OyunDurum = nOyunDurumu.YeniOyun Then
            nSeviye = Oyun.OyunSeviye
            nKayıtNo = Oyun.KayıtNo
        Else
            nSeviye = 3
            nKayıtNo = 0
        End If
        nSaniye = Saniye
        nDakika = Dakika
        nSaat = Saat

        Dim Komut As SqlCommand = New SqlCommand("SELECT COUNT(Id) FROM Hafıza", Bağlantı)
        Bağlantı.Open()
        Dim KayıtSayısı As Integer = Komut.ExecuteScalar
        If KayıtSayısı = 0 Then
            Dim nKomut As SqlCommand = New SqlCommand("INSERT INTO Hafıza (Id,h1,h2,h3,h4,h5,h6,h7,h8,h9,KayıtNo,Seviye,Saniye,Dakika,Saat) VALUES (1," + h1.ToString + ", " + h2.ToString + ", " + h3.ToString + ", " + h4.ToString + ", " + h5.ToString + ", " + h6.ToString + ", " + h7.ToString + ", " + h8.ToString + ", " + h9.ToString +
                                                   ", " + nKayıtNo.ToString + ", " + nSeviye.ToString + ", " + nSaniye.ToString + ", " + nDakika.ToString + ", " + nSaat.ToString + ")", Bağlantı)
            nKomut.ExecuteNonQuery()
        Else
            Dim nKomut As SqlCommand = New SqlCommand("UPDATE Hafıza SET h1=" + h1.ToString + ", h2=" + h2.ToString + ", h3=" + h3.ToString + ", h4=" + h4.ToString + ", h5=" + h5.ToString + ", h6=" + h6.ToString + ", h7=" + h7.ToString + ", h8=" + h8.ToString + ", h9=" + h9.ToString + ", KayıtNo=" + nKayıtNo.ToString + ", Seviye=" + nSeviye.ToString + ", Saniye=" + nSaniye.ToString + ", Dakika=" + nDakika.ToString + ", Saat=" + nSaat.ToString + " WHERE Id=1", Bağlantı)
            nKomut.ExecuteNonQuery()

        End If
        Bağlantı.Close()
        tspKaydedilenOyunuAç.Enabled = False
        tspAnaKaydedilenOyunuAç.Enabled = False
        tspOyunuKaydet.Enabled = False
        tspAnaOyunuKaydet.Enabled = False
        If Oyun.OyunDurum = nOyunDurumu.Kullanıcı Then
            tspOyunuYenidenBaşlat.Enabled = False
            tspAnaOyunuYenidenBaşlat.Enabled = False
        End If
        Oyun.Hafıza = True
        If HafızaDolu = False Then HafızaDolu = True

        MessageBox.Show("Oyun Kaydedildi.", "Oyun Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Private Sub tspOyunuKaydet_Click(sender As Object, e As EventArgs) Handles tspOyunuKaydet.Click
        TabloyuKaydet()
    End Sub

    Private Sub tspAnaOyunuKaydet_Click(sender As Object, e As EventArgs) Handles tspAnaOyunuKaydet.Click
        TabloyuKaydet()
    End Sub
    Private Sub KaydedilenOyunuTabloyaAktar()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        If Oyun.OyunDurum = nOyunDurumu.YeniOyun And Oyun.DoğruÇözüldü = False Then
            Dim Seçim As DialogResult = MessageBox.Show("Oyundan çıkmak istediğinizden emin misiniz?", "Kaydedilen Oyunu Görüntüleme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If Seçim = DialogResult.No Then
                Exit Sub
            End If
        End If
        YordamıEsGeç = True
        Timer1.Stop()
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Hafıza WHERE Id=1", Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Bağlantı.Open()
        Adaptör.Fill(Tablo)
        Bağlantı.Close()
        Oyun.KayıtNo = Convert.ToInt32(Tablo.Rows(0)("KayıtNo").ToString)
        Select Case Convert.ToInt32(Tablo.Rows(0)("Seviye").ToString)
            Case 0
                KolaySudokuyuLBLlereYaz(Oyun.KayıtNo)
            Case 1
                OrtaSudokuyuLBLlereYaz(Oyun.KayıtNo)
            Case 2
                ZorSudokuyuLBLlereYaz(Oyun.KayıtNo)
            Case Else
                Oyun.RakamSayısı = 0
        End Select
        Saniye = Convert.ToByte(Tablo.Rows(0)("Saniye").ToString)
        Dakika = Convert.ToByte(Tablo.Rows(0)("Dakika").ToString)
        Saat = Convert.ToByte(Tablo.Rows(0)("Saat").ToString)
        Oyun.OyunSeviye = Convert.ToInt32(Tablo.Rows(0)("Seviye").ToString)
        Dim K As String = ""
        YordamıEsGeç = True

        K = Tablo.Rows(0)("h1").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(0, j).Text = ""
                lbl(0, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(0, j).Text = K(j).ToString
                    Oyun.RakamSayısı += 1
                    lbl(0, j).Font = değişenFont
                    lbl(0, j).ForeColor = DeğişenRakamRengi
                Else
                    If lbl(0, j).Text = "" Then
                        lbl(0, j).Text = K(j).ToString
                        lbl(0, j).ForeColor = DeğişenRakamRengi
                        lbl(0, j).Font = değişenFont
                        Oyun.RakamSayısı += 1
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h2").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(1, j).Text = ""
                lbl(1, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(1, j).Text = K(j).ToString
                    Oyun.RakamSayısı += 1
                    lbl(1, j).Font = değişenFont
                    lbl(1, j).ForeColor = DeğişenRakamRengi
                Else
                    If lbl(1, j).Text = "" Then
                        lbl(1, j).Text = K(j).ToString
                        Oyun.RakamSayısı += 1
                        lbl(1, j).Font = değişenFont
                        lbl(1, j).ForeColor = DeğişenRakamRengi
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h3").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(2, j).Text = ""
                lbl(2, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(2, j).Text = K(j).ToString
                    Oyun.RakamSayısı += 1
                    lbl(2, j).Font = değişenFont
                    lbl(2, j).ForeColor = DeğişenRakamRengi
                Else
                    If lbl(2, j).Text = "" Then
                        lbl(2, j).Text = K(j).ToString
                        Oyun.RakamSayısı += 1
                        lbl(2, j).Font = değişenFont
                        lbl(2, j).ForeColor = DeğişenRakamRengi
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h4").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(3, j).Text = ""
                lbl(3, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(3, j).Text = K(j).ToString
                    lbl(3, j).ForeColor = DeğişenRakamRengi
                    Oyun.RakamSayısı += 1
                Else
                    If lbl(3, j).Text = "" Then
                        lbl(3, j).Text = K(j).ToString
                        Oyun.RakamSayısı += 1
                        lbl(3, j).Font = değişenFont
                        lbl(3, j).ForeColor = DeğişenRakamRengi
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h5").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(4, j).Text = ""
                lbl(4, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(4, j).Text = K(j).ToString
                    lbl(4, j).ForeColor = DeğişenRakamRengi
                    lbl(4, j).Font = değişenFont
                    Oyun.RakamSayısı += 1
                Else
                    If lbl(4, j).Text = "" Then
                        lbl(4, j).Text = K(j).ToString
                        lbl(4, j).ForeColor = DeğişenRakamRengi
                        lbl(4, j).Font = değişenFont
                        Oyun.RakamSayısı += 1
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h6").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(5, j).Text = ""
                lbl(5, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(5, j).Text = K(j).ToString
                    lbl(5, j).ForeColor = DeğişenRakamRengi
                    lbl(5, j).Font = değişenFont
                    Oyun.RakamSayısı += 1
                Else
                    If lbl(5, j).Text = "" Then
                        lbl(5, j).Text = K(j).ToString
                        lbl(5, j).ForeColor = DeğişenRakamRengi
                        lbl(5, j).Font = değişenFont
                        Oyun.RakamSayısı += 1
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h7").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(6, j).Text = ""
                lbl(6, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(6, j).Text = K(j).ToString
                    lbl(6, j).ForeColor = DeğişenRakamRengi
                    lbl(6, j).Font = değişenFont
                    Oyun.RakamSayısı += 1
                Else
                    If lbl(6, j).Text = "" Then
                        lbl(6, j).Text = K(j).ToString
                        lbl(6, j).ForeColor = DeğişenRakamRengi
                        lbl(6, j).Font = değişenFont
                        Oyun.RakamSayısı += 1
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h8").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(7, j).Text = ""
                lbl(7, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(7, j).Text = K(j).ToString
                    lbl(7, j).ForeColor = DeğişenRakamRengi
                    lbl(7, j).Font = değişenFont
                    Oyun.RakamSayısı += 1
                Else
                    If lbl(7, j).Text = "" Then
                        lbl(7, j).Text = K(j).ToString
                        lbl(7, j).ForeColor = DeğişenRakamRengi
                        lbl(7, j).Font = değişenFont
                        Oyun.RakamSayısı += 1
                    End If
                End If
            End If
        Next

        K = Tablo.Rows(0)("h9").ToString
        K = DokuzaYuvarla(K)
        For j As Byte = 0 To 8
            If K(j).ToString = "0" Then
                lbl(8, j).Text = ""
                lbl(8, j).Font = değişenFont
            Else
                If Oyun.KayıtNo = 0 Then
                    lbl(8, j).Text = K(j).ToString
                    lbl(8, j).ForeColor = DeğişenRakamRengi
                    lbl(8, j).Font = değişenFont
                    Oyun.RakamSayısı += 1
                Else
                    If lbl(8, j).Text = "" Then
                        lbl(8, j).Text = K(j).ToString
                        lbl(8, j).ForeColor = DeğişenRakamRengi
                        lbl(8, j).Font = değişenFont
                        Oyun.RakamSayısı += 1
                    End If
                End If
            End If
        Next
        YordamıEsGeç = False
        TümKutularıOrjinalRengeÇevir()
        rakamHafıza = New ArrayList
        IGIndex = -1
        tspGeriAl.Enabled = False
        tspİleriAl.Enabled = False
        tspAnaGeriAl.Enabled = False
        tspAnaİleriAl.Enabled = False
        For i As Byte = 1 To 9
            If RakamHerKolondaVar(i) = True Then
                YandakiRakamıFalseYap(i)
            Else
                YandakiRakamıTrueYap(i)
            End If
        Next
        If Işaretleyici.Rakam > 0 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If
        HatalarıKaldır()
        If Convert.ToInt32(Tablo.Rows(0)("KayıtNo").ToString) = 0 Then
            Oyun.OyunDurum = nOyunDurumu.Kullanıcı
        Else
            Oyun.OyunDurum = nOyunDurumu.YeniOyun
        End If
        If Convert.ToInt32(Tablo.Rows(0)("Seviye").ToString) < 3 Then
            cmbSeviye.SelectedIndex = Convert.ToInt32(Tablo.Rows(0)("Seviye").ToString)
        End If
        If Oyun.OyunDurum = nOyunDurumu.YeniOyun Then
            If YeniOyunİlkHalindenFarklı(Oyun.OyunSeviye) Then
                tspOyunuYenidenBaşlat.Enabled = True
                tspAnaOyunuYenidenBaşlat.Enabled = True
            Else
                tspOyunuYenidenBaşlat.Enabled = False
                tspAnaOyunuYenidenBaşlat.Enabled = False
            End If
            tspSudokuyuÇöz.Enabled = False
            tspAnaSudokuyuÇöz.Enabled = False
            lblKayıtNo.Text = "Kayıt No : " + Oyun.KayıtNo.ToString
        Else
            tspOyunuYenidenBaşlat.Enabled = False
            tspAnaOyunuYenidenBaşlat.Enabled = False
            tspSudokuyuÇöz.Enabled = True
            tspAnaSudokuyuÇöz.Enabled = True
            lblKayıtNo.Text = ""
        End If

        Oyun.Hafıza = True
        tspOyunuKaydet.Enabled = False
        tspAnaOyunuKaydet.Enabled = False
        tspTabloyuTemizle.Enabled = True
        tspAnaTabloyuTemizle.Enabled = True
        tspKaydedilenOyunuAç.Enabled = False
        tspAnaKaydedilenOyunuAç.Enabled = False
        If Saniye > 0 Or Dakika > 0 Or Saat > 0 Then
            Timer1.Start()
            tspDuraklat.Enabled = True
            tspBaşlat.Enabled = False
            If Oyun.OyunDurum = nOyunDurumu.Kullanıcı Then
                tspSıfırla.Enabled = True
            Else
                tspSıfırla.Enabled = False
            End If
        Else
            tspBaşlat.Enabled = True
            tspDuraklat.Enabled = False
            tspSıfırla.Enabled = False
        End If
    End Sub

    Private Sub tspKaydedilenOyunuAç_Click(sender As Object, e As EventArgs) Handles tspKaydedilenOyunuAç.Click
        KaydedilenOyunuTabloyaAktar()
    End Sub

    Private Sub tspAnaKaydedilenOyunuAç_Click(sender As Object, e As EventArgs) Handles tspAnaKaydedilenOyunuAç.Click
        KaydedilenOyunuTabloyaAktar()
    End Sub
    Private Sub OyunuYenidenBaşlat()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        Timer1.Stop()
        YordamıEsGeç = True
        If Oyun.OyunDurum = nOyunDurumu.YeniOyun Then
            TümKutularıOrjinalRengeÇevir()
            rakamHafıza = New ArrayList
            IGIndex = -1
            tspGeriAl.Enabled = False
            tspİleriAl.Enabled = False
            tspAnaGeriAl.Enabled = False
            tspAnaİleriAl.Enabled = False
            If Işaretleyici.Rakam > 0 Then
                IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
                Işaretleyici.Rakam = 0
                Işaretleyici.EskiSeçiliRakam = 0
            End If
            If Oyun.OyunSeviye = nSeviye.Kolay Then
                KolaySudokuyuLBLlereYaz(Oyun.KayıtNo)
            ElseIf Oyun.SeçilenSeviye = nSeviye.Orta Then
                OrtaSudokuyuLBLlereYaz(Oyun.KayıtNo)
            ElseIf Oyun.OyunSeviye = nSeviye.Zor Then
                ZorSudokuyuLBLlereYaz(Oyun.KayıtNo)
            End If
            lblKayıtNo.Text = "Kayıt No : " + Oyun.KayıtNo.ToString
            For i As Byte = 1 To 9
                If RakamHerKolondaVar(i) = True Then
                    YandakiRakamıFalseYap(i)
                Else
                    YandakiRakamıTrueYap(i)
                End If
            Next
            HatalarıKaldır()
            Saat = 0
            Dakika = 0
            Saniye = 0
            lblSaat.Text = "00:00:00"
            Timer1.Start()
            tspBaşlat.Enabled = False
            tspDuraklat.Enabled = True
            tspSıfırla.Enabled = False
        Else
            Saat = 0
            Dakika = 0
            Saniye = 0
            lblSaat.Text = "00:00:00"
            lblKayıtNo.Text = ""
            tspBaşlat.Enabled = True
            tspDuraklat.Enabled = False
            tspSıfırla.Enabled = False
            KaydedilenOyunuTabloyaAktar()
        End If
        If TabloİleHafızaFarklı() = True Then
            tspOyunuKaydet.Enabled = True
            tspAnaOyunuKaydet.Enabled = True
            tspKaydedilenOyunuAç.Enabled = True
            tspAnaKaydedilenOyunuAç.Enabled = True
        Else
            tspOyunuKaydet.Enabled = False
            tspAnaOyunuKaydet.Enabled = False
            tspKaydedilenOyunuAç.Enabled = False
            tspAnaKaydedilenOyunuAç.Enabled = False
        End If
        tspOyunuYenidenBaşlat.Enabled = False
        tspAnaOyunuYenidenBaşlat.Enabled = False
        tspTabloyuTemizle.Enabled = True
        tspAnaTabloyuTemizle.Enabled = True
        YordamıEsGeç = False

    End Sub
    Private Sub tspOyunuYenidenBaşlat_Click(sender As Object, e As EventArgs) Handles tspOyunuYenidenBaşlat.Click
        OyunuYenidenBaşlat()
    End Sub
    Private Sub lblDurumuFalseYap()
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                sabitLBLler(i, j) = False
            Next
        Next
    End Sub
    Private Sub DosyaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DosyaToolStripMenuItem.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
    End Sub

    Private Sub YardımToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles YardımToolStripMenuItem.Click
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
    End Sub

    Private Sub tspSudokuyuÇöz_Click(sender As Object, e As EventArgs) Handles tspSudokuyuÇöz.Click
        SudokuyuÇöz()

    End Sub

    Private Sub cmbSeviye_GotFocus(sender As Object, e As EventArgs) Handles cmbSeviye.GotFocus
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
    End Sub
    Private Sub SeçiliKutununSeçiliOlmaDurumunuKaldır()
        If geçerliLBL.Seçildi = True Then
            LBLKutusunuOrjinalRengineÇevir(geçerliLBL.Satır, geçerliLBL.Sütun)
            geçerliLBL.Seçildi = False
            pnlRakamlar.Visible = False
        End If
    End Sub
    Private Sub HatalarıKaldır()
        Timer2.Stop()
        If Hata.HataOluştu = True Then
            LBLKutusunuOrjinalRengineÇevir(Hata.Hücre1.Satır, Hata.Hücre1.Sütun)
            LBLKutusunuOrjinalRengineÇevir(Hata.Hücre1.Satır, Hata.Hücre2.Sütun)
            Hata.HataOluştu = False
        End If
    End Sub
    Private Function TabloİleHafızaFarklı() As Boolean
        If Oyun.RakamSayısı = 0 And HafızaDolu = False Then
            Return False
        ElseIf Oyun.RakamSayısı > 0 And HafızaDolu = False Then
            Return True
        End If
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Hafıza WHERE Id=1", Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Bağlantı.Open()
        Adaptör.Fill(Tablo)
        Bağlantı.Close()
        Dim T As String = Tablo.Rows(0)("h1").ToString
        T = DokuzaYuvarla(T)
        Dim K As String = ""
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(0, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h2").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(1, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h3").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(2, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h4").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(3, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h5").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(4, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h6").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(5, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h7").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(6, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h8").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(7, j).Text <> K Then
                Return True
            End If
        Next
        T = Tablo.Rows(0)("h9").ToString
        T = DokuzaYuvarla(T)
        For j As Byte = 0 To 8
            K = If(T(j).ToString = "0", "", T(j).ToString)
            If lbl(8, j).Text <> K Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Sub tspAnaOyunuYenidenBaşlat_Click(sender As Object, e As EventArgs) Handles tspAnaOyunuYenidenBaşlat.Click
        OyunuYenidenBaşlat()
    End Sub
    Private Sub tspAnaGeriAl_Click(sender As Object, e As EventArgs) Handles tspAnaGeriAl.Click
        GeriAl()
    End Sub
    Private Sub tspAnaİleriAl_Click(sender As Object, e As EventArgs) Handles tspAnaİleriAl.Click
        İleriAl()
    End Sub
    Private Sub tspAnaÇıkış_Click(sender As Object, e As EventArgs) Handles tspAnaÇıkış.Click
        Me.Hide()
        FileClose(1)
        FileClose(2)
        FileClose(3)
        For i As Integer = 0 To 8
            For j As Integer = 0 To 8
                lbl(i, j).Dispose()
            Next
        Next
        End
    End Sub
    Private Sub SudokuyuÇöz()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        YordamıEsGeç = True
        TümKutularıOrjinalRengeÇevir()
        rakamHafıza = New ArrayList
        IGIndex = -1
        tspGeriAl.Enabled = False
        tspİleriAl.Enabled = False
        tspAnaGeriAl.Enabled = False
        tspAnaİleriAl.Enabled = False
        tspSudokuyuÇöz.Enabled = False
        tspAnaSudokuyuÇöz.Enabled = False
        For i As Byte = 1 To 9
            YandakiRakamıTrueYap(i)
        Next
        If Işaretleyici.Rakam > 0 Then
            IşaretleyiciyiEskiRengeÇevir(Işaretleyici.Rakam)
            Işaretleyici.Rakam = 0
            Işaretleyici.EskiSeçiliRakam = 0
        End If

        Dim nKolon As Byte = 1
        Dim nRakam As Byte = 1
        Do While True
            If RakamKolondaVar(nRakam, nKolon) = False Then
                Exit Do
            End If
            If nKolon = 9 Then
                nKolon = 1
                nRakam += 1
            Else
                nKolon += 1
            End If
        Loop
        If RakamıKolonunUygunYerineYerleştir(nRakam, nKolon) = True Then
            MessageBox.Show("Sudoku doğru çözüldü.", "Sudoku Doğru Çözüldü", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Oyun.DoğruÇözüldü = True
            Oyun.RakamSayısı = 81
        Else
            MessageBox.Show("Sudoku çözülemedi.", "Sudoku Çözülemedi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            YordamıEsGeç = False
        End If
        tspOyunuKaydet.Enabled = False
    End Sub
    Private Sub Yazdır()
        SeçiliKutununSeçiliOlmaDurumunuKaldır()
        frmYazdır.ShowDialog()
    End Sub
    Private Sub tspYazdır_Click(sender As Object, e As EventArgs) Handles tspYazdır.Click
        Yazdır()
    End Sub
    Private Sub tspAnaSudokuNedirNasılÇözülür_Click(sender As Object, e As EventArgs) Handles tspAnaSudokuNedirNasılÇözülür.Click
        frmSudokuNedirVeNasılOynanır.Show()
    End Sub
    Private Sub tspAnaHakkında_Click(sender As Object, e As EventArgs) Handles tspAnaHakkında.Click
        frmYardım.ShowDialog()
    End Sub
    Private Sub tspAnaSudokuyuÇöz_Click(sender As Object, e As EventArgs) Handles tspAnaSudokuyuÇöz.Click
        SudokuyuÇöz()
    End Sub
    Private Sub tspAnaTabloyuTemizle_Click(sender As Object, e As EventArgs) Handles tspAnaTabloyuTemizle.Click
        TabloyuTemizle()
    End Sub
    Private Sub tspAnaYazdır_Click(sender As Object, e As EventArgs) Handles tspAnaYazdır.Click
        Yazdır()
    End Sub

    Private Sub tspBaşlat_Click(sender As Object, e As EventArgs) Handles tspBaşlat.Click
        Timer1.Start()
        tspBaşlat.Enabled = False
        tspDuraklat.Enabled = True
        If Oyun.OyunDurum = nOyunDurumu.Kullanıcı Then
            tspSıfırla.Enabled = True
        Else
            tspSıfırla.Enabled = False
        End If
    End Sub

    Private Sub tspDuraklat_Click(sender As Object, e As EventArgs) Handles tspDuraklat.Click
        Timer1.Stop()
        tspDuraklat.Enabled = False
        tspBaşlat.Enabled = True
        If Oyun.OyunDurum = nOyunDurumu.Kullanıcı Then
            tspSıfırla.Enabled = True
        Else
            tspSıfırla.Enabled = False
        End If
    End Sub

    Private Sub tspSıfırla_Click(sender As Object, e As EventArgs) Handles tspSıfırla.Click
        Timer1.Stop()
        Saniye = 0
        Dakika = 0
        Saat = 0
        tspBaşlat.Enabled = True
        tspDuraklat.Enabled = False
        tspSıfırla.Enabled = False
        lblSaat.Text = "00:00:00"
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        If ProgramİlkAçıldı = True Then
            Me.Opacity += 0.05
            If Me.Opacity = 1 Then
                Timer3.Stop()
                Timer3.Enabled = False
                ProgramİlkAçıldı = False
            End If

        End If
    End Sub

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        Timer3.Enabled = True
        Timer3.Start()
    End Sub
End Class
