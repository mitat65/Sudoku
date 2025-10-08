Module Module2
    Private Sub txtDizisiniSıfırla()
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                hlbl(i, j) = False
            Next
        Next
    End Sub
    Private Sub DoluRakamlarıİşaretle()
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If lbl(i, j).Text <> "" Then
                    hlbl(i, j) = True
                End If
            Next
        Next
    End Sub
    Private Sub RakamıTümKolonlardaİşaretle(ByVal nRakam As Byte)
        txtDizisiniSıfırla()
        DoluRakamlarıİşaretle()
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If lbl(i, j).Text = nRakam.ToString Then
                    RakamınSatırınıVeSütunuİşaretle(i, j)
                    Exit For
                End If
            Next
        Next
    End Sub
    Private Sub RakamınSatırınıVeSütunuİşaretle(ByVal nSatır As Byte, ByVal nSütun As Byte)
        For h As Byte = 0 To 8
            hlbl(nSatır, h) = True
            hlbl(h, nSütun) = True
        Next
    End Sub

    Private Function DizidekiKolonlarınFalseOlanlarınIndexleriniStringYap(ByVal nKolon As Byte) As String
        Dim Index As Byte = 0
        Dim nString As String = ""
        Select Case nKolon
            Case 1
                For i As Byte = 0 To 2
                    For j As Byte = 0 To 2
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next
            Case 2
                For i As Byte = 0 To 2
                    For j As Byte = 3 To 5
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 3
                For i As Byte = 0 To 2
                    For j As Byte = 6 To 8
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 4
                For i As Byte = 3 To 5
                    For j As Byte = 0 To 2
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 5
                For i As Byte = 3 To 5
                    For j As Byte = 3 To 5
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 6
                For i As Byte = 3 To 5
                    For j As Byte = 6 To 8
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 7
                For i As Byte = 6 To 8
                    For j As Byte = 0 To 2
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 8
                For i As Byte = 6 To 8
                    For j As Byte = 3 To 5
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

            Case 9
                For i As Byte = 6 To 8
                    For j As Byte = 6 To 8
                        Index += 1
                        If hlbl(i, j) = False Then
                            nString += Index.ToString
                        End If
                    Next
                Next

        End Select
        Return nString
    End Function
    Private Function RakamSatırdaTek(ByVal nRakam As String, ByVal nSatır As Byte, ByVal nSütun As Byte) As Boolean
        For j As Byte = 0 To 8
            If j <> nSütun Then
                If lbl(nSatır, j).Text = nRakam Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function

    Private Function SatırlarDoğruDizilmiş() As Boolean
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If RakamSatırdaTek(lbl(i, j).Text, i, j) = True Then
                    Return False
                End If
            Next
        Next
        Return True
    End Function
    Private Function SütunlarDoğruDizilmiş() As Boolean
        For j As Byte = 0 To 8
            For i As Byte = 0 To 8
                If RakamSütundaTek(lbl(i, j).Text, i, j) = True Then
                    Return False
                End If
            Next
        Next
        Return True
    End Function
    Private Function RakamSütundaTek(ByVal nRakam As String, ByVal nSatır As Byte, ByVal nSütun As Byte) As Boolean
        For i As Byte = 0 To 8
            If i <> nSatır Then
                If lbl(i, nSütun).Text = nRakam Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function
    Private Function KolonlarDoğruDizilmiş() As Boolean
        For nKolon As Byte = 1 To 9
            If KolonDoğruDizilmiş(nKolon) = False Then
                Return False
            End If
        Next
        Return True
    End Function
    Public Function RakamKolondaTek(ByVal nRakam As Byte, ByVal nSatır As Byte, ByVal nSütun As Byte, ByVal nKolon As Byte) As Boolean
        Select Case nKolon
            Case 1
                For i As Byte = 0 To 2
                    For j As Byte = 0 To 2
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 2
                For i As Byte = 0 To 2
                    For j As Byte = 3 To 5
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 3
                For i As Byte = 0 To 2
                    For j As Byte = 6 To 8
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 4
                For i As Byte = 3 To 5
                    For j As Byte = 0 To 2
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 5
                For i As Byte = 3 To 5
                    For j As Byte = 3 To 5
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 6
                For i As Byte = 3 To 5
                    For j As Byte = 6 To 8
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 7
                For i As Byte = 6 To 8
                    For j As Byte = 0 To 2
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 8
                For i As Byte = 6 To 8
                    For j As Byte = 3 To 5
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
            Case 9
                For i As Byte = 6 To 8
                    For j As Byte = 6 To 8
                        If i <> nSatır And j <> nSütun And lbl(i, j).Text <> "" Then
                            If lbl(i, j).Text = nRakam.ToString Then
                                Return False
                            End If
                        End If
                    Next
                Next
        End Select
        Return True
    End Function

    Private Function KolonDoğruDizilmiş(ByVal KolonIndex As Integer) As Boolean

        Select Case KolonIndex
            Case 1
                For i As Byte = 0 To 2
                    For j As Byte = 0 To 2
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 2
                For i As Byte = 0 To 2
                    For j As Byte = 3 To 5
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 3
                For i As Byte = 0 To 2
                    For j As Byte = 6 To 8
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 4
                For i As Byte = 3 To 5
                    For j As Byte = 0 To 2
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 5
                For i As Byte = 3 To 5
                    For j As Byte = 3 To 5
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 6
                For i As Byte = 3 To 5
                    For j As Byte = 6 To 8
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 7
                For i As Byte = 6 To 8
                    For j As Byte = 0 To 2
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 8
                For i As Byte = 6 To 8
                    For j As Byte = 3 To 5
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
            Case 9
                For i As Byte = 6 To 8
                    For j As Byte = 6 To 8
                        If RakamKolondaTek(Convert.ToByte(lbl(i, j).Text), i, j, ofKolon(i, j)) = False Then
                            Return False
                        End If
                    Next
                Next
        End Select
        Return True
    End Function
    Public Function ofKolon(ByVal nSatır As Byte, ByVal nSütun As Byte) As Byte
        If nSatır >= 0 And nSatır <= 2 And nSütun >= 0 And nSütun <= 2 Then
            Return 1
        ElseIf nSatır >= 0 And nSatır <= 2 And nSütun >= 3 And nSütun <= 5 Then
            Return 2
        ElseIf nSatır >= 0 And nSatır <= 2 And nSütun >= 6 And nSütun <= 8 Then
            Return 3
        ElseIf nSatır >= 3 And nSatır <= 5 And nSütun >= 0 And nSütun <= 2 Then
            Return 4
        ElseIf nSatır >= 3 And nSatır <= 5 And nSütun >= 3 And nSütun <= 5 Then
            Return 5
        ElseIf nSatır >= 3 And nSatır <= 5 And nSütun >= 6 And nSütun <= 8 Then
            Return 6
        ElseIf nSatır >= 6 And nSatır <= 8 And nSütun >= 0 And nSütun <= 2 Then
            Return 7
        ElseIf nSatır >= 6 And nSatır <= 8 And nSütun >= 3 And nSütun <= 5 Then
            Return 8
        Else
            Return 9
        End If
    End Function

    Public Function SudokuDoğruDizilmiş() As Boolean
        If SatırlarDoğruDizilmiş() = False Then
            Return False
        End If
        If SütunlarDoğruDizilmiş() = False Then
            Return False
        End If
        If KolonlarDoğruDizilmiş() = False Then
            Return False
        End If
        Return True
    End Function
    Private Function ToplamRakamSayısı() As Byte
        Dim Index As Byte = 0
        For i As Byte = 0 To 8
            For j As Byte = 0 To 8
                If lbl(i, j).Text <> "" Then
                    Index += 1
                End If
            Next
        Next
        Return Index
    End Function

    Public Function RakamıKolonunUygunYerineYerleştir(ByVal nRakam As Byte, ByVal nKolon As Byte) As Boolean

        Dim Index As Byte
        Dim Bulundu As Boolean

        RakamıTümKolonlardaİşaretle(nRakam)
        Dim BoşKutular As String = DizidekiKolonlarınFalseOlanlarınIndexleriniStringYap(nKolon)
        If BoşKutular = "" Then
            Return False
        End If
        Dim RakamınYerleştirileçeğiKutuIndex As Byte

        For i As Byte = 0 To BoşKutular.Length - 1
            RakamınYerleştirileçeğiKutuIndex = Convert.ToByte(BoşKutular(i).ToString)
            Bulundu = False
            Index = 0
            Select Case nKolon
                Case 1
                    For i1 As Byte = 0 To 2
                        For j1 As Byte = 0 To 2
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
                Case 2
                    For i1 As Byte = 0 To 2
                        For j1 As Byte = 3 To 5
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
                Case 3
                    For i1 As Byte = 0 To 2
                        For j1 As Byte = 6 To 8
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next

                Case 4
                    For i1 As Byte = 3 To 5
                        For j1 As Byte = 0 To 2
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next

                Case 5
                    For i1 As Byte = 3 To 5
                        For j1 As Byte = 3 To 5
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
                Case 6
                    For i1 As Byte = 3 To 5
                        For j1 As Byte = 6 To 8
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
                Case 7
                    For i1 As Byte = 6 To 8
                        For j1 As Byte = 0 To 2
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
                Case 8
                    For i1 As Byte = 6 To 8
                        For j1 As Byte = 3 To 5
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
                Case 9
                    For i1 As Byte = 6 To 8
                        For j1 As Byte = 6 To 8
                            Index += 1
                            If Index = RakamınYerleştirileçeğiKutuIndex Then
                                lbl(i1, j1).Text = nRakam.ToString
                                Bulundu = True
                                Exit For
                            End If
                        Next
                        If Bulundu = True Then Exit For
                    Next
            End Select
            Application.DoEvents()
            Dim nnKolon As Byte = nKolon
            Dim nnRakam As Byte = nRakam
            If nKolon = 9 And nRakam = 9 Then
                Return SudokuDoğruDizilmiş()
            Else
                Do While True
                    If nnKolon = 9 Then
                        nnKolon = 1
                        nnRakam += 1
                    Else
                        nnKolon += 1
                    End If
                    If RakamKolondaVar(nnRakam, nnKolon) = False Then
                        Exit Do
                    End If
                Loop
            End If
            If RakamıKolonunUygunYerineYerleştir(nnRakam, nnKolon) = True Then
                Return True
            Else
                Index = 0
                Bulundu = False
                Select Case nKolon
                    Case 1
                        For i1 As Byte = 0 To 2
                            For j1 As Byte = 0 To 2
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                    Case 2
                        For i1 As Byte = 0 To 2
                            For j1 As Byte = 3 To 5
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                    Case 3
                        For i1 As Byte = 0 To 2
                            For j1 As Byte = 6 To 8
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next

                    Case 4
                        For i1 As Byte = 3 To 5
                            For j1 As Byte = 0 To 2
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next

                    Case 5
                        For i1 As Byte = 3 To 5
                            For j1 As Byte = 3 To 5
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                    Case 6
                        For i1 As Byte = 3 To 5
                            For j1 As Byte = 6 To 8
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                    Case 7
                        For i1 As Byte = 6 To 8
                            For j1 As Byte = 0 To 2
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                    Case 8
                        For i1 As Byte = 6 To 8
                            For j1 As Byte = 3 To 5
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                    Case 9
                        For i1 As Byte = 6 To 8
                            For j1 As Byte = 6 To 8
                                Index += 1
                                If Index = RakamınYerleştirileçeğiKutuIndex Then
                                    lbl(i1, j1).Text = ""
                                    Bulundu = True
                                    Exit For
                                End If
                            Next
                            If Bulundu = True Then Exit For
                        Next
                End Select
                Application.DoEvents()
            End If
        Next
        Return False
    End Function
    Public Function RakamKolondaVar(ByVal nRakam As Byte, ByVal nKolon As Byte) As Boolean
        Select Case nKolon
            Case 1
                For i As Byte = 0 To 2
                    For j As Byte = 0 To 2
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 2
                For i As Byte = 0 To 2
                    For j As Byte = 3 To 5
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 3
                For i As Byte = 0 To 2
                    For j As Byte = 6 To 8
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 4
                For i As Byte = 3 To 5
                    For j As Byte = 0 To 2
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 5
                For i As Byte = 3 To 5
                    For j As Byte = 3 To 5
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 6
                For i As Byte = 3 To 5
                    For j As Byte = 6 To 8
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 7
                For i As Byte = 6 To 8
                    For j As Byte = 0 To 2
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 8
                For i As Byte = 6 To 8
                    For j As Byte = 3 To 5
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
            Case 9
                For i As Byte = 6 To 8
                    For j As Byte = 6 To 8
                        If lbl(i, j).Text = nRakam.ToString Then
                            Return True
                        End If
                    Next
                Next
        End Select
        Return False
    End Function

End Module
