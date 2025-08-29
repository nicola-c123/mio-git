Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.OleDb

Public Class Form6
    Inherits Form
    
    Private Shadows parentForm As Form1
    Private framePasta As Panel
    Private frameIngredienti As Panel
    Private lblTitoloPasta As Label
    Private lblTitoloIngredienti As Label
    Private btnConferma As Button
    Private btnAnnulla As Button
    
    ' Controlli dinamici
    Private optionButtons As New List(Of RadioButton)
    Private checkButtons As New List(Of CheckBox)
    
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
    
    Private Shared ReadOnly FRAME_COLOR As Color = Color.FromArgb(255, 140, 0) ' Arancione del progetto
    
    Public Sub New(parent As Form1)
        Me.parentForm = parent
        InitializeForm()
        CreaFrame()
        CaricaDati()
        AddHandler Me.Paint, AddressOf Form6_Paint
    End Sub
    
    Private Sub InitializeForm()
        Me.Text = "Scelta Libera Primi"
        ' Le dimensioni verranno calcolate dinamicamente in base al contenuto
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(255, 228, 196)
    End Sub
    
    Private Sub CreaFrame()
        ' Le dimensioni verranno calcolate dinamicamente in base al contenuto
        Dim marginTop As Integer = GetHeight(0.05)      ' 5% dell'altezza schermo
        Dim marginLeft As Integer = GetWidth(0.03)      ' 3% della larghezza schermo
        Dim frameSpacing As Integer = GetWidth(0.02)    ' 2% della larghezza schermo
        
        ' Dimensioni temporanee che verranno aggiornate dopo il caricamento dei dati
        Dim frameHeight As Integer = GetHeight(0.5)     ' 50% dell'altezza schermo
        Dim framePastaWidth As Integer = GetWidth(0.25) ' 25% della larghezza schermo
        Dim frameIngredientiWidth As Integer = GetWidth(0.45) ' 45% della larghezza schermo
        
        ' Frame Pasta (sinistra)
        framePasta = New Panel With {
            .Location = New Point(marginLeft, marginTop),
            .Size = New Size(framePastaWidth, frameHeight),
            .BackColor = FRAME_COLOR,
            .BorderStyle = BorderStyle.FixedSingle
        }
        
        lblTitoloPasta = New Label With {
            .Text = "PASTA",
            .Location = New Point(0, GetHeight(0.01)),
            .Size = New Size(framePastaWidth, GetHeight(0.03)), ' Larghezza esatta del frame
            .Font = New Font("Arial", GetSpacing(0.017), FontStyle.Bold), ' +20% da 0.014 a 0.017
            .ForeColor = Color.FromArgb(34, 139, 34), ' Verde foresta scuro
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.Transparent ' Sfondo trasparente
        }
        framePasta.Controls.Add(lblTitoloPasta)
        
        ' Frame Ingredienti (destra)
        frameIngredienti = New Panel With {
            .Location = New Point(marginLeft + framePastaWidth + frameSpacing, marginTop),
            .Size = New Size(frameIngredientiWidth, frameHeight),
            .BackColor = FRAME_COLOR,
            .BorderStyle = BorderStyle.FixedSingle
        }
        
        lblTitoloIngredienti = New Label With {
            .Text = "INGREDIENTI",
            .Location = New Point(0, GetHeight(0.01)),
            .Size = New Size(frameIngredientiWidth, GetHeight(0.03)), ' Larghezza esatta del frame
            .Font = New Font("Arial", GetSpacing(0.017), FontStyle.Bold), ' +20% da 0.014 a 0.017
            .ForeColor = Color.FromArgb(34, 139, 34), ' Verde foresta scuro
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.Transparent ' Sfondo trasparente
        }
        frameIngredienti.Controls.Add(lblTitoloIngredienti)
        
        ' Bottoni in basso
        Dim btnWidth As Integer = GetWidth(0.12)   ' 12% della larghezza schermo (aumentato per evitare a capo)
        Dim btnHeight As Integer = GetHeight(0.06) ' 6% dell'altezza schermo (aumentato del 50%)
        Dim btnSpacing As Integer = GetWidth(0.02) ' Spaziatura tra bottoni
        Dim btnY As Integer = marginTop + frameHeight + GetHeight(0.1) ' Aumentato al 10% per consistenza
        
        btnConferma = New Button With {
            .Text = "CONFERMA",
            .Location = New Point(marginLeft + framePastaWidth + frameSpacing + frameIngredientiWidth - btnWidth, btnY),
            .Size = New Size(btnWidth, btnHeight),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", GetSpacing(0.013), FontStyle.Bold) ' Ridotto leggermente per evitare a capo
        }
        AddHandler btnConferma.Click, AddressOf Conferma_Click
        Apply3DStyle(btnConferma)
        
        btnAnnulla = New Button With {
            .Text = "ANNULLA",
            .Location = New Point(marginLeft + framePastaWidth + frameSpacing + frameIngredientiWidth - btnWidth - btnWidth - btnSpacing, btnY),
            .Size = New Size(btnWidth, btnHeight),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", GetSpacing(0.013), FontStyle.Bold) ' Ridotto leggermente per evitare a capo
        }
        AddHandler btnAnnulla.Click, AddressOf Annulla_Click
        Apply3DStyle(btnAnnulla)
        
        Me.Controls.AddRange({framePasta, frameIngredienti, btnConferma, btnAnnulla})
        
        ' Salva i riferimenti per il ridimensionamento dinamico
        Me.Tag = New With {.marginTop = marginTop, .marginLeft = marginLeft, .frameSpacing = frameSpacing}
    End Sub
    
    Private Sub CaricaDati()
        Try
            ' Carica i dati della pasta
            Dim paste As New List(Of String)
            Using conn As OleDbConnection = GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String = "SELECT DISTINCT pasta FROM primi WHERE pasta IS NOT NULL AND pasta <> '' ORDER BY pasta"
                    Using cmd As New OleDbCommand(query, conn)
                        conn.Open()
                        Using reader As OleDbDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                paste.Add(reader("pasta").ToString())
                            End While
                        End Using
                    End Using
                End If
            End Using
            
            ' Calcola dimensioni dinamiche in base al numero di paste
            CalcolaDimensioniDinamiche(paste.Count)
            
            ' Calcola dimensioni adattive per i controlli
            Dim buttonHeight As Integer = GetHeight(0.035) ' 3.5% dell'altezza schermo
            Dim buttonWidth As Integer = GetWidth(0.18)    ' 18% della larghezza schermo
            Dim buttonSpacing As Integer = GetHeight(0.01) ' 1% dell'altezza schermo
            Dim startY As Integer = GetHeight(0.08) ' Aumentata significativamente distanza dai titoli (da 0.05 a 0.08)
            
            ' Crea i RadioButton per la pasta (una colonna verticale)
            For i As Integer = 0 To paste.Count - 1
                Dim rb As New RadioButton With {
                    .Text = paste(i),
                    .Location = New Point(GetWidth(0.005), startY + i * (buttonHeight + buttonSpacing)),
                    .Size = New Size(buttonWidth, buttonHeight),
                    .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold), ' +20% da 0.01 a 0.012
                    .ForeColor = Color.Black,
                    .BackColor = Color.Transparent
                }
                optionButtons.Add(rb)
                framePasta.Controls.Add(rb)
            Next
            
            ' Carica i dati degli ingredienti
            Dim ingredienti As New List(Of String)
            Using conn As OleDbConnection = GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String = "SELECT DISTINCT ingredienti_pasta FROM primi WHERE ingredienti_pasta IS NOT NULL AND ingredienti_pasta <> '' ORDER BY ingredienti_pasta"
                    Using cmd As New OleDbCommand(query, conn)
                        conn.Open()
                        Using reader As OleDbDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                ingredienti.Add(reader("ingredienti_pasta").ToString())
                            End While
                        End Using
                    End Using
                End If
            End Using
            
            ' Determina numero colonne in base alla dimensione schermo
            Dim numColonne As Integer
            If GetWidth(1.0) >= 1200 Then
                numColonne = 2
            Else
                numColonne = 1
            End If
            
            ' Calcola dimensioni per gli ingredienti
            Dim colWidth As Integer = (frameIngredienti.Width - GetWidth(0.02)) \ numColonne
            Dim itemsPerCol As Integer = (ingredienti.Count + numColonne - 1) \ numColonne
            
            ' Crea i CheckBox per gli ingredienti
            For i As Integer = 0 To ingredienti.Count - 1
                Dim col As Integer = i \ itemsPerCol
                Dim row As Integer = i Mod itemsPerCol
                
                Dim cb As New CheckBox With {
                    .Text = ingredienti(i),
                    .Location = New Point(GetWidth(0.005) + col * colWidth, startY + row * (buttonHeight + buttonSpacing)),
                    .Size = New Size(colWidth - GetWidth(0.01), buttonHeight),
                    .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold), ' +20% da 0.01 a 0.012
                    .ForeColor = Color.Black,
                    .BackColor = Color.Transparent
                }
                checkButtons.Add(cb)
                frameIngredienti.Controls.Add(cb)
            Next
            
            ' Ridimensiona il form in base al contenuto effettivo
            RidimensionaFormDinamicamente(paste.Count, ingredienti.Count)
            
        Catch ex As Exception
            MessageBox.Show("Errore nel caricamento dei dati: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub Apply3DStyle(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        AddHandler btn.Paint, AddressOf Button_Paint
        AddHandler btn.MouseDown, AddressOf Button_MouseDown
        AddHandler btn.MouseUp, AddressOf Button_MouseUp
    End Sub
    
    Private Sub Button_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        
        Using shadowBrush As New SolidBrush(Color.FromArgb(110, 0, 0, 0))
            g.FillRectangle(shadowBrush, New Rectangle(5, 5, btn.Width - 5, btn.Height - 5))
        End Using
        
        Using lightPen As New Pen(Color.White, 3)
            g.DrawLine(lightPen, 2, 2, btn.Width - 6, 2)
            g.DrawLine(lightPen, 2, 2, 2, btn.Height - 6)
        End Using
        
        Using btnBrush As New SolidBrush(btn.BackColor)
            g.FillRectangle(btnBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5))
        End Using
        
        Using textBrush As New SolidBrush(btn.ForeColor)
            Dim stringFormat As New StringFormat()
            stringFormat.Alignment = StringAlignment.Center
            stringFormat.LineAlignment = StringAlignment.Center
            g.DrawString(btn.Text, btn.Font, textBrush, 
                        New Rectangle(0, 0, btn.Width - 5, btn.Height - 5), 
                        stringFormat)
        End Using
    End Sub
    
    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(3, 3, 2, 2)
        btn.Invalidate()
    End Sub
    
    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(0, 0, 5, 5)
        btn.Invalidate()
    End Sub
    
    Private Sub Conferma_Click(sender As Object, e As EventArgs)
        ' Trova la pasta selezionata
        Dim pastaSelezionata As String = ""
        For Each rb As RadioButton In optionButtons
            If rb.Checked Then
                pastaSelezionata = rb.Text
                Exit For
            End If
        Next
        
        If String.IsNullOrEmpty(pastaSelezionata) Then
            MessageBox.Show("Seleziona una pasta!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        ' Trova gli ingredienti selezionati
        Dim ingredientiSelezionati As New List(Of String)
        For Each cb As CheckBox In checkButtons
            If cb.Checked Then
                ingredientiSelezionati.Add(cb.Text)
            End If
        Next
        
        ' Crea la descrizione completa
        Dim descrizione As String = pastaSelezionata
        If ingredientiSelezionati.Count > 0 Then
            descrizione &= " con " & String.Join(", ", ingredientiSelezionati)
        End If
        
        ' Applica alla riga attiva in Form1
        If parentForm.dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = parentForm.dgvOrdini.CurrentCell.RowIndex
            parentForm.dgvOrdini.Rows(riga).Cells(1).Value = descrizione
            
            ' Carica il prezzo dal database
            CaricaPrezzoECalcolaTotale(riga, descrizione)
            
            ' Sposta la cella attiva
            parentForm.SpostaCellaAttiva()
        End If
        
        Me.Close()
    End Sub
    
    Private Sub CaricaPrezzoECalcolaTotale(riga As Integer, descrizione As String)
        Try
            ' Trova la pasta selezionata
            Dim pastaSelezionata As String = ""
            For Each rb As RadioButton In optionButtons
                If rb.Checked Then
                    pastaSelezionata = rb.Text
                    Exit For
                End If
            Next
            
            ' Trova gli ingredienti selezionati
            Dim ingredientiSelezionati As New List(Of String)
            For Each cb As CheckBox In checkButtons
                If cb.Checked Then
                    ingredientiSelezionati.Add(cb.Text)
                End If
            Next
            
            Dim prezzoTotale As Decimal = 0
            
            ' Calcola prezzo pasta
            If Not String.IsNullOrEmpty(pastaSelezionata) Then
                Using conn As OleDbConnection = GetConnection()
                    If conn IsNot Nothing Then
                        Dim queryPasta As String = "SELECT prezzo_pasta FROM primi WHERE pasta = ?"
                        Using cmd As New OleDbCommand(queryPasta, conn)
                            cmd.Parameters.AddWithValue("@pasta", pastaSelezionata)
                            conn.Open()
                            Dim prezzoPastaObj = cmd.ExecuteScalar()
                            If prezzoPastaObj IsNot Nothing AndAlso prezzoPastaObj IsNot DBNull.Value Then
                                prezzoTotale += Convert.ToDecimal(prezzoPastaObj)
                            End If
                        End Using
                    End If
                End Using
            End If
            
            ' Calcola prezzo ingredienti
            For Each ingrediente As String In ingredientiSelezionati
                Using conn As OleDbConnection = GetConnection()
                    If conn IsNot Nothing Then
                        Dim queryIngrediente As String = "SELECT prezzo_ingredienti_pasta FROM primi WHERE ingredienti_pasta = ?"
                        Using cmd As New OleDbCommand(queryIngrediente, conn)
                            cmd.Parameters.AddWithValue("@ingrediente", ingrediente)
                            conn.Open()
                            Dim prezzoIngredienteObj = cmd.ExecuteScalar()
                            If prezzoIngredienteObj IsNot Nothing AndAlso prezzoIngredienteObj IsNot DBNull.Value Then
                                prezzoTotale += Convert.ToDecimal(prezzoIngredienteObj)
                            End If
                        End Using
                    End If
                End Using
            Next
            
            ' Applica il prezzo totale
            If prezzoTotale > 0 Then
                parentForm.dgvOrdini.Rows(riga).Cells(2).Value = prezzoTotale.ToString("F2") & " €"
                
                ' Calcolo totale se c'è una quantità
                Dim quantitaStr As String = parentForm.dgvOrdini.Rows(riga).Cells(0).Value?.ToString()
                If Not String.IsNullOrEmpty(quantitaStr) AndAlso Decimal.TryParse(quantitaStr, Nothing) Then
                    Dim quantita As Decimal = Convert.ToDecimal(quantitaStr)
                    Dim totale As Decimal = quantita * prezzoTotale
                    parentForm.dgvOrdini.Rows(riga).Cells(3).Value = totale.ToString("F2") & " €"
                    parentForm.AggiornaTotaleGenerale()
                End If
            End If
            
        Catch ex As Exception
            MessageBox.Show("Errore nel calcolo del prezzo: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub Annulla_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    
    Private Sub CalcolaDimensioniDinamiche(numPaste As Integer)
        ' Calcola le dimensioni ottimali in base al numero di paste
        Dim buttonHeight As Integer = GetHeight(0.035) ' 3.5% dell'altezza schermo
        Dim buttonSpacing As Integer = GetHeight(0.01) ' 1% dell'altezza schermo
        Dim startY As Integer = GetHeight(0.08) ' Aumentata significativamente distanza dai titoli (da 0.05 a 0.08)
        Dim headerHeight As Integer = GetHeight(0.03) ' Aumentata altezza header
        Dim padding As Integer = GetHeight(0.02)
        
        ' Calcola larghezza ottimale per il frame pasta
        Dim buttonWidth As Integer = GetWidth(0.18)
        Dim framePastaWidth As Integer = buttonWidth + GetWidth(0.02) ' Larghezza bottone + margini
        
        ' Calcola altezza necessaria per il frame pasta
        Dim altezzaNecessariaPasta As Integer = startY + (numPaste * (buttonHeight + buttonSpacing)) + padding
        
        ' Limita l'altezza massima al 70% dello schermo
        Dim maxHeight As Integer = GetHeight(0.7)
        Dim framePastaHeight As Integer = Math.Min(altezzaNecessariaPasta, maxHeight)
        
        ' Aggiorna le dimensioni del frame pasta
        framePasta.Height = framePastaHeight
        framePasta.Width = framePastaWidth
        
        ' Aggiorna le dimensioni del titolo pasta
        lblTitoloPasta.Size = New Size(framePastaWidth, GetHeight(0.03))
    End Sub
    
    Private Sub RidimensionaFormDinamicamente(numPaste As Integer, numIngredienti As Integer)
        ' Calcola le dimensioni ottimali per il frame ingredienti
        Dim buttonHeight As Integer = GetHeight(0.035)
        Dim buttonSpacing As Integer = GetHeight(0.01)
        Dim startY As Integer = GetHeight(0.08) ' Aumentata significativamente distanza dai titoli (da 0.05 a 0.08)
        Dim headerHeight As Integer = GetHeight(0.03) ' Aumentata altezza header
        Dim padding As Integer = GetHeight(0.02)
        
        ' Determina numero colonne per ingredienti
        Dim numColonne As Integer
        If GetWidth(1.0) >= 1200 Then
            numColonne = 2
        Else
            numColonne = 1
        End If
        
        ' Calcola righe necessarie per ingredienti
        Dim righeIngredienti As Integer = (numIngredienti + numColonne - 1) \ numColonne
        Dim altezzaNecessariaIngredienti As Integer = startY + (righeIngredienti * (buttonHeight + buttonSpacing)) + padding
        
        ' Limita l'altezza massima al 70% dello schermo
        Dim maxHeight As Integer = GetHeight(0.7)
        Dim frameIngredientiHeight As Integer = Math.Min(altezzaNecessariaIngredienti, maxHeight)
        
        ' Aggiorna le dimensioni del frame ingredienti
        frameIngredienti.Height = frameIngredientiHeight
        
        ' Calcola larghezza ottimale per il frame pasta
        Dim buttonWidth As Integer = GetWidth(0.18)
        Dim framePastaWidth As Integer = buttonWidth + GetWidth(0.02) ' Larghezza bottone + margini
        
        ' Calcola larghezza ottimale per il frame ingredienti (ridotta del 15%)
        Dim colWidth As Integer = (frameIngredienti.Width - GetWidth(0.02)) \ numColonne
        Dim frameIngredientiWidth As Integer = (colWidth * numColonne) + GetWidth(0.04) ' Larghezza colonne + margini
        frameIngredientiWidth = CInt(frameIngredientiWidth * 0.85) ' Riduce del 15%
        
        ' Aggiorna le larghezze dei frame
        framePasta.Width = framePastaWidth
        frameIngredienti.Width = frameIngredientiWidth
        
        ' Aggiorna le dimensioni dei titoli
        lblTitoloPasta.Size = New Size(framePastaWidth, GetHeight(0.03))
        lblTitoloIngredienti.Size = New Size(frameIngredientiWidth, GetHeight(0.03))
        
        ' Riposiziona il frame ingredienti con maggiore distanza
        Dim marginLeft As Integer = GetWidth(0.03)
        Dim frameSpacing As Integer = GetWidth(0.05) ' Aumentata da 0.02 a 0.05 (più distanza)
        frameIngredienti.Location = New Point(marginLeft + framePastaWidth + frameSpacing, framePasta.Location.Y)
        
        ' Calcola altezza totale del form
        Dim btnHeight As Integer = GetHeight(0.06) ' Aumentato del 50% (da 0.04 a 0.06)
        Dim btnSpacing As Integer = GetWidth(0.02)
        Dim marginTop As Integer = GetHeight(0.05)
        Dim btnY As Integer = framePasta.Location.Y + Math.Max(framePasta.Height, frameIngredienti.Height) + GetHeight(0.1) ' Aumentato al 10% (da 0.011 a 0.1)
        
        Dim formHeight As Integer = btnY + btnHeight + GetHeight(0.1) ' Aumentato spazio sotto bottoni al 10%
        Dim formWidth As Integer = marginLeft + framePastaWidth + frameSpacing + frameIngredientiWidth + GetWidth(0.03)
        
        ' Limita le dimensioni massime dello schermo
        Dim maxScreenWidth As Integer = Screen.PrimaryScreen.WorkingArea.Width - 50
        Dim maxScreenHeight As Integer = Screen.PrimaryScreen.WorkingArea.Height - 50
        
        formWidth = Math.Min(formWidth, maxScreenWidth)
        formHeight = Math.Min(formHeight, maxScreenHeight)
        
        ' Disabilita temporaneamente il layout automatico
        Me.SuspendLayout()
        
        ' Ridimensiona il form
        Me.Size = New Size(formWidth, formHeight)
        
        ' Riposiziona i bottoni (assicurandosi che siano dentro il form)
        Dim btnX As Integer = marginLeft + framePastaWidth + frameSpacing + frameIngredientiWidth - btnConferma.Width
        btnConferma.Location = New Point(btnX, btnY)
        btnAnnulla.Location = New Point(btnX - btnAnnulla.Width - btnSpacing, btnY)
        
        ' Riabilita il layout automatico
        Me.ResumeLayout(False)
        
        ' Debug: verifica che i bottoni siano stati posizionati correttamente
        Debug.WriteLine($"Bottoni riposizionati - btnY: {btnY}, btnConferma.Y: {btnConferma.Location.Y}, btnAnnulla.Y: {btnAnnulla.Location.Y}")
    End Sub
    
    Private Shared Function GetConnection() As OleDbConnection
        Try
                    ' Percorso per il database
        Dim dbPath As String = "C:\rist_22\mio_menu_22.accdb"
            If Not System.IO.File.Exists(dbPath) Then
                MessageBox.Show("Database non trovato in: " & dbPath, "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End If
            
            Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & dbPath & ";"
            Return New OleDbConnection(connString)
        Catch ex As Exception
            MessageBox.Show("Errore nella connessione al database: " & ex.Message, "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    
    Private Sub Form6_Paint(sender As Object, e As PaintEventArgs)
        Using pen As New Pen(Color.Black, 2)
            e.Graphics.DrawRectangle(pen, 0, 0, Me.ClientSize.Width - 1, Me.ClientSize.Height - 1)
        End Using
    End Sub
End Class 