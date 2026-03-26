Imports System.Drawing
Imports System.Drawing.Printing
Imports BarcodeLib

Public Class Form1

    Private barcodeImage As Image

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' ボタン押下でバーコードを生成して印刷
        GenerateBarcode("A12345B") ' NW7は先頭と末尾にA~Dなどの文字が必要
        PrintBarcode()
    End Sub

    Private Sub GenerateBarcode(data As String)
        ' BarcodeLibを使用してCodabar(NW7)バーコードを生成
        Dim barcode As New Barcode()
        barcode.IncludeLabel = True
        barcode.Alignment = BarcodeLib.AlignmentPositions.CENTER

        ' NW7(Codabar)形式でバーコード生成
        barcodeImage = barcode.Encode(BarcodeLib.TYPE.Codabar, data, Color.Black, Color.White, 300, 100)
    End Sub

    Private Sub PrintBarcode()
        Dim pd As New PrintDocument()
        AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage
        pd.Print() ' プリンタで直接印刷
    End Sub

    Private Sub pd_PrintPage(sender As Object, e As PrintPageEventArgs)
        ' バーコード画像があれば印刷
        If barcodeImage IsNot Nothing Then
            e.Graphics.DrawImage(barcodeImage, 50, 50)
        Else
            e.Graphics.DrawString("バーコード画像がありません", New Font("MS Gothic", 10), Brushes.Black, 50, 50)
        End If

        ' 送り状の住所や氏名などを描画する場合
        e.Graphics.DrawString("宛先：山田太郎 〒123-4567 神奈川県都筑区",
                              New Font("MS Gothic", 10), Brushes.Black, 50, 160)

        e.HasMorePages = False
    End Sub

End Class
