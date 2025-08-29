Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class Form4
    Inherits Form

    Private Shadows parentForm As Form1
    Private categoria As String
    Private bottoniMenu As New List(Of TransparentButton)
    Private btnChiudi As TransparentButton
    Private pergamenaImage As Image
    
    ' Tastiera virtuale


    ' Funzioni di portabilità standardizzate
    Private Shared Function GetWidth(percentage As Double) As Integer
        Return CInt(Screen.PrimaryScreen.WorkingArea.Width * percentage)
    End Function

    Private Shared Function GetHeight(percentage As Double) As Integer
        Return CInt(Screen.PrimaryScreen.WorkingArea.Height * percentage)
    End Function

    Private Shared Function GetSpacing(percentage As Double) As Integer
        Dim maxSize = Screen.PrimaryScreen.WorkingArea.Size
        Return CInt(Math.Min(maxSize.Width, maxSize.Height) * percentage)
    End Function

    Public Property DatiDisponibili As Boolean = True

    Public Sub New(parent As Form1)
        InitializeComponent()
        parentForm = parent
        ConfiguraForm()
        DeterminaCategoria()
        
        ' Controllo immediato se esistono dati per la categoria
        If Not VerificaEsistenzaDati() Then
            MessageBox.Show($"Nessun dato trovato per la categoria '{categoria}'.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            DatiDisponibili = False
            Me.Close()
            Return
        End If
        
        CreaTitolo()
        CaricaBottoniMenu()
        CreaBottoneChiudi()
        CaricaPergamena()

        AdattaDimensioniFinali()
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.ResumeLayout(False)
    End Sub

    Private Sub ConfiguraForm()
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.BackColor = Color.FromArgb(255, 248, 220)
        Me.Size = New Size(GetWidth(0.7), GetHeight(0.8)) ' Aumentato per compensare bottoni più grandi
    End Sub

    Private Sub DeterminaCategoria()
        categoria = "primi" ' Default
        If parentForm?.dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = parentForm.dgvOrdini.CurrentCell.RowIndex
            Dim descrizione As String = parentForm.dgvOrdini.Rows(riga).Cells(1).Value?.ToString()
            If Not String.IsNullOrEmpty(descrizione) Then
                categoria = descrizione
            End If
        End If
    End Sub

    Private Sub CreaTitolo()
        Dim lblTitolo As New Label With {
            .Text = "MENU " & categoria.ToUpper(),
            .Font = New Font("Arial", GetSpacing(0.015), FontStyle.Bold), ' Font adattivo
            .ForeColor = Color.Brown,
            .BackColor = Color.Transparent,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(0, GetHeight(0.03)),
            .Size = New Size(Me.ClientSize.Width, GetHeight(0.08)),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        Me.Controls.Add(lblTitolo)
    End Sub

    Private Sub CaricaBottoniMenu()
        Try
            Dim pietanze = CaricaPietanzeDalDatabase()
            If pietanze.Count = 0 Then Return

            pietanze.Sort(Function(x, y) x.Nome.CompareTo(y.Nome))
            CreaBottoniPietanze(pietanze)

        Catch ex As Exception
            MessageBox.Show("Errore nel caricamento del menu: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function CaricaPietanzeDalDatabase() As List(Of (Nome As String, Prezzo As Decimal))
        Dim pietanze As New List(Of (Nome As String, Prezzo As Decimal))
        Using conn As OleDbConnection = Form1.GetConnection()
            If conn Is Nothing Then Return pietanze
            Dim query As String = $"SELECT {categoria}, prezzo_{categoria} FROM primi WHERE {categoria} IS NOT NULL AND {categoria} <> ''"
            Using cmd As New OleDbCommand(query, conn)
                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        pietanze.Add((reader(categoria).ToString(), Convert.ToDecimal(reader($"prezzo_{categoria}"))))
                    End While
                End Using
            End Using
        End Using
        Return pietanze
    End Function

    Private Sub CreaBottoniPietanze(pietanze As List(Of (Nome As String, Prezzo As Decimal)))
        ' Calcola dimensioni adattive per i bottoni
        Dim btnWidth As Integer = GetWidth(0.15)  ' 15% della larghezza schermo (aumentato da 12%)
        Dim btnHeight As Integer = GetHeight(0.08) ' 8% dell'altezza schermo (aumentato da 6%)
        Dim spacing As Integer = GetSpacing(0.01) ' Spaziatura adattiva (aumentata)
        Dim startX As Integer = GetWidth(0.02)     ' Margine sinistro 2% (ridotto per compensare)
        Dim startY As Integer = GetHeight(0.12)    ' Margine superiore 12%

        ' Determina numero colonne in base al numero di pietanze e dimensione schermo
        Dim numColumns As Integer
        If pietanze.Count <= 8 Then
            numColumns = 2
        ElseIf pietanze.Count <= 15 Then
            numColumns = 3
        Else
            numColumns = 4
        End If

        ' Adatta colonne per schermi piccoli
        If GetWidth(1.0) < 1200 Then
            numColumns = Math.Min(numColumns, 3)
        End If
        If GetWidth(1.0) < 800 Then
            numColumns = Math.Min(numColumns, 2)
        End If

        Dim row As Integer = 0
        Dim col As Integer = 0

        For Each pietanza In pietanze
            Dim btn As New TransparentButton With {
                    .Text = pietanza.Nome,
                    .Size = New Size(btnWidth, btnHeight),
                    .Location = New Point(startX + col * (btnWidth + spacing), startY + row * (btnHeight + spacing)),
                    .Tag = New With {.Nome = pietanza.Nome, .Prezzo = pietanza.Prezzo},
                    .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold) ' Font adattivo
                }
            AddHandler btn.Click, AddressOf BottonePietanza_Click
            Me.Controls.Add(btn)
            bottoniMenu.Add(btn)
            col += 1
            If col >= numColumns Then
                col = 0
                row += 1
            End If
        Next
    End Sub

    Private Sub CreaBottoneChiudi()
        Dim btnWidth As Integer = GetWidth(0.15) ' Aumentato per coerenza
        Dim btnHeight As Integer = GetHeight(0.08) ' Aumentato per coerenza

        btnChiudi = New TransparentButton With {
            .Text = "CHIUDI",
            .Size = New Size(btnWidth, btnHeight),
            .BackColor = Color.FromArgb(255, 140, 0),
            .ForeColor = Color.White,
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold) ' Font adattivo
        }

        AddHandler btnChiudi.Click, Sub() Me.Close()
        Me.Controls.Add(btnChiudi)
    End Sub

    Private Sub AdattaDimensioniFinali()
        If bottoniMenu.Count = 0 Then Return

        ' Calcola dimensioni adattive
        Dim btnWidth As Integer = GetWidth(0.15) ' Aumentato per coerenza
        Dim btnHeight As Integer = GetHeight(0.08) ' Aumentato per coerenza
        Dim spacing As Integer = GetSpacing(0.01) ' Aumentato per coerenza
        Dim startX As Integer = GetWidth(0.02) ' Ridotto per compensare
        Dim startY As Integer = GetHeight(0.12)
        Dim marginBottom As Integer = GetHeight(0.02)

        ' Determina numero colonne
        Dim numColumns As Integer
        If bottoniMenu.Count <= 8 Then
            numColumns = 2
        ElseIf bottoniMenu.Count <= 15 Then
            numColumns = 3
        Else
            numColumns = 4
        End If

        ' Adatta colonne per schermi piccoli
        If GetWidth(1.0) < 1200 Then
            numColumns = Math.Min(numColumns, 3)
        End If
        If GetWidth(1.0) < 800 Then
            numColumns = Math.Min(numColumns, 2)
        End If

        Dim maxRow As Integer = (bottoniMenu.Count - 1) \ numColumns

        ' Posiziona il bottone "Chiudi"
        Dim xChiudi As Integer = startX + (numColumns - 1) * (btnWidth + spacing)
        Dim yChiudi As Integer = startY + (maxRow * (btnHeight + spacing)) + btnHeight + marginBottom
        btnChiudi.Location = New Point(xChiudi, yChiudi)

        ' Calcola dimensioni form
        Dim clientWidth As Integer = startX + (numColumns * btnWidth) + ((numColumns - 1) * spacing) + startX
        Dim clientHeight As Integer = btnChiudi.Bottom + marginBottom
        Me.ClientSize = New Size(clientWidth, clientHeight)

        ' Limita alle dimensioni dello schermo
        Dim maxWidth As Integer = Screen.PrimaryScreen.WorkingArea.Width - 50
        Dim maxHeight As Integer = Screen.PrimaryScreen.WorkingArea.Height - 50
        If Me.Width > maxWidth Then Me.Width = maxWidth
        If Me.Height > maxHeight Then Me.Height = maxHeight
    End Sub

    Private Sub BottonePietanza_Click(sender As Object, e As EventArgs)
        Dim btn As TransparentButton = DirectCast(sender, TransparentButton)
        Dim dati As Object = btn.Tag

        If parentForm?.dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = parentForm.dgvOrdini.CurrentCell.RowIndex
            AggiornaRigaOrdine(riga, dati)
            parentForm.AggiornaTotaleGenerale()
            Me.Close()
        End If
    End Sub

    Private Sub AggiornaRigaOrdine(riga As Integer, dati As Object)
        parentForm.dgvOrdini.Rows(riga).Cells(1).Value = CType(dati.Nome, String)
        parentForm.dgvOrdini.Rows(riga).Cells(2).Value = CType(dati.Prezzo, Decimal).ToString("F2") & " €"

        ' Calcola totale se quantità presente
        Dim quantitaStr As String = parentForm.dgvOrdini.Rows(riga).Cells(0).Value?.ToString()
        If Not String.IsNullOrEmpty(quantitaStr) AndAlso Decimal.TryParse(quantitaStr, Nothing) Then
            Dim quantita As Decimal = Convert.ToDecimal(quantitaStr)
            Dim totale As Decimal = quantita * CType(dati.Prezzo, Decimal)
            parentForm.dgvOrdini.Rows(riga).Cells(3).Value = totale.ToString("F2") & " €"
        End If
    End Sub

    Private Sub CaricaPergamena()
        Try
                    ' Percorso per l'immagine pergamena
        Dim percorsoPergamena As String = "C:\rist_22\pergamena.gif"
            pergamenaImage = If(System.IO.File.Exists(percorsoPergamena),
                              Image.FromFile(percorsoPergamena),
                              CreaPergamenaFallback())

            If pergamenaImage IsNot Nothing Then
                Me.BackgroundImage = pergamenaImage
                Me.BackgroundImageLayout = ImageLayout.Stretch
            End If
        Catch ex As Exception
            ' Fallback silenzioso
        End Try
    End Sub

    Private Function CreaPergamenaFallback() As Image
        Dim bmp As New Bitmap(400, 300)
        Using g As Graphics = Graphics.FromImage(bmp)
            Using brush As New SolidBrush(Color.FromArgb(255, 248, 220))
                g.FillRectangle(brush, 0, 0, 400, 300)
            End Using
            Using pen As New Pen(Color.FromArgb(255, 200, 150), 3)
                g.DrawRectangle(pen, 2, 2, 396, 296)
            End Using
            Using brush As New SolidBrush(Color.FromArgb(100, 0, 0, 0))
                g.FillRectangle(brush, 5, 5, 390, 290)
            End Using
        End Using
        Return bmp
    End Function

    Private Function VerificaEsistenzaDati() As Boolean
        Try
            Using conn As OleDbConnection = Form1.GetConnection()
                If conn Is Nothing Then Return False
                
                Dim query As String = $"SELECT COUNT(*) FROM primi WHERE {categoria} IS NOT NULL AND {categoria} <> ''"
                Using cmd As New OleDbCommand(query, conn)
                    conn.Open()
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function


End Class