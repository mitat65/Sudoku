Imports System.Data.SqlClient
Module Module1
    Dim Rasgele As New Random


    Structure SudokuKayıtNo
        Public KayıtNo As Integer
    End Structure
    Structure nIşaretleyici
        Public Rakam As Byte
        Public EskiRenk As Color
        Public SeçiliReng As Color
        Public EskiSeçiliRakam As Byte
    End Structure
    Structure nGeçerliLBL
        Public Satır As Byte
        Public Sütun As Byte
        Public eskiRakam As Byte
        Public yeniRakam As Byte
        Public eskiRakamTXT As String
        Public yeniRakamTXT As String
        Public Seçildi As Boolean
    End Structure
    Structure nHücre
        Public Rakam As String
        Public Satır As Byte
        Public Sütun As Byte
        Public BackColor As Color
    End Structure
    Structure nHata
        Public HataOluştu As Boolean
        Public Hücre1 As nHücre
        Public Hücre2 As nHücre
        Public HataRengi As Color
    End Structure
    Structure nOyun
        Public OyunDurum As nOyunDurumu
        Public OyunSeviye As nSeviye
        Public SeçilenSeviye As nSeviye
        Public Hafıza As Boolean
        Public DoğruÇözüldü As Boolean
        Public RakamSayısı As Byte
        Public KayıtNo As Integer
    End Structure
    Public Enum nSeviye
        Kolay = 0
        Orta = 1
        Zor = 2
    End Enum
    Public Enum nOyunDurumu
        Kullanıcı = 0
        YeniOyun = 1
    End Enum
    Public Enum nYazdırılacakÖğeler
        Tablo = 0
        Kolay = 1
        Orta = 2
        Zor = 3
        Çözüm = 4
        Boş = 5

    End Enum
    Public Class nIleriGeri
        Public Rakam As String
        Public Satır As Byte
        Public Sütun As Byte
        Sub New(ByVal nRakam As String, ByVal nSatır As Byte, ByVal nSütun As Byte)
            Rakam = nRakam
            Satır = nSatır
            Sütun = nSütun
        End Sub
    End Class
    Public Bağlantı As SqlConnection

    Public Işaretleyici As nIşaretleyici
    Public KayıtNo As Integer
    Public nFormRengi As Color
    Public GeçenSüre As String
    Public YordamıEsGeç As Boolean = False
    Public geçerliLBL As nGeçerliLBL
    Public Saat As Byte
    Public Dakika As Byte
    Public Saniye As Byte
    Public Hata As nHata
    Public Oyun As nOyun
    Public HafızaDolu As Boolean = False
    Public sabitLBLler(8, 8) As Boolean
    Public BeşKolonRenk As Color = Color.FromArgb(211, 227, 255)
    Dim dz As Byte = 42
    Public SabitRakamRengi As Color = Color.FromArgb(42 - dz, 58, 86)
    Public DeğişenRakamRengi As Color = SystemColors.ControlDarkDark
    Public Tablo As System.Drawing.Graphics
    Dim dx As Byte = 50
    Public nÇerçeveRengi As Color = Color.FromArgb(67 + dx, 78 + dx, 84 + dx)
    Public hlbl(8, 8) As Boolean
    Public lbl As Label(,)
    Public YazdırılacakÖğe As nYazdırılacakÖğeler
    Public Function DokuzaYuvarla(ByVal m As String) As String
        Dim K As String = m.Trim
        For i As Integer = 1 To 9 - m.Trim.Length
            K = "0" + K
        Next
        Return K
    End Function
    Public Function YeniOyunİlkHalindenFarklı(ByVal Seviye As Byte) As Boolean
        Dim K As String = ""
        Dim Tablo As New DataTable
        Dim Komut As SqlCommand = New SqlCommand("SELECT * FROM Oyun WHERE Id=" + KayıtNo.ToString, Bağlantı)
        Dim Adaptör As SqlDataAdapter = New SqlDataAdapter(Komut)
        Bağlantı.Open()
        Adaptör.Fill(Tablo)
        Bağlantı.Close()
        Select Case Seviye
            Case 0
                K = Tablo.Rows(0)("k1").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(0, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k2").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(1, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k3").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(2, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k4").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(3, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k5").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(4, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k6").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(5, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k7").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(6, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k8").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(7, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("k9").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(8, j).Text Then
                        Return True
                    End If
                Next
            Case 1
                K = Tablo.Rows(0)("o1").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(0, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o2").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(1, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o3").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(2, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o4").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(3, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o5").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(4, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o6").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(5, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o7").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(6, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o8").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(7, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("o9").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(8, j).Text Then
                        Return True
                    End If
                Next
            Case 2
                K = Tablo.Rows(0)("z1").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(0, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z2").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(1, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z3").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(2, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z4").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(3, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z5").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(4, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z6").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(5, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z7").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(6, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z8").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(7, j).Text Then
                        Return True
                    End If
                Next
                K = Tablo.Rows(0)("z9").ToString
                K = DokuzaYuvarla(K)
                For j As Byte = 0 To 8
                    Dim L As String = If(K(j).ToString = "0", "", K(j).ToString)
                    If L <> lbl(8, j).Text Then
                        Return True
                    End If
                Next
        End Select
        Return False

    End Function


    Public Function ZamanıStringeÇevir() As String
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
        Return nSaat + ":" + nDakika + ":" + nSaniye
    End Function
    Public Function UzunZaman() As String
        Dim K As String = ""
        If Saat <> 0 Then
            K += Saat.ToString + " sa "
        End If
        If Dakika <> 0 Then
            K += Dakika.ToString + " dk "
        End If
        If Saniye <> 0 Then
            K += Saniye.ToString + " sn"
        End If
        Return K
    End Function
    Public Function BelliAralıktaBirbirindenFarklıRasgeleSayıOluştur(ByVal İlkSayı As Byte, ByVal SonSayı As Byte) As String
        Dim AnaSayılar As New ArrayList
        Dim rasgeleSayı As Byte
        Dim nString As String = ""
        For i As Byte = İlkSayı To SonSayı
            AnaSayılar.Add(i.ToString)
        Next
        Do While True
            rasgeleSayı = Rasgele.Next(0, AnaSayılar.Count - 1)
            nString += AnaSayılar(rasgeleSayı)
            AnaSayılar.RemoveAt(rasgeleSayı)
            If AnaSayılar.Count = 1 Then Exit Do
        Loop
        rasgeleSayı = Rasgele.Next(0, SonSayı - İlkSayı)
        If rasgeleSayı = 0 Then
            nString = AnaSayılar(0) + nString
        ElseIf rasgeleSayı = SonSayı - İlkSayı - 1 Then
            nString = nString + AnaSayılar(0)
        Else
            Dim S1 As String = nString.Substring(0, rasgeleSayı)
            Dim S2 As String = nString.Substring(rasgeleSayı, nString.Length - rasgeleSayı)
            nString = S1 + AnaSayılar(0) + S2
        End If

        Return nString
    End Function

End Module
