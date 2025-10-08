Imports System.ComponentModel
Imports System.Drawing.Printing
Public Class frmSudokuNedirVeNasılOynanır
    Dim SayfaNo As Byte
    Private Sub frmSudokuNedirVeNasılOynanır_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SayfaNo = 0
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If PrintPreviewControl1.Zoom < 2 Then
            PrintPreviewControl1.Zoom += 0.1
            lblZoom.Text = "%" + (100 * PrintPreviewControl1.Zoom).ToString
            Button2.Enabled = True
            Button2.BackgroundImage = picKüçült.Image
            If PrintPreviewControl1.Zoom + 0.1 > 2.1 Then
                Button1.BackgroundImage = picBüyütMat.Image
                Button1.Enabled = False
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If PrintPreviewControl1.Zoom > 0.6 Then
            PrintPreviewControl1.Zoom -= 0.1
            lblZoom.Text = "%" + (100 * PrintPreviewControl1.Zoom).ToString
            Button1.Enabled = True
            Button1.BackgroundImage = picBüyüt.Image
            If PrintPreviewControl1.Zoom - 0.1 < 0.5 Then
                Button2.BackgroundImage = picKüçültMat.Image
                Button2.Enabled = False
            End If

        End If

    End Sub

    Private Sub frmSudokuNedirVeNasılOynanır_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Form1.Show()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        SayfaNo += 1
        Dim BaşlangıcX As Integer = 40
        Dim BaşlangıcY As Integer = 60
        Dim BaşlıkFont As Font = New Font("Microsoft Sans Serif", 16, FontStyle.Bold)
        Dim NormalFont As Font = New Font("Microsoft Sans Serif", 10)
        Dim KalınFont As Font = New Font("Microsoft Sans Serif", 10, FontStyle.Bold)
        Dim nBurs As Brush = Brushes.Black
        Dim SatıBaşıGirintisi As Integer = 30
        Dim dy As Byte = 18
        Dim X As Integer = BaşlangıcX
        Dim sbX As Integer = BaşlangıcX + SatıBaşıGirintisi
        Dim Y As Integer = BaşlangıcY
        Select Case SayfaNo
            Case 1
                e.Graphics.DrawString("Sudoku Nedir?", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("Sudoku, Japonya'da popüler olan bir bulmaca türüdür. İlk kez 1984 yılında Japonya'da bulmaca olarak yayınlanan ve ", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("kısa sürede rağbet gören sudoku önceleri farklı isimlerle anılmıştır. Ancak zaman içerisinde şu anki ismine kavuşmuştur.", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Japoncada sayıların tek olması manasına gelen ", NormalFont, nBurs, X, Y)
                e.Graphics.DrawString("'Suuji Wa Dokishin Ni Kagiru'", KalınFont, nBurs, X + 292, Y)
                e.Graphics.DrawString("kelimelerinin kısaltması olan sudoku ", NormalFont, nBurs, X + 492, Y)
                Y += dy
                e.Graphics.DrawString("anavatanı Japonya'da popüler olmuştur.", NormalFont, nBurs, X, Y)
                Y += dy + 30
                e.Graphics.DrawImage(picÖrnek1.Image, X + 170, Y + 10)
                Y += 480
                e.Graphics.DrawString("Yukarıda Şekil 1'deki resminde görüldüğü gibi sudoku, standart biçimde oluşturulmuş 9×9 boyutlarında bir diyagram", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("üzerinde çözülen ve her satırda, her sütunda ve her 3×3 boyutluk karede, 1’den 9’a kadar olan rakamların birer kez yer", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("alması gerektiği temeline dayanan bir zeka oyunu çeşididir.", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Oyunu tarif etmek için ise 'rakam yerleştirme' demek yerinde olacaktır.", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("Sudoku bulmacaları, büyüklüğüne ve çesidine göre isimlendirilmiştir. En meşhur olan resimde gördüğümüz 9x9", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("boyutlarındaki Klasik Sudoku çeşididir. Klasik sudoku, 9x9 boyutlarında, 9'ar karelik 9 blogtaki 81 kareden oluşmaktadır", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("1'den 9 kadar olan rakamlar bu 81 kareye belirlenmiş kurallara göre yerleştirilerek oynanır.", NormalFont, nBurs, X, Y)
                Y += dy + 10
                e.Graphics.DrawString("Sudoku Nasıl Oynanır?", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 30
                e.Graphics.DrawImage(picÖrnek2.Image, X + 60, Y)
                e.Graphics.DrawImage(picÖrnek3.Image, X + 400, Y)

                e.Graphics.DrawString(SayfaNo.ToString, NormalFont, nBurs, 800, 1140)

                PrintPreviewControl1.Rows += 1
                e.HasMorePages = True

            Case 2

                e.Graphics.DrawString("Bir sudoku bulmacasında Şekil 2'deki gibi bazı rakamlar sudoku içine yerleştirilmiş olarak verilir. Geriye kalan", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("rakamlar ise altta belirtilen kurallar çerçevesinde yerleştirilmesi istenir.", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Tüm sudoku çeşitleri için geçerli olan üç temel kural vardır.", NormalFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("* Her satırda tüm rakamlar bulunmalı ve bu rakamlar sadece birer defa yer almalıdır.", NormalFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("* Her sütunda tüm rakamlar bulunmalı ve bu rakamlar sadece birer defa yer almalıdır.", NormalFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("* Her blokta tüm rakamlar bulunmalı ve bu rakamlar sadece birer defa yer almalıdır.", NormalFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("Şekil 2'deki sudoku sorusunun çözümü Şekil 3'de verilmiştir..", NormalFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("Sudoku Çözme Yöntemleri:", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawString("Hızlı bir sudoku çözer olmak için bazı püf noktaları bilmek gereklidir. Temel çözme stratejileri yanında zor sudoku", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("sorularını çözebilmek, özel çözme teknikleri gerektirir. Öğrenmek için aşağıdaki yöntemleri inceleyiniz.", NormalFont, nBurs, X, Y)
                Y += dy + 10
                e.Graphics.DrawString("Yöntem 1:", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 30
                e.Graphics.DrawImage(picÖrnek4.Image, X + 60, Y)
                e.Graphics.DrawImage(picÖrnek5.Image, X + 400, Y)
                Y += dy + 300
                e.Graphics.DrawString("Şekil 4'de 1. satırda e1 hücresi boştur. Her satırda 1'den 9'a kadar olan rakamlar bulunmalıdır. Bu satıra", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("baktığımızda(1.satır) 1 rakamının eksik olduğunu görürüz. Yani e1 hücresine 1 rakamı gelmelidir(Şekil 5).", NormalFont, nBurs, X, Y)
                Y += dy + 30
                e.Graphics.DrawImage(picÖrnek6.Image, X + 60, Y)
                e.Graphics.DrawImage(picÖrnek7.Image, X + 400, Y)
                Y += dy + 320
                e.Graphics.DrawString("Benzer şekilde Şekil 6'da f sütununda yanlızca bir hücre boştur. Bu hücre f2 hücresidir. f sütununda", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("bulunan rakamlar; 1, 2, 3, 4, 6, 7, 8, 9 . Eksik olan rakam 5 rakamıdır. f2 hücresine 5 gelmelidi(Şekil 7). ", NormalFont, nBurs, X, Y)

                e.Graphics.DrawString(SayfaNo.ToString, NormalFont, nBurs, 800, 1140)

                PrintPreviewControl1.Rows += 1
                e.HasMorePages = True

            Case 3
                e.Graphics.DrawImage(picÖrnek8.Image, X + 60, Y)
                e.Graphics.DrawImage(picÖrnek9.Image, X + 400, Y)
                Y += dy + 320
                e.Graphics.DrawString("Şekil 8'deki tabloda 5. blogta yanlızca bir hücre boştur. Bu hücre d5 hücresidir. Tüm bloglarda 1'den 9'a kadar", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("tüm rakamlar bulunmalıdır. 5. blogta bulunan rakamlar;1, 2, 3, 4, 5, 6, 7, 8 . Eksik olan rakam 9 rakamıdır. d5 hücresine", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("9 gelmelidir(Şekil 9). ", NormalFont, nBurs, X, Y)
                Y += dy + 10
                e.Graphics.DrawString("Yöntem 2:", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 30
                e.Graphics.DrawImage(picÖrnek10.Image, X + 60, Y)
                e.Graphics.DrawImage(picÖrnek11.Image, X + 400, Y)
                Y += dy + 320
                e.Graphics.DrawString("Örneğin Şekil 10'daki tabloda 3. blokta 4 rakamının olmadığını görürüz. Bu bloğa 4 rakamının hangi hücreye", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("yazılabileceğini bulalım.", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString(" 1. satırdaki f1 hücresinde(pembe renkli hücre) 4 rakamı olduğu için bu satırdaki diğer hücrelere bir daha 4 yazılamaz.", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("3. blogtaki h1 hücresi 1. satırda bulunduğu için bu hücreye 4 rakamı gelemez(Şekil 10'da 3. blogtaki üzeri", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("çizili olan hücreler).", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Aynı şekilde 2. satırdaki b2 hücresinde(Pembe renkli hücre) de 4 rakamı olduğu için bu satırdaki diğer hücrelere bir daha", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("4 rakamı yazılamaz. g2 ve i2 hücreleri 2. satırda bulunduğu için bu hücrelere de 4 rakamı gelemez(Şekil 10'da", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("3. bloktaki üzeri çizili olan hücreler).", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Yine aynı şekilde g sütunundaki g7 hücresinde(Pembe renkli hücre) 4 rakamı olduğu için bu sütundaki diğer hücrelere", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString(" bir daha 4 rakamı yazılamaz. g3 hücresi g sütununda olduğu için bu hücreye 4 rakamı gelemez.", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Şimdi 3. blogta 4 rakamının gelemiyeceği hücreler sunlardır; h1, g2, i2, g3. Bu hücrelerin dışında 3. blogta 4", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("rakamının gelebileceği tek bir hücre kalıyor, o da h3 hücresi. Şekil 11'de görüldüğü gibi.", NormalFont, nBurs, X, Y)

                e.Graphics.DrawString(SayfaNo.ToString, NormalFont, nBurs, 800, 1140)

                PrintPreviewControl1.Rows += 1
                e.HasMorePages = True

            Case 4
                e.Graphics.DrawString("Bir Hücreye Gelebilecek Olası Rakamları Hesaplama:", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 10
                e.Graphics.DrawImage(picÖrnek12.Image, X + 170, Y + 10)
                Y += 360
                e.Graphics.DrawString("Şimdi Şekil 12'deki tabloda c4 hücresine gelebilecek olası rakamları bulalım.", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("Bir satırda yazılı olan rakamlar o satırın boş hücrelerine yazılamaz. Çünkü yazılırsa rakam iki kez tekrarlanmış olur.", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("Şekil 13'deki tabloda 4. satırda bulunan rakamlar; 3, 2, 8, 7, 5'dir. c4 hücresi 4. satırda bulunduğundan bu hücreye 3, 2, 8, 7,", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("5 rakamları yazılamaz.  ", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("c4 hücresi aynı zamanda c sütununda da bulunmaktadır. O halde c sütununda yazılı olan rakamlar c4 hücresine gelemez.", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("Bu rakamlar; 2, 5, 1, 4'dir. c4 hücresi c sütununda bulunduğundan c4 hücresine gelemeyecek rakamlar; 2, 5, 1, 4'dir. ", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Bir de c4 hücresi 4. blogta bulunmaktadır. 4. blogta yazılı rakamlar c4 hücresine yazılamaz. c4 hücresinin 4. blogta", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("olması nedeniyle bu hücreye gelemeyecek rakamlar; 1, 2, 3'dir.", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("Özetlersek c4 hücresine bulunduğu satırdaki, bulunduğu sütundaki ve bulunduğu bloktaki yazılı olan rakamlar yazılamaz.", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("Bu rakamların hepsi; 1, 2, 3, 4, 5, 7, 8'dir. Bunların dışındaki rakamlar c4 hücresine yazılabilir. O halde c4 hücresine", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("yazılabilecek rakamlar; 6, 9'dir.", NormalFont, nBurs, X, Y)
                Y += dy + 10
                e.Graphics.DrawString("Yöntem 3:", BaşlıkFont, nBurs, sbX, Y)
                Y += dy + 20
                e.Graphics.DrawImage(picÖrnek13.Image, X, Y)
                Y += dy + 7
                e.Graphics.DrawString("Bu yöntemde bir blogtaki boş hücrelere gelebilecek olası tüm", NormalFont, nBurs, X + 400, Y)
                Y += dy
                e.Graphics.DrawString("rakamlar bulunur.", NormalFont, nBurs, X + 365, Y)
                Y += dy
                e.Graphics.DrawString("Örneğin Şekil 13'deki 4. bloktaki boş hücrelere gelebilecek ", NormalFont, nBurs, X + 400, Y)
                Y += dy
                e.Graphics.DrawString("olası rakamları bulalım. 4. blogtaki boş hücreler; b4, c4, a5, b5, c5,", NormalFont, nBurs, X + 365, Y)
                Y += dy
                e.Graphics.DrawString("a6'dir. Bu hücrelere gelebilecek olası rakamlar aşağıda verilmiştir.", NormalFont, nBurs, X + 365, Y)
                Y += dy + 10
                e.Graphics.DrawString("b4 ------------>6             c4------------->6,9", NormalFont, nBurs, X + 450, Y)
                Y += dy
                e.Graphics.DrawString("a5 ------------>5,8,9      b5------------->5,7", NormalFont, nBurs, X + 450, Y)
                Y += dy
                e.Graphics.DrawString("c5 ------------>7,8,9      a6------------->4,8", NormalFont, nBurs, X + 450, Y)
                Y += dy + 10
                e.Graphics.DrawString("b4 hücresine gelebilecek olası rakamlara baktığımızda,", NormalFont, nBurs, X + 400, Y)
                Y += dy
                e.Graphics.DrawString(" yanlızca 6 rakamının gelebileceğini görüyoruz. b4 hücresine 6", NormalFont, nBurs, X + 365, Y)
                Y += dy
                e.Graphics.DrawString("rakamından başka yazılabilecek hiçbir rakam olmadığı için, bu", NormalFont, nBurs, X + 365, Y)
                Y += dy
                e.Graphics.DrawString("hücreye yanlızca 6 rakamı yazılabilir.", NormalFont, nBurs, X + 365, Y)
                Y += dy
                e.Graphics.DrawString("Madem b4 hücresine 6 rakamı gelebilir diğer hücrelerin 6", NormalFont, nBurs, X + 400, Y)
                Y += dy
                e.Graphics.DrawString("gelme ihtimallerini silmemiz gerekir. Diğer hücrelerden 6 gelme ", NormalFont, nBurs, X + 365, Y)
                Y += dy
                e.Graphics.DrawString("ihtimallerini silersek aşağıdaki yeni durum oluşur.", NormalFont, nBurs, X + 365, Y)
                Y += dy + 10
                e.Graphics.DrawString("b4 ------------>6             c4------------->9", NormalFont, nBurs, X + 450, Y)
                Y += dy
                e.Graphics.DrawString("a5 ------------>5,8,9      b5------------->5,7", NormalFont, nBurs, X + 450, Y)
                Y += dy
                e.Graphics.DrawString("c5 ------------>7,8,9      a6------------->4,8", NormalFont, nBurs, X + 450, Y)
                Y += dy + 10
                e.Graphics.DrawString("Bu yeni duruma baktığımızda c4 hücresine yanlızca 9 rakamının gelebileceğini görürüz. Diğer hücrelerden 9 gelme", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("ihtimallerini silersek aşağıdaki yeni durum oluşur.", NormalFont, nBurs, X, Y)

                e.Graphics.DrawString(SayfaNo.ToString, NormalFont, nBurs, 800, 1140)

                PrintPreviewControl1.Rows += 1
                e.HasMorePages = True

            Case 5
                e.Graphics.DrawString("b4 ------------>6             c4------------->9", NormalFont, nBurs, X + 50, Y)
                Y += dy
                e.Graphics.DrawString("a5 ------------>5,8         b5------------->5,7", NormalFont, nBurs, X + 50, Y)
                Y += dy
                e.Graphics.DrawString("c5 ------------>7,8          a6------------->4,8", NormalFont, nBurs, X + 50, Y)
                Y += dy + 10
                e.Graphics.DrawString("Bu yeni duruma baktığımızda 4 rakamının yanlızca a6 hücresine gelebileceği ihtimalinin olduğu görülüyor. Diger", NormalFont, nBurs, sbX, Y)
                Y += dy
                e.Graphics.DrawString("hücrelerin olası gelebilecek rakamlar listesinde 4 rakamının bulunmadığı görülmektedir. 4 rakamı yanlızca a6 hücresinin olası", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("gelebilecek rakamlar listesinde bulunmaktadır. Demekki 4 rakamı a6 hücresine gelebilir. Bu yeni duruma göre listeyi", NormalFont, nBurs, X, Y)
                Y += dy
                e.Graphics.DrawString("yenilersek aşağıdaki gibi liste oluşur.", NormalFont, nBurs, X, Y)
                Y += dy + 10
                e.Graphics.DrawString("b4 ------------>6             c4------------->9", NormalFont, nBurs, X + 50, Y)
                Y += dy
                e.Graphics.DrawString("a5 ------------>5,8          b5------------->5,7", NormalFont, nBurs, X + 50, Y)
                Y += dy
                e.Graphics.DrawString("c5 ------------>7,8          a6------------->4", NormalFont, nBurs, X + 50, Y)
                Y += dy + 10
                e.Graphics.DrawString("b4, c4 ve a6 hücrelerine hangi rakamların geldiğini bulmuş olduk. Bu yeni durumu aşağıdaki Şekil 14'de görülmektedir.", NormalFont, nBurs, sbX, Y)
                Y += dy + 20
                e.Graphics.DrawImage(picÖrnek14.Image, X + 200, Y)

                e.Graphics.DrawString(SayfaNo.ToString, NormalFont, nBurs, 800, 1140)


        End Select
    End Sub
End Class