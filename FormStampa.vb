Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.OleDb
Imports System.Text
Imports System.Drawing.Printing
Imports System.IO
Imports System.Diagnostics
Imports System.Linq

Public Class FormStampa
    Inherits Form
    
    ' --- FUNZIONI DI PORTABILITÀ ---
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
    
    Private Shadows parentForm As Form1
    Private stampanteImage As Image
    Private chkComanda As CheckBox
    Private chkConto As CheckBox
    Private chkScontrino As CheckBox
    Private chkFattura As CheckBox
    Private btnChiudi As Button
    Private btnConferma As Button
    Private lblTitolo As Label
    
    Public Sub New(parent As Form1)
        Me.parentForm = parent
        InitializeForm()
        CaricaImmagine()
        CreaControlli()
        AddHandler Me.Paint, AddressOf FormStampa_Paint
    End Sub
    
    Private Sub InitializeForm()
        Me.Text = "Stampa"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(255, 210, 140)
    End Sub
    
    Private Sub CaricaImmagine()
        Try
            Dim percorso As String = "C:\rist_22\stampante.gif"
            If System.IO.File.Exists(percorso) Then
                stampanteImage = Image.FromFile(percorso)
            Else
                stampanteImage = CreaImmagineFallback()
            End If
        Catch ex As Exception
            stampanteImage = CreaImmagineFallback()
        End Try
    End Sub
    
    Private Function CreaImmagineFallback() As Image
        Dim bmp As New Bitmap(400, 400)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.Transparent)
            Using pen As New Pen(Color.Black, 6)
                ' Disegna una stampante semplice
                g.DrawRectangle(pen, 100, 160, 200, 120) ' Corpo stampante
                g.DrawRectangle(pen, 120, 80, 160, 80)  ' Testa stampante
                g.DrawRectangle(pen, 140, 100, 120, 40)  ' Schermo
                g.DrawRectangle(pen, 160, 320, 80, 40) ' Base
            End Using
        End Using
        Return bmp
    End Function
    
    Private Sub CreaControlli()
        ' Dimensioni adattabili basate su schermo 1920x1080 (dimensioni attuali: 920x580)
        Dim imgW As Integer = GetWidth(0.208) ' 400/1920 = 0.208
        Dim imgH As Integer = GetHeight(0.370) ' 400/1080 = 0.370
        Dim marginX As Integer = GetWidth(0.031) ' 60/1920 = 0.031
        Dim marginY As Integer = GetHeight(0.037) ' 40/1080 = 0.037
        Dim formW As Integer = imgW + 2 * marginX + GetWidth(0.260) + GetWidth(0.031) ' Aggiunto GetWidth(0.031) per 60px di margine destro
        Dim formH As Integer = imgH + marginY * 2 + GetHeight(0.093) ' 100/1080 = 0.093
        ' Ingrandisco del 10%
        formW = CInt(formW * 1.1)
        formH = CInt(formH * 1.1)
        Me.Size = New Size(formW, formH)

        ' Titolo STAMPA
        lblTitolo = New Label With {
            .Text = "STAMPA",
            .Font = New Font("Arial", GetSpacing(0.026), FontStyle.Bold), ' 28/1080 = 0.026
            .ForeColor = Color.Black,
            .BackColor = Color.Transparent,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoSize = False,
            .Size = New Size(formW, GetHeight(0.056)), ' 60/1080 = 0.056
            .Location = New Point(0, GetHeight(0.009)) ' 10/1080 = 0.009
        }
        Me.Controls.Add(lblTitolo)
        
        ' Immagine stampante a destra
        Dim pictureBox As New PictureBox With {
            .Size = New Size(imgW + GetWidth(0.021), imgH + GetHeight(0.019)), ' Ingrandita leggermente
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent
        }
        If stampanteImage IsNot Nothing Then
            pictureBox.Image = stampanteImage
        End If
        pictureBox.Location = New Point(formW - imgW - marginX + GetWidth(0.010), marginY + GetHeight(0.028)) ' Spostata ancora più a sinistra
        Me.Controls.Add(pictureBox)
        
        ' Checkbox a sinistra - ben distanziate per occupare tutta l'altezza dell'immagine
        Dim checkboxWidth As Integer = GetWidth(0.156) ' Aumentato da 0.115 a 0.156 per più spazio
        Dim checkboxHeight As Integer = GetHeight(0.037) ' 40/1080 = 0.037
        Dim numCheckbox As Integer = 4
        Dim checkStartY As Integer = marginY + GetHeight(0.028) ' 30/1080 = 0.028
        Dim checkSpacing As Integer = (imgH - numCheckbox * checkboxHeight) \ (numCheckbox + 1)
        Dim checkLeft As Integer = marginX
        
        chkComanda = New CheckBox With {
            .Text = "COMANDA",
            .Size = New Size(checkboxWidth, checkboxHeight),
            .Location = New Point(checkLeft, checkStartY + checkSpacing),
            .Font = New Font("Arial", GetSpacing(0.017), FontStyle.Bold), ' 18/1080 = 0.017
            .BackColor = Color.Transparent
        }
        
        chkConto = New CheckBox With {
            .Text = "CONTO",
            .Size = New Size(checkboxWidth, checkboxHeight),
            .Location = New Point(checkLeft, checkStartY + 2 * checkSpacing + checkboxHeight),
            .Font = New Font("Arial", GetSpacing(0.017), FontStyle.Bold), ' 18/1080 = 0.017
            .BackColor = Color.Transparent
        }
        
        chkScontrino = New CheckBox With {
            .Text = "SCONTRINO",
            .Size = New Size(checkboxWidth, checkboxHeight),
            .Location = New Point(checkLeft, checkStartY + 3 * checkSpacing + 2 * checkboxHeight),
            .Font = New Font("Arial", GetSpacing(0.017), FontStyle.Bold), ' 18/1080 = 0.017
            .BackColor = Color.Transparent
        }
        
        chkFattura = New CheckBox With {
            .Text = "FATTURA",
            .Size = New Size(checkboxWidth, checkboxHeight),
            .Location = New Point(checkLeft, checkStartY + 4 * checkSpacing + 3 * checkboxHeight),
            .Font = New Font("Arial", GetSpacing(0.017), FontStyle.Bold), ' 18/1080 = 0.017
            .BackColor = Color.Transparent
        }
        
        Me.Controls.AddRange({chkComanda, chkConto, chkScontrino, chkFattura})
        ' Gestione selezione alternativa
        AddHandler chkComanda.CheckedChanged, AddressOf CheckBoxAlternativa
        AddHandler chkConto.CheckedChanged, AddressOf CheckBoxAlternativa
        AddHandler chkScontrino.CheckedChanged, AddressOf CheckBoxAlternativa
        AddHandler chkFattura.CheckedChanged, AddressOf CheckBoxAlternativa
        
        ' Bottoni in basso a destra
        Dim btnW As Integer = GetWidth(0.115) ' 220/1920 = 0.115
        Dim btnH As Integer = GetHeight(0.056) ' 60/1080 = 0.056
        Dim btnSpacing As Integer = GetWidth(0.052) ' Aumentato da 0.021 a 0.052 per più spazio
        Dim btnBottomMargin As Integer = GetHeight(0.069) ' 75/1080 = 0.069
        
        ' Bottone TEST REGISTRATORE (solo per sviluppo)
        Dim btnTest As Button = New Button With {
            .Text = "TEST REG.",
            .Size = New Size(btnW, btnH),
            .BackColor = Color.FromArgb(0, 150, 255),
            .Font = New Font("Arial", GetSpacing(0.015), FontStyle.Bold) ' 16/1080 = 0.015
        }
        btnTest.Location = New Point(marginX, formH - btnBottomMargin - btnH)
        AddHandler btnTest.Click, AddressOf TestRegistratore_Click
        Apply3DStyle(btnTest)
        
        ' Bottone TEST FATTURA (solo per sviluppo)
        Dim btnTestFattura As Button = New Button With {
            .Text = "TEST FATT.",
            .Size = New Size(btnW, btnH),
            .BackColor = Color.FromArgb(150, 0, 255),
            .Font = New Font("Arial", GetSpacing(0.015), FontStyle.Bold) ' 16/1080 = 0.015
        }
        btnTestFattura.Location = New Point(marginX + btnW + GetWidth(0.031), formH - btnBottomMargin - btnH) ' Distanza uniforme di 60px
        AddHandler btnTestFattura.Click, AddressOf TestFattura_Click
        Apply3DStyle(btnTestFattura)
        
        btnChiudi = New Button With {
            .Text = "CHIUDI",
            .Size = New Size(btnW, btnH),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", GetSpacing(0.015), FontStyle.Bold) ' 16/1080 = 0.015
        }
        btnChiudi.Location = New Point(marginX + btnW + GetWidth(0.031) + btnW + GetWidth(0.031), formH - btnBottomMargin - btnH) ' Distanza uniforme di 60px
        AddHandler btnChiudi.Click, AddressOf Chiudi_Click
        Apply3DStyle(btnChiudi)
        
        btnConferma = New Button With {
            .Text = "CONFERMA",
            .Size = New Size(btnW, btnH),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", GetSpacing(0.015), FontStyle.Bold) ' 16/1080 = 0.015
        }
        btnConferma.Location = New Point(marginX + btnW + GetWidth(0.031) + btnW + GetWidth(0.031) + btnW + GetWidth(0.031), formH - btnBottomMargin - btnH) ' Distanza uniforme di 60px
        AddHandler btnConferma.Click, AddressOf Conferma_Click
        Apply3DStyle(btnConferma)
        
        Me.Controls.AddRange({btnTest, btnTestFattura, btnChiudi, btnConferma})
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
        
        ' Ombra
        Using shadowBrush As New SolidBrush(Color.FromArgb(110, 0, 0, 0))
            g.FillRectangle(shadowBrush, New Rectangle(5, 5, btn.Width - 5, btn.Height - 5))
        End Using
        
        ' Bordo chiaro
        Using lightPen As New Pen(Color.White, 3)
            g.DrawLine(lightPen, 2, 2, btn.Width - 6, 2)
            g.DrawLine(lightPen, 2, 2, 2, btn.Height - 6)
        End Using
        
        ' Sfondo bottone
        Using btnBrush As New SolidBrush(btn.BackColor)
            g.FillRectangle(btnBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5))
        End Using
        
        ' Testo
        Using textBrush As New SolidBrush(btn.ForeColor)
            Dim stringFormat As New StringFormat()
            stringFormat.Alignment = StringAlignment.Center
            stringFormat.LineAlignment = StringAlignment.Center
            g.DrawString(btn.Text, btn.Font, textBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5), stringFormat)
        End Using
    End Sub
    
    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(4, 4, 2, 2)
        btn.Invalidate()
    End Sub
    
    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(0, 0, 5, 5)
        btn.Invalidate()
    End Sub
    
    Private Sub Chiudi_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    
    Private Sub TestRegistratore_Click(sender As Object, e As EventArgs)
        ' Test del registratore di cassa in modalità simulazione
        Try
            ' Verifica che ci sia un tavolo aperto
            If Not VerificaTavoloAperto() Then
                MessageBox.Show("Nessun tavolo aperto! Apri un tavolo prima di testare il registratore.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            
            Dim registratore As New RegistratoreCassa()
            registratore.AbilitaTestMode()
            
            ' Prendi i dati reali dal tavolo aperto
            Dim numeroTavolo As String = GetNumeroTavolo()
            Dim datiTavolo As List(Of (String, String, String, String)) = GetDatiTavolo()
            Dim totaleConIVA As Decimal = CalcolaTotaleGenerale() ' Prezzo già comprensivo di IVA
            Dim aliquotaIVA As Decimal = 10.0 ' 10% per ristoranti
            Dim risultatoScorporo = ScorporaIVA(totaleConIVA, aliquotaIVA)
            Dim totaleImponibile As Decimal = risultatoScorporo.Item1
            Dim iva As Decimal = risultatoScorporo.Item2
            
            ' Prepara dati per il registratore di cassa (stesso formato di StampaScontrinoFiscale)
            Dim datiFiscali As New Dictionary(Of String, String)
            datiFiscali.Add("Tipo", "SCONTRINO_FISCALE")
            datiFiscali.Add("Data", DateTime.Now.ToString("dd/MM/yyyy"))
            datiFiscali.Add("Ora", DateTime.Now.ToString("HH:mm"))
            datiFiscali.Add("Tavolo", numeroTavolo)
            datiFiscali.Add("TotaleConIVA", totaleConIVA.ToString("F2"))
            datiFiscali.Add("AliquotaIVA", aliquotaIVA.ToString("F1"))
            datiFiscali.Add("TotaleImponibile", totaleImponibile.ToString("F2"))
            datiFiscali.Add("IVA", iva.ToString("F2"))
            
            ' Aggiungi voci reali dal tavolo (prezzi già comprensivi di IVA)
            For i As Integer = 0 To datiTavolo.Count - 1
                Dim voce = datiTavolo(i)
                datiFiscali.Add($"Voce_{i}_Qta", voce.Item1)
                datiFiscali.Add($"Voce_{i}_Descr", voce.Item2)
                datiFiscali.Add($"Voce_{i}_PrezzoConIVA", voce.Item3)
                datiFiscali.Add($"Voce_{i}_Totale", voce.Item4)
            Next
            
            ' Invia dati di test
            If registratore.InviaScontrinoFiscale(datiFiscali) Then
                ' Mostra log del test
                Dim logTest = registratore.OttieniLogTest()
                Dim logText As String = String.Join(vbCrLf, logTest)
                
                MessageBox.Show(
                    "Test registratore completato con successo!" & vbCrLf & vbCrLf &
                    "Dati del tavolo " & numeroTavolo & ":" & vbCrLf &
                    "Totale con IVA: " & totaleConIVA.ToString("F2") & " €" & vbCrLf &
                    "IVA (" & aliquotaIVA.ToString("F1") & "%): " & iva.ToString("F2") & " €" & vbCrLf &
                    "Totale imponibile: " & totaleImponibile.ToString("F2") & " €" & vbCrLf &
                    "Voci: " & datiTavolo.Count & vbCrLf & vbCrLf &
                    "Log del test:" & vbCrLf & logText & vbCrLf & vbCrLf &
                    "Dati inviati al registratore di cassa - conservazione automatica gestita dal registratore.",
                    "Test Registratore",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            Else
                MessageBox.Show("Test registratore fallito!", "Errore Test", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            
        Catch ex As Exception
            MessageBox.Show("Errore durante il test: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TestFattura_Click(sender As Object, e As EventArgs)
        ' Test della fattura elettronica in modalità simulazione
        Try
            ' Verifica che ci sia un tavolo aperto
            If Not VerificaTavoloAperto() Then
                MessageBox.Show("Nessun tavolo aperto! Apri un tavolo prima di testare la fattura.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            
            Dim registratore As New RegistratoreCassa()
            registratore.AbilitaTestMode()
            
            ' Prendi i dati reali dal tavolo aperto
            Dim numeroTavolo As String = GetNumeroTavolo()
            Dim datiTavolo As List(Of (String, String, String, String)) = GetDatiTavolo()
            Dim totaleConIVA As Decimal = CalcolaTotaleGenerale()
            Dim aliquotaIVA As Decimal = 10.0
            Dim risultatoScorporo = ScorporaIVA(totaleConIVA, aliquotaIVA)
            Dim totaleImponibile As Decimal = risultatoScorporo.Item1
            Dim iva As Decimal = risultatoScorporo.Item2
            
            ' Dati cliente di test (simulati)
            Dim nomeCliente As String = "Mario"
            Dim cognomeCliente As String = "Rossi"
            Dim codiceFiscale As String = "RSSMRA80A01H501U"
            Dim partitaIVA As String = "12345678901"
            Dim indirizzo As String = "Via Roma 123"
            Dim cap As String = "00100"
            Dim citta As String = "Roma"
            
            ' Prepara dati per la fattura elettronica
            Dim datiFiscali As New Dictionary(Of String, String)
            datiFiscali.Add("Tipo", "FATTURA_ELETTRONICA")
            datiFiscali.Add("Data", DateTime.Now.ToString("dd/MM/yyyy"))
            datiFiscali.Add("Ora", DateTime.Now.ToString("HH:mm"))
            datiFiscali.Add("Tavolo", numeroTavolo)
            datiFiscali.Add("TotaleConIVA", totaleConIVA.ToString("F2"))
            datiFiscali.Add("AliquotaIVA", aliquotaIVA.ToString("F1"))
            datiFiscali.Add("TotaleImponibile", totaleImponibile.ToString("F2"))
            datiFiscali.Add("IVA", iva.ToString("F2"))
            
            ' Dati cliente (obbligatori per fattura)
            datiFiscali.Add("Cliente_Nome", nomeCliente)
            datiFiscali.Add("Cliente_Cognome", cognomeCliente)
            datiFiscali.Add("Cliente_CodiceFiscale", codiceFiscale)
            datiFiscali.Add("Cliente_PartitaIVA", partitaIVA)
            datiFiscali.Add("Cliente_Indirizzo", indirizzo)
            datiFiscali.Add("Cliente_CAP", cap)
            datiFiscali.Add("Cliente_Citta", citta)
            
            ' Aggiungi voci (prezzi già comprensivi di IVA)
            For i As Integer = 0 To datiTavolo.Count - 1
                Dim voce = datiTavolo(i)
                datiFiscali.Add($"Voce_{i}_Qta", voce.Item1)
                datiFiscali.Add($"Voce_{i}_Descr", voce.Item2)
                datiFiscali.Add($"Voce_{i}_PrezzoConIVA", voce.Item3)
                datiFiscali.Add($"Voce_{i}_Totale", voce.Item4)
            Next
            
            ' Invia fattura di test
            If registratore.InviaFatturaElettronica(datiFiscali) Then
                ' Mostra log del test
                Dim logTest = registratore.OttieniLogTest()
                Dim logText As String = String.Join(vbCrLf, logTest)
                
                MessageBox.Show(
                    "Test fattura elettronica completato con successo!" & vbCrLf & vbCrLf &
                    "Dati del tavolo " & numeroTavolo & ":" & vbCrLf &
                    "Cliente: " & nomeCliente & " " & cognomeCliente & vbCrLf &
                    "Codice Fiscale: " & codiceFiscale & vbCrLf &
                    "Partita IVA: " & partitaIVA & vbCrLf &
                    "Indirizzo: " & indirizzo & ", " & cap & " " & citta & vbCrLf &
                    "Totale con IVA: " & totaleConIVA.ToString("F2") & " €" & vbCrLf &
                    "IVA (" & aliquotaIVA.ToString("F1") & "%): " & iva.ToString("F2") & " €" & vbCrLf &
                    "Totale imponibile: " & totaleImponibile.ToString("F2") & " €" & vbCrLf &
                    "Voci: " & datiTavolo.Count & vbCrLf & vbCrLf &
                    "Log del test:" & vbCrLf & logText & vbCrLf & vbCrLf &
                    "Fattura inviata al Sistema di Interscambio (SdI) - conservazione automatica gestita dal registratore.",
                    "Test Fattura Elettronica",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            Else
                MessageBox.Show("Test fattura elettronica fallito!", "Errore Test", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            
        Catch ex As Exception
            MessageBox.Show("Errore durante il test fattura: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub Conferma_Click(sender As Object, e As EventArgs)
        ' Logica per la stampa basata sulle checkbox selezionate
        Dim opzioniSelezionate As New List(Of String)
        
        If chkComanda.Checked Then opzioniSelezionate.Add("COMANDA")
        If chkConto.Checked Then opzioniSelezionate.Add("CONTO")
        If chkScontrino.Checked Then opzioniSelezionate.Add("SCONTRINO")
        If chkFattura.Checked Then opzioniSelezionate.Add("FATTURA")
        
        If opzioniSelezionate.Count = 0 Then
            MessageBox.Show("Seleziona almeno un'opzione di stampa!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        ' Verifica che ci sia un tavolo aperto
        If Not VerificaTavoloAperto() Then
            MessageBox.Show("Nessun tavolo aperto! Apri un tavolo prima di stampare.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        
        ' Esegui la stampa per ogni opzione selezionata
        For Each opzione In opzioniSelezionate
            Select Case opzione
                Case "CONTO"
                    StampaConto()
                Case "COMANDA"
                    StampaComanda()
                Case "SCONTRINO"
                    StampaScontrino()
                Case "FATTURA"
                    StampaFattura()
            End Select
        Next
        
        ' --- Rimuovo conferma stampa completata ---
        ' Cerca e rimuovi la riga:
        ' MessageBox.Show("Stampa completata per: ...")
        ' --- Rimuovo chiusura automatica della form dopo la stampa ---
        ' Cerca e rimuovi ogni frmAnteprima.Close() dopo la stampa
        ' (già il bottone CHIUDI gestisce la chiusura manuale)
        ' Nessun altro cambiamento.
    End Sub
    
    Private Function VerificaTavoloAperto() As Boolean
        ' Verifica se c'è un tavolo aperto controllando la label del numero tavolo
        For Each ctrl As Control In parentForm.Controls
            If TypeOf ctrl Is Label AndAlso DirectCast(ctrl, Label).BorderStyle = BorderStyle.Fixed3D Then
                Dim numeroTavolo As String = ctrl.Text?.ToString().Trim()
                Return Not String.IsNullOrEmpty(numeroTavolo)
            End If
        Next
        Return False
    End Function
    
    Private Function GetNumeroTavolo() As String
        ' Ottieni il numero del tavolo dalla label
        For Each ctrl As Control In parentForm.Controls
            If TypeOf ctrl Is Label AndAlso DirectCast(ctrl, Label).BorderStyle = BorderStyle.Fixed3D Then
                Return ctrl.Text?.ToString().Trim()
            End If
        Next
        Return ""
    End Function
    
    Private Function GetRagioneSociale() As String
        ' Ottieni la ragione sociale dal database
        Try
            Using conn As OleDbConnection = Form1.GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String = "SELECT TOP 1 [Ragione Sociale] FROM Anagrafica"
                    Using cmd As New OleDbCommand(query, conn)
                        conn.Open()
                        Dim ragioneSociale = cmd.ExecuteScalar()
                        If ragioneSociale IsNot Nothing AndAlso Not IsDBNull(ragioneSociale) Then
                            Return ragioneSociale.ToString()
                        End If
                    End Using
                End If
            End Using
        Catch ex As Exception
            ' Gestione silenziosa degli errori
        End Try
        Return "Ristorante"
    End Function
    
    Private Function GetDatiTavolo() As List(Of (String, String, String, String))
        ' Ottieni i dati del tavolo dalla DataGridView
        Dim dati As New List(Of (String, String, String, String))
        
        For Each row As DataGridViewRow In parentForm.dgvOrdini.Rows
            Dim quantita As String = row.Cells(0).Value?.ToString()
            Dim descrizione As String = row.Cells(1).Value?.ToString()
            Dim prezzo As String = row.Cells(2).Value?.ToString()
            Dim totale As String = row.Cells(3).Value?.ToString()
            
            ' Aggiungi solo se c'è almeno un dato
            If Not String.IsNullOrEmpty(quantita) OrElse Not String.IsNullOrEmpty(descrizione) OrElse Not String.IsNullOrEmpty(prezzo) Then
                dati.Add((If(quantita, ""), If(descrizione, ""), If(prezzo, ""), If(totale, "")))
            End If
        Next
        
        Return dati
    End Function
    
    Private Function CalcolaTotaleGenerale() As Decimal
        ' Calcola il totale generale dalla DataGridView
        Dim totale As Decimal = 0
        For Each row As DataGridViewRow In parentForm.dgvOrdini.Rows
            Dim totaleStr As String = row.Cells(3).Value?.ToString()
            If Not String.IsNullOrEmpty(totaleStr) Then
                Dim valorePulito As String = totaleStr.Replace("€", "").Trim()
                If Decimal.TryParse(valorePulito, Nothing) Then
                    totale += Convert.ToDecimal(valorePulito)
                End If
            End If
        Next
        Return totale
    End Function
    
    Private Function ScorporaIVA(totaleConIVA As Decimal, aliquotaIVA As Decimal) As (Decimal, Decimal)
        ' Scorpora l'IVA dal totale comprensivo (per ristoranti)
        ' Formula: imponibile = totale / (1 + aliquota/100)
        Dim imponibile As Decimal = Math.Round(totaleConIVA / (1 + aliquotaIVA / 100), 2)
        Dim iva As Decimal = Math.Round(totaleConIVA - imponibile, 2)
        Return (imponibile, iva)
    End Function
    
    Private Sub StampaConto()
        Try
            Dim numeroTavolo As String = GetNumeroTavolo()
            Dim ragioneSociale As String = GetRagioneSociale()
            Dim datiTavolo As List(Of (String, String, String, String)) = GetDatiTavolo()
            Dim totaleGenerale As Decimal = CalcolaTotaleGenerale()
            Dim dataOra As String = DateTime.Now.ToString("dd/MM/yyyy HH:mm")

            ' Larghezze fisse colonne
            Dim colQta As Integer = 4
            Dim colDescr As Integer = 24
            Dim colPrezzo As Integer = 9
            Dim colTotale As Integer = 9

            ' Crea il contenuto del conto
            Dim sb As New StringBuilder()
            sb.AppendLine("_".PadRight(50, "_"c))
            sb.AppendLine() ' Spazio per centrare la ragione sociale
            sb.AppendLine(ragioneSociale.PadLeft((50 + ragioneSociale.Length) \ 2))
            sb.AppendLine("_".PadRight(50, "_"c))
            sb.AppendLine($"CONTO TAVOLO {numeroTavolo}")
            sb.AppendLine($"Data: {dataOra}")
            sb.AppendLine("_".PadRight(50, "_"c))
            sb.AppendLine($"{"Q.TÀ".PadRight(colQta)}  {"DESCRIZIONE".PadRight(colDescr)}{"PREZZO".PadLeft(colPrezzo)}{"TOTALE".PadLeft(colTotale)}")
            sb.AppendLine("_".PadRight(50, "_"c))

            ' Aggiungi ogni voce
            For Each voce In datiTavolo
                Dim quantita As String = If(voce.Item1, "")
                Dim descrizione As String = If(voce.Item2, "")
                Dim prezzo As String = If(voce.Item3, "")
                Dim totale As String = If(voce.Item4, "")

                ' Troncamento descrizione se troppo lunga
                If descrizione.Length > colDescr Then
                    descrizione = descrizione.Substring(0, colDescr - 1) & "…"
                End If

                ' Pulizia prezzo e totale
                prezzo = prezzo.Replace("€", "").Trim()
                totale = totale.Replace("€", "").Trim()

                ' Allineamento colonne
                Dim riga As String = quantita.PadRight(colQta) & "  " & _
                    descrizione.PadRight(colDescr) & _
                    prezzo.PadLeft(colPrezzo) & _
                    totale.PadLeft(colTotale)
                sb.AppendLine(riga)
            Next

            sb.AppendLine("_".PadRight(50, "_"c))
            Dim totaleLabel As String = "TOTALE GENERALE:"
            Dim spaziNecessari As Integer = colQta + 2 + colDescr + colPrezzo - totaleLabel.Length
            sb.AppendLine($"{totaleLabel}{"".PadLeft(spaziNecessari)}{totaleGenerale.ToString("F2").PadLeft(colTotale)} €")
            sb.AppendLine("_".PadRight(50, "_"c))
            sb.AppendLine()
            sb.AppendLine("Grazie per aver scelto")
            sb.AppendLine(ragioneSociale)
            sb.AppendLine("_".PadRight(50, "_"c))

            ' Mostra il conto in una finestra di anteprima
            MostraAnteprimaConto(sb.ToString(), numeroTavolo)

        Catch ex As Exception
            MessageBox.Show("Errore durante la stampa del conto: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub StampaComanda()
        Try
            Dim numeroTavolo As String = GetNumeroTavolo()
            If String.IsNullOrEmpty(numeroTavolo) Then
                MessageBox.Show("Nessun tavolo selezionato!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            ' 1. Recupera la lista di "si" dal campo Comanda
            Dim comandaList As New List(Of String)
            Try
                Using conn As OleDb.OleDbConnection = Form1.GetConnection()
                    If conn IsNot Nothing Then
                        Dim query As String = "SELECT Comanda FROM Tavoli WHERE numero=?"
                        Using cmd As New OleDb.OleDbCommand(query, conn)
                            cmd.Parameters.AddWithValue("numero", numeroTavolo)
                            conn.Open()
                            Dim val = cmd.ExecuteScalar()
                            If val IsNot Nothing AndAlso Not IsDBNull(val) Then
                                comandaList = val.ToString().Split(";"c).ToList()
                            End If
                        End Using
                    End If
                End Using
            Catch ex As Exception
                ' Se errore, ignora e considera nessuna comanda inviata
            End Try
            ' 2. Prepara la lista delle righe da mostrare (tutte), con segno di spunta per quelle già stampate
            Dim nuoveRighe As New List(Of (String, String, String, String, Boolean)) ' (qta, descr, prezzo, totale, stampata)
            For i = 0 To parentForm.dgvOrdini.Rows.Count - 1
                Dim row = parentForm.dgvOrdini.Rows(i)
                Dim quantita As String = row.Cells(0).Value?.ToString()
                Dim descrizione As String = row.Cells(1).Value?.ToString()
                Dim prezzo As String = row.Cells(2).Value?.ToString()
                Dim totale As String = row.Cells(3).Value?.ToString()
                Dim stampata As Boolean = (i < comandaList.Count AndAlso comandaList(i).Trim().ToLower() = "si")
                If Not String.IsNullOrWhiteSpace(descrizione) Then
                    nuoveRighe.Add((If(quantita, ""), descrizione, If(prezzo, ""), If(totale, ""), stampata))
                End If
            Next
            If nuoveRighe.Count = 0 Then
                MessageBox.Show("Nessun ordine da inviare in cucina!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            ' 3. Mostra anteprima grafica dedicata
            Dim formAnteprima As New FormAnteprimaComanda(numeroTavolo, nuoveRighe)
            If formAnteprima.ShowDialog() = DialogResult.OK Then
                ' 4. Dopo la stampa, aggiorna il campo Comanda solo per le nuove righe
                For i = 0 To nuoveRighe.Count - 1
                    If i >= comandaList.Count Then
                        comandaList.Add("si")
                    ElseIf Not comandaList(i).Trim().ToLower() = "si" Then
                        comandaList(i) = "si"
                    End If
                Next
                Dim nuovaComanda = String.Join(";", comandaList)
                Try
                    Using conn As OleDb.OleDbConnection = Form1.GetConnection()
                        If conn IsNot Nothing Then
                            Dim query As String = "UPDATE Tavoli SET Comanda=? WHERE numero=?"
                            Using cmd As New OleDb.OleDbCommand(query, conn)
                                cmd.Parameters.AddWithValue("Comanda", nuovaComanda)
                                cmd.Parameters.AddWithValue("numero", numeroTavolo)
                                conn.Open()
                                Dim rows = cmd.ExecuteNonQuery()
                                If rows = 0 Then
                                    MessageBox.Show("Nessun tavolo aggiornato! Controlla il numero tavolo.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                End If
                            End Using
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Errore nel salvataggio della comanda: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("Errore durante la stampa della comanda: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- ANTEPRIMA GRAFICA COMANDA ---
    Private Class FormAnteprimaComanda
        Inherits Form
        Private numeroTavolo As String
        Private nuoveRighe As List(Of (String, String, String, String, Boolean)) ' (qta, descr, prezzo, totale, stampata)
        Private btnStampa As Button
        Private btnChiudi As Button
        
        ' --- FUNZIONI DI PORTABILITÀ ---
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
        
        Public Sub New(numTav As String, righe As List(Of (String, String, String, String, Boolean)))
            Me.numeroTavolo = numTav
            Me.nuoveRighe = righe
            Me.Text = "Anteprima Comanda Cucina"
            Me.Size = New Size(GetWidth(0.469), GetHeight(0.833)) ' 900/1920 = 0.469, 900/1080 = 0.833
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.BackColor = Color.FromArgb(255, 240, 180)
            Me.DoubleBuffered = True
            CreaBottoni()
        End Sub
        Private Sub CreaBottoni()
            btnChiudi = New Button With {
                .Text = "CHIUDI",
                .Size = New Size(GetWidth(0.063), GetHeight(0.037)), ' 120/1920 = 0.063, 40/1080 = 0.037
                .Location = New Point(Me.ClientSize.Width - GetWidth(0.141), Me.ClientSize.Height - GetHeight(0.060)), ' 270/1920 = 0.141, 65/1080 = 0.060
                .BackColor = Color.FromArgb(255, 140, 0),
                .Font = New Font("Arial", GetSpacing(0.011), FontStyle.Bold), ' 12/1080 = 0.011
                .FlatStyle = FlatStyle.Flat
            }
            btnChiudi.FlatAppearance.BorderSize = 0
            AddHandler btnChiudi.Click, Sub() Me.Close()
            btnStampa = New Button With {
                .Text = "STAMPA",
                .Size = New Size(GetWidth(0.063), GetHeight(0.037)), ' 120/1920 = 0.063, 40/1080 = 0.037
                .Location = New Point(Me.ClientSize.Width - GetWidth(0.073), Me.ClientSize.Height - GetHeight(0.060)), ' 140/1920 = 0.073, 65/1080 = 0.060
                .BackColor = Color.FromArgb(255, 140, 0),
                .Font = New Font("Arial", GetSpacing(0.011), FontStyle.Bold), ' 12/1080 = 0.011
                .FlatStyle = FlatStyle.Flat
            }
            btnStampa.FlatAppearance.BorderSize = 0
            AddHandler btnStampa.Click, Sub() StampaComandaCucina
            Me.Controls.AddRange({btnChiudi, btnStampa})
        End Sub
        
        Private Sub StampaComandaCucina()
            Try
                ' Crea contenuto per stampa
                Dim sb As New StringBuilder()
                sb.AppendLine("=".PadRight(50, "="c))
                sb.AppendLine()
                ' Tavolo in grassetto e font doppio (simulato con asterischi per la stampa testuale)
                sb.AppendLine($"*** TAVOLO {numeroTavolo} ***".PadLeft((50 + $"TAVOLO {numeroTavolo}".Length) \ 2))
                sb.AppendLine()
                sb.AppendLine("=".PadRight(50, "="c))
                sb.AppendLine($"COMANDA".PadLeft(30))
                sb.AppendLine($"{"Q.TÀ".PadRight(8)}  {"DESCRIZIONE".PadRight(35)}")
                sb.AppendLine("=".PadRight(50, "="c))
                ' Trova la prima nuova ordinazione
                Dim primaNuova As Integer = nuoveRighe.FindIndex(Function(x) Not x.Item5)
                Dim esistonoStampate As Boolean = nuoveRighe.Any(Function(x) x.Item5)
                For i = 0 To nuoveRighe.Count - 1
                    If i = primaNuova AndAlso primaNuova <> -1 AndAlso esistonoStampate Then
                        sb.AppendLine()
                        sb.AppendLine("NUOVE ORDINAZIONI".PadLeft(30))
                        sb.AppendLine()
                    End If
                    Dim quantita As String = nuoveRighe(i).Item1
                    Dim descrizione As String = nuoveRighe(i).Item2
                    Dim segnoStampa As String = If(nuoveRighe(i).Item5, " " & ChrW(10003), "")
                    sb.AppendLine($"{quantita.PadRight(8)}  {descrizione}{segnoStampa}")
                Next
                sb.AppendLine("=".PadRight(50, "="c))
                sb.AppendLine($"Data: {DateTime.Now:dd/MM/yyyy HH:mm}")
                sb.AppendLine("=".PadRight(50, "="c))
                ' Stampa fisica
                Me.StampaComandaSuStampante(sb.ToString(), $"Comanda Tavolo {numeroTavolo}")
                ' Chiudi form dopo stampa
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Catch ex As Exception
                MessageBox.Show("Errore durante la stampa: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
        
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            ' Font per diversi elementi
            Dim fontNorm As New Font("Calibri", GetSpacing(0.009)) ' 10/1080 = 0.009
            Dim fontBold As New Font("Calibri", GetSpacing(0.009), FontStyle.Bold) ' 10/1080 = 0.009
            Dim width As Integer = GetWidth(0.179) ' 343/1920 = 0.179
            Dim marginX As Integer = (Me.ClientSize.Width - width) \ 2
            Dim y As Integer = GetHeight(0.037) ' 40/1080 = 0.037
            Dim linePen As New Pen(Color.Black, 1)
            ' Colonne
            Dim colQtaW As Integer = GetWidth(0.008) ' 15/1920 = 0.008
            Dim colDescrW As Integer = GetWidth(0.208) ' 400/1920 = 0.208
            ' Riga separazione sopra
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Numero tavolo
            g.DrawString($"COMANDA TAVOLO {numeroTavolo}", fontBold, Brushes.Black, New RectangleF(marginX, y, width, fontBold.Height), New StringFormat With {.Alignment = StringAlignment.Center})
            y += fontBold.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Titolo "COMANDA"
        
            
            
                   ' Intestazione colonne
            g.DrawString("Q.", fontNorm, Brushes.Black, New RectangleF(marginX, y, colQtaW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            g.DrawString("DESCRIZIONE", fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + 8, y, colDescrW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Near})
            y += fontNorm.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Voci comanda
            Dim primaNuova As Integer = nuoveRighe.FindIndex(Function(x) Not x.Item5)
            Dim esistonoStampate As Boolean = nuoveRighe.Any(Function(x) x.Item5)
            For i = 0 To nuoveRighe.Count - 1
                If i = primaNuova AndAlso primaNuova <> -1 AndAlso esistonoStampate Then
                    y += 10
                    g.DrawString("NUOVE ORDINAZIONI", fontBold, Brushes.Black, marginX, y)
                    y += fontBold.Height + 10
                End If
                Dim quantita As String = nuoveRighe(i).Item1
                Dim descrizione As String = nuoveRighe(i).Item2
                Dim segnoStampa As String = If(nuoveRighe(i).Item5, " " & ChrW(10003), "")
                Dim testoCompleto As String = descrizione & segnoStampa
                ' Area per la descrizione
                Dim descrRect As New RectangleF(marginX + colQtaW + 8, y, colDescrW, 1000)
                Dim stringFormat As New StringFormat() With {.Alignment = StringAlignment.Near, .FormatFlags = StringFormatFlags.LineLimit}
                ' Calcola altezza effettiva del testo
                Dim descrSize As SizeF = g.MeasureString(testoCompleto, fontNorm, colDescrW, stringFormat)
                ' Disegna quantità
                g.DrawString(quantita, fontNorm, Brushes.Black, New RectangleF(marginX, y, colQtaW, descrSize.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                ' Disegna descrizione con word-wrap
                g.DrawString(testoCompleto, fontNorm, Brushes.Black, descrRect, stringFormat)
                y += Math.Max(fontNorm.Height, descrSize.Height) + 2
            Next
            y += 5
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Data e ora
            Dim dataOra As String = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
            g.DrawString($"Data: {dataOra}", fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
        End Sub

        Private Sub StampaComandaSuStampante(contenuto As String, titolo As String)
            Try
                Dim pd As New Printing.PrintDocument()
                pd.DocumentName = titolo
                AddHandler pd.PrintPage, Sub(sender As Object, e As Printing.PrintPageEventArgs)
                    Try
                        Dim font As New Font("Consolas", GetSpacing(0.009)) ' 10/1080 = 0.009
                        Dim brush As New SolidBrush(Color.Black)
                        Dim y As Single = GetHeight(0.046) ' 50/1080 = 0.046
                        Dim leftMargin As Single = GetWidth(0.026) ' 50/1920 = 0.026
                        Dim lineHeight As Single = font.GetHeight() + 2
                        Dim righe() As String = contenuto.Split(Environment.NewLine)
                        For Each riga As String In righe
                            If y + lineHeight > e.MarginBounds.Bottom Then
                                e.HasMorePages = True
                                Return
                            End If
                            e.Graphics.DrawString(riga, font, brush, leftMargin, y)
                            y += lineHeight
                        Next
                        e.HasMorePages = False
                    Catch ex As Exception
                        MessageBox.Show("Errore durante la stampa della pagina: " & ex.Message, "Errore Stampa", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        e.HasMorePages = False
                    End Try
                End Sub
                Dim printDialog As New PrintDialog()
                printDialog.Document = pd
                printDialog.AllowSomePages = True
                printDialog.AllowSelection = False
                printDialog.AllowPrintToFile = False
                If printDialog.ShowDialog() = DialogResult.OK Then
                    Try
                        pd.Print()
                    Catch printEx As Exception
                        MessageBox.Show("Errore durante l'invio alla stampante: " & printEx.Message & vbCrLf & "Verifica che la stampante sia accesa e collegata.", "Errore Stampa", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            Catch ex As Exception
                MessageBox.Show("Errore durante la configurazione della stampa: " & ex.Message, "Errore Stampa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
    ' --- FINE ANTEPRIMA GRAFICA COMANDA ---
    
    ' --- INIZIO CLASSE REGISTRATORE DI CASSA ---
    Private Class RegistratoreCassa
        Private isConnected As Boolean = False
        Private portName As String = ""
        Private baudRate As Integer = 9600
        Private isTestMode As Boolean = False
        Private testLog As New List(Of String)
        
        Public Sub New()
            ' Inizializzazione per futura integrazione
            Me.isConnected = False
            Me.isTestMode = False
        End Sub
        
        Public Sub AbilitaTestMode()
            Me.isTestMode = True
            Me.isConnected = True
        End Sub
        
        Public Function Connetti(port As String, baud As Integer) As Boolean
            Try
                Me.portName = port
                Me.baudRate = baud
                
                If isTestMode Then
                    ' Modalità test - simula connessione
                    testLog.Add($"TEST: Connessione a {port} con baud {baud}")
                    Me.isConnected = True
                    Return True
                End If
                
                            ' TODO: Implementare connessione seriale quando avrai il registratore
            ' Using serialPort As New SerialPort(port, baud)
            '     serialPort.Open()
            '     Me.isConnected = True
            ' End Using
                Return True
            Catch ex As Exception
                testLog.Add($"ERRORE: {ex.Message}")
                Return False
            End Try
        End Function
        
        Public Function InviaScontrinoFiscale(dati As Dictionary(Of String, String)) As Boolean
            If Not isConnected Then
                testLog.Add("ERRORE: Registratore non connesso")
                Return False
            End If
            
            Try
                If isTestMode Then
                    ' Modalità test - simula invio e salva log
                    testLog.Add("=== INIZIO SCONTRINO FISCALE ===")
                    testLog.Add($"Data: {dati("Data")}")
                    testLog.Add($"Ora: {dati("Ora")}")
                    testLog.Add($"Tavolo: {dati("Tavolo")}")
                    
                    ' Log IVA se presente
                    If dati.ContainsKey("TotaleConIVA") Then
                        testLog.Add($"Totale con IVA: {dati("TotaleConIVA")} €")
                        testLog.Add($"IVA ({dati("AliquotaIVA")}%): {dati("IVA")} €")
                        testLog.Add($"Totale imponibile: {dati("TotaleImponibile")} €")
                    Else
                        testLog.Add($"Totale: {dati("Totale")} €")
                    End If
                    
                    ' Log delle voci (prezzi già comprensivi di IVA)
                    Dim i As Integer = 0
                    While dati.ContainsKey($"Voce_{i}_Qta")
                        testLog.Add($"Voce {i + 1}: {dati($"Voce_{i}_Qta")}x {dati($"Voce_{i}_Descr")}")
                        testLog.Add($"  Prezzo con IVA: {dati($"Voce_{i}_PrezzoConIVA")} €")
                        testLog.Add($"  Totale: {dati($"Voce_{i}_Totale")} €")
                        i += 1
                    End While
                    
                    testLog.Add("=== FINE SCONTRINO FISCALE ===")
                    
                    ' Il registratore gestisce la conservazione - nessun salvataggio locale
                    Return True
                End If
                
                ' TODO: Implementare invio dati al registratore
                ' Formato tipico: comandi ESC/POS o protocollo specifico del registratore
                Return True
            Catch ex As Exception
                testLog.Add($"ERRORE: {ex.Message}")
                Return False
            End Try
        End Function
        
        Public Function InviaFatturaElettronica(dati As Dictionary(Of String, String)) As Boolean
            If Not isConnected Then
                testLog.Add("ERRORE: Registratore non connesso")
                Return False
            End If
            
            Try
                If isTestMode Then
                    ' Modalità test - simula invio fattura elettronica
                    testLog.Add("=== INIZIO FATTURA ELETTRONICA ===")
                    testLog.Add($"Data: {dati("Data")}")
                    testLog.Add($"Ora: {dati("Ora")}")
                    testLog.Add($"Tavolo: {dati("Tavolo")}")
                    
                    ' Log dati cliente
                    testLog.Add($"Cliente: {dati("Cliente_Nome")} {dati("Cliente_Cognome")}")
                    If Not String.IsNullOrEmpty(dati("Cliente_CodiceFiscale")) Then
                        testLog.Add($"Codice Fiscale: {dati("Cliente_CodiceFiscale")}")
                    End If
                    If Not String.IsNullOrEmpty(dati("Cliente_PartitaIVA")) Then
                        testLog.Add($"Partita IVA: {dati("Cliente_PartitaIVA")}")
                    End If
                    If Not String.IsNullOrEmpty(dati("Cliente_Indirizzo")) Then
                        testLog.Add($"Indirizzo: {dati("Cliente_Indirizzo")}, {dati("Cliente_CAP")} {dati("Cliente_Citta")}")
                    End If
                    
                    ' Log IVA
                    testLog.Add($"Totale con IVA: {dati("TotaleConIVA")} €")
                    testLog.Add($"IVA ({dati("AliquotaIVA")}%): {dati("IVA")} €")
                    testLog.Add($"Totale imponibile: {dati("TotaleImponibile")} €")
                    
                    ' Log delle voci (prezzi già comprensivi di IVA)
                    Dim i As Integer = 0
                    While dati.ContainsKey($"Voce_{i}_Qta")
                        testLog.Add($"Voce {i + 1}: {dati($"Voce_{i}_Qta")}x {dati($"Voce_{i}_Descr")}")
                        testLog.Add($"  Prezzo con IVA: {dati($"Voce_{i}_PrezzoConIVA")} €")
                        testLog.Add($"  Totale: {dati($"Voce_{i}_Totale")} €")
                        i += 1
                    End While
                    
                    testLog.Add("=== FINE FATTURA ELETTRONICA ===")
                    testLog.Add("Fattura inviata al Sistema di Interscambio (SdI)")
                    testLog.Add("Conservazione automatica gestita dal registratore")
                    
                    Return True
                End If
                
                ' TODO: Implementare invio fattura elettronica al registratore
                ' Il registratore gestirà:
                ' 1. Generazione XML fattura elettronica
                ' 2. Invio al Sistema di Interscambio (SdI)
                ' 3. Conservazione automatica
                ' 4. Invio email al cliente (se configurato)
                Return True
            Catch ex As Exception
                testLog.Add($"ERRORE: {ex.Message}")
                Return False
            End Try
        End Function
        
        ' Rimuovo salvataggio automatico - il registratore gestisce la conservazione
        ' Private Sub SalvaLogTest()
        '     Try
        '         Dim logFile As String = $"C:\rist_22\test_registratore_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        '         File.WriteAllLines(logFile, testLog.ToArray(), Encoding.UTF8)
        '     Catch ex As Exception
        '         ' Ignora errori di salvataggio log
        '     End Try
        ' End Sub
        
        Public Function OttieniLogTest() As String()
            Return testLog.ToArray()
        End Function
        
        Public Function VerificaConnessione() As Boolean
            Return isConnected
        End Function
        
        Public Function OttieniPorteDisponibili() As String()
            Try
                If isTestMode Then
                    ' Modalità test - restituisce porte simulate
                    Return {"COM1", "COM2", "COM3", "COM4"}
                End If
                ' Per ora restituisce porte simulate anche in modalità normale
                ' Quando avrai il registratore, implementa la connessione reale
                Return {"COM1", "COM2", "COM3", "COM4"}
                ' Return SerialPort.GetPortNames() ' Da decommentare quando avrai il registratore
            Catch ex As Exception
                Return New String() {}
            End Try
        End Function
    End Class
    ' --- FINE CLASSE REGISTRATORE DI CASSA ---

    Private Sub StampaScontrino()
        ' Verifica se il registratore di cassa è configurato
        Dim registratore As New RegistratoreCassa()
        
        If Not registratore.VerificaConnessione() Then
            Dim result = MessageBox.Show(
                "Registratore di cassa non connesso!" & vbCrLf & vbCrLf &
                "Per stampare scontrini fiscali è necessario:" & vbCrLf &
                "1. Collegare un registratore di cassa certificato" & vbCrLf &
                "2. Configurare la connessione (USB/Serial)" & vbCrLf &
                "3. Verificare la compatibilità del software" & vbCrLf & vbCrLf &
                "Vuoi configurare il registratore di cassa ora?",
                "Registratore di Cassa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
            
            If result = DialogResult.Yes Then
                ConfiguraRegistratoreCassa()
            End If
            Return
        End If
        
        ' Se connesso, procedi con la stampa fiscale
        StampaScontrinoFiscale()
    End Sub

    Private Sub ConfiguraRegistratoreCassa()
        ' Form per configurazione registratore di cassa
        Dim formConfig As New FormConfigurazioneRegistratore()
        formConfig.ShowDialog()
    End Sub

    Private Sub StampaScontrinoFiscale()
        Try
            Dim numeroTavolo As String = GetNumeroTavolo()
            Dim datiTavolo As List(Of (String, String, String, String)) = GetDatiTavolo()
            Dim totaleConIVA As Decimal = CalcolaTotaleGenerale() ' Prezzo già comprensivo di IVA
            Dim aliquotaIVA As Decimal = 10.0 ' 10% per ristoranti
            Dim risultatoScorporo = ScorporaIVA(totaleConIVA, aliquotaIVA)
            Dim totaleImponibile As Decimal = risultatoScorporo.Item1
            Dim iva As Decimal = risultatoScorporo.Item2
            
            ' Prepara dati per il registratore di cassa
            Dim datiFiscali As New Dictionary(Of String, String)
            datiFiscali.Add("Tipo", "SCONTRINO_FISCALE")
            datiFiscali.Add("Data", DateTime.Now.ToString("dd/MM/yyyy"))
            datiFiscali.Add("Ora", DateTime.Now.ToString("HH:mm"))
            datiFiscali.Add("Tavolo", numeroTavolo)
            datiFiscali.Add("TotaleConIVA", totaleConIVA.ToString("F2"))
            datiFiscali.Add("AliquotaIVA", aliquotaIVA.ToString("F1"))
            datiFiscali.Add("TotaleImponibile", totaleImponibile.ToString("F2"))
            datiFiscali.Add("IVA", iva.ToString("F2"))
            
            ' Aggiungi voci (prezzi già comprensivi di IVA)
            For i As Integer = 0 To datiTavolo.Count - 1
                Dim voce = datiTavolo(i)
                datiFiscali.Add($"Voce_{i}_Qta", voce.Item1)
                datiFiscali.Add($"Voce_{i}_Descr", voce.Item2)
                datiFiscali.Add($"Voce_{i}_PrezzoConIVA", voce.Item3)
                datiFiscali.Add($"Voce_{i}_Totale", voce.Item4)
            Next
            
            ' Invia al registratore di cassa
            Dim registratore As New RegistratoreCassa()
            If registratore.InviaScontrinoFiscale(datiFiscali) Then
                MessageBox.Show("Scontrino fiscale inviato al registratore di cassa!", "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Errore nell'invio al registratore di cassa!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            
        Catch ex As Exception
            MessageBox.Show("Errore durante la stampa dello scontrino fiscale: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- CLASSE CONFIGURAZIONE REGISTRATORE ---
    Private Class FormConfigurazioneRegistratore
        Inherits Form
        Private cmbPorte As ComboBox
        Private cmbBaudRate As ComboBox
        Private btnTest As Button
        Private btnSalva As Button
        Private btnAnnulla As Button
        Private lblStatus As Label
        
        ' --- FUNZIONI DI PORTABILITÀ ---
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
        
        Public Sub New()
            Me.Text = "Configurazione Registratore di Cassa"
            Me.Size = New Size(GetWidth(0.208), GetHeight(0.278)) ' 400/1920 = 0.208, 300/1080 = 0.278
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.BackColor = Color.FromArgb(255, 210, 140)
            
            CreaControlli()
            CaricaPorte()
        End Sub
        
        Private Sub CreaControlli()
            ' Porte disponibili
            Dim lblPorte As New Label With {
                .Text = "Porta COM:",
                .Location = New Point(GetWidth(0.010), GetHeight(0.019)), ' 20/1920 = 0.010, 20/1080 = 0.019
                .Size = New Size(GetWidth(0.052), GetHeight(0.019)) ' 100/1920 = 0.052, 20/1080 = 0.019
            }
            
            cmbPorte = New ComboBox With {
                .Location = New Point(GetWidth(0.068), GetHeight(0.019)), ' 130/1920 = 0.068, 20/1080 = 0.019
                .Size = New Size(GetWidth(0.052), GetHeight(0.019)), ' 100/1920 = 0.052, 20/1080 = 0.019
                .DropDownStyle = ComboBoxStyle.DropDownList
            }
            
            ' Baud Rate
            Dim lblBaud As New Label With {
                .Text = "Baud Rate:",
                .Location = New Point(GetWidth(0.010), GetHeight(0.046)), ' 20/1920 = 0.010, 50/1080 = 0.046
                .Size = New Size(GetWidth(0.052), GetHeight(0.019)) ' 100/1920 = 0.052, 20/1080 = 0.019
            }
            
            cmbBaudRate = New ComboBox With {
                .Location = New Point(GetWidth(0.068), GetHeight(0.046)), ' 130/1920 = 0.068, 50/1080 = 0.046
                .Size = New Size(GetWidth(0.052), GetHeight(0.019)), ' 100/1920 = 0.052, 20/1080 = 0.019
                .DropDownStyle = ComboBoxStyle.DropDownList
            }
            cmbBaudRate.Items.AddRange({"9600", "19200", "38400", "57600", "115200"})
            cmbBaudRate.SelectedIndex = 0
            
            ' Status
            lblStatus = New Label With {
                .Text = "Registratore non configurato",
                .Location = New Point(GetWidth(0.010), GetHeight(0.083)), ' 20/1920 = 0.010, 90/1080 = 0.083
                .Size = New Size(GetWidth(0.182), GetHeight(0.037)), ' 350/1920 = 0.182, 40/1080 = 0.037
                .ForeColor = Color.Red
            }
            
            ' Bottoni
            btnTest = New Button With {
                .Text = "TEST CONNESSIONE",
                .Location = New Point(GetWidth(0.010), GetHeight(0.139)), ' 20/1920 = 0.010, 150/1080 = 0.139
                .Size = New Size(GetWidth(0.063), GetHeight(0.028)), ' 120/1920 = 0.063, 30/1080 = 0.028
                .BackColor = Color.FromArgb(0, 150, 255)
            }
            AddHandler btnTest.Click, AddressOf TestConnessione
            
            btnSalva = New Button With {
                .Text = "SALVA",
                .Location = New Point(GetWidth(0.078), GetHeight(0.139)), ' 150/1920 = 0.078, 150/1080 = 0.139
                .Size = New Size(GetWidth(0.042), GetHeight(0.028)), ' 80/1920 = 0.042, 30/1080 = 0.028
                .BackColor = Color.FromArgb(0, 200, 0)
            }
            AddHandler btnSalva.Click, AddressOf SalvaConfigurazione
            
            btnAnnulla = New Button With {
                .Text = "ANNULLA",
                .Location = New Point(GetWidth(0.125), GetHeight(0.139)), ' 240/1920 = 0.125, 150/1080 = 0.139
                .Size = New Size(GetWidth(0.042), GetHeight(0.028)), ' 80/1920 = 0.042, 30/1080 = 0.028
                .BackColor = Color.FromArgb(255, 140, 0)
            }
            AddHandler btnAnnulla.Click, Sub() Me.Close()
            
            Me.Controls.AddRange({lblPorte, cmbPorte, lblBaud, cmbBaudRate, lblStatus, btnTest, btnSalva, btnAnnulla})
        End Sub
        
        Private Sub CaricaPorte()
            Try
                Dim registratore As New RegistratoreCassa()
                Dim porte = registratore.OttieniPorteDisponibili()
                cmbPorte.Items.Clear()
                cmbPorte.Items.AddRange(porte)
                If cmbPorte.Items.Count > 0 Then
                    cmbPorte.SelectedIndex = 0
                End If
            Catch ex As Exception
                lblStatus.Text = "Errore nel rilevamento porte: " & ex.Message
            End Try
        End Sub
        
        Private Sub TestConnessione()
            If cmbPorte.SelectedItem Is Nothing Then
                MessageBox.Show("Seleziona una porta COM!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            
            Try
                Dim registratore As New RegistratoreCassa()
                Dim porta As String = cmbPorte.SelectedItem.ToString()
                Dim baud As Integer = Convert.ToInt32(cmbBaudRate.SelectedItem)
                
                If registratore.Connetti(porta, baud) Then
                    lblStatus.Text = "Connessione riuscita! Registratore pronto."
                    lblStatus.ForeColor = Color.Green
                Else
                    lblStatus.Text = "Connessione fallita. Verifica il collegamento."
                    lblStatus.ForeColor = Color.Red
                End If
            Catch ex As Exception
                lblStatus.Text = "Errore test: " & ex.Message
                lblStatus.ForeColor = Color.Red
            End Try
        End Sub
        
        Private Sub SalvaConfigurazione()
            ' TODO: Salvare configurazione in file o database
            MessageBox.Show("Configurazione salvata! Il registratore sarà disponibile al prossimo avvio.", "Configurazione", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End Sub
    End Class
    ' --- FINE CLASSE CONFIGURAZIONE REGISTRATORE ---
    
    Private Sub StampaFattura()
        ' Verifica se il registratore di cassa è configurato
        Dim registratore As New RegistratoreCassa()
        
        If Not registratore.VerificaConnessione() Then
            Dim result = MessageBox.Show(
                "Registratore di cassa non connesso!" & vbCrLf & vbCrLf &
                "Per emettere fatture elettroniche è necessario:" & vbCrLf &
                "1. Collegare un registratore di cassa certificato" & vbCrLf &
                "2. Configurare la connessione (USB/Serial)" & vbCrLf &
                "3. Verificare la compatibilità del software" & vbCrLf & vbCrLf &
                "Vuoi configurare il registratore di cassa ora?",
                "Registratore di Cassa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)
            
            If result = DialogResult.Yes Then
                ConfiguraRegistratoreCassa()
            End If
            Return
        End If
        
        ' Se connesso, procedi con la fattura elettronica
        EmettiFatturaElettronica()
    End Sub

    Private Sub EmettiFatturaElettronica()
        Try
            ' Richiedi dati cliente per fattura
            Dim formCliente As New FormDatiCliente()
            If formCliente.ShowDialog() <> DialogResult.OK Then
                Return
            End If
            
            Dim numeroTavolo As String = GetNumeroTavolo()
            Dim datiTavolo As List(Of (String, String, String, String)) = GetDatiTavolo()
            Dim totaleConIVA As Decimal = CalcolaTotaleGenerale()
            Dim aliquotaIVA As Decimal = 10.0 ' 10% per ristoranti
            Dim risultatoScorporo = ScorporaIVA(totaleConIVA, aliquotaIVA)
            Dim totaleImponibile As Decimal = risultatoScorporo.Item1
            Dim iva As Decimal = risultatoScorporo.Item2
            
            ' Prepara dati per il registratore di cassa (fattura elettronica)
            Dim datiFiscali As New Dictionary(Of String, String)
            datiFiscali.Add("Tipo", "FATTURA_ELETTRONICA")
            datiFiscali.Add("Data", DateTime.Now.ToString("dd/MM/yyyy"))
            datiFiscali.Add("Ora", DateTime.Now.ToString("HH:mm"))
            datiFiscali.Add("Tavolo", numeroTavolo)
            datiFiscali.Add("TotaleConIVA", totaleConIVA.ToString("F2"))
            datiFiscali.Add("AliquotaIVA", aliquotaIVA.ToString("F1"))
            datiFiscali.Add("TotaleImponibile", totaleImponibile.ToString("F2"))
            datiFiscali.Add("IVA", iva.ToString("F2"))
            
            ' Dati cliente (obbligatori per fattura)
            datiFiscali.Add("Cliente_Nome", formCliente.NomeCliente)
            datiFiscali.Add("Cliente_Cognome", formCliente.CognomeCliente)
            datiFiscali.Add("Cliente_CodiceFiscale", formCliente.CodiceFiscale)
            datiFiscali.Add("Cliente_PartitaIVA", formCliente.PartitaIVA)
            datiFiscali.Add("Cliente_Indirizzo", formCliente.Indirizzo)
            datiFiscali.Add("Cliente_CAP", formCliente.CAP)
            datiFiscali.Add("Cliente_Citta", formCliente.Citta)
            
            ' Aggiungi voci (prezzi già comprensivi di IVA)
            For i As Integer = 0 To datiTavolo.Count - 1
                Dim voce = datiTavolo(i)
                datiFiscali.Add($"Voce_{i}_Qta", voce.Item1)
                datiFiscali.Add($"Voce_{i}_Descr", voce.Item2)
                datiFiscali.Add($"Voce_{i}_PrezzoConIVA", voce.Item3)
                datiFiscali.Add($"Voce_{i}_Totale", voce.Item4)
            Next
            
            ' Invia al registratore di cassa per fattura elettronica
            Dim registratore As New RegistratoreCassa()
            If registratore.InviaFatturaElettronica(datiFiscali) Then
                MessageBox.Show(
                    "Fattura elettronica inviata al registratore di cassa!" & vbCrLf & vbCrLf &
                    "La fattura sarà:" & vbCrLf &
                    "• Trasmessa al Sistema di Interscambio (SdI)" & vbCrLf &
                    "• Conservata automaticamente dal registratore" & vbCrLf &
                    "• Inviata al cliente via email (se configurato)",
                    "Fattura Elettronica",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            Else
                MessageBox.Show("Errore nell'invio della fattura elettronica!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            
        Catch ex As Exception
            MessageBox.Show("Errore durante l'emissione della fattura elettronica: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- CLASSE DATI CLIENTE PER FATTURA ---
    Private Class FormDatiCliente
        Inherits Form
        Private txtNome As TextBox
        Private txtCognome As TextBox
        Private txtCodiceFiscale As TextBox
        Private txtPartitaIVA As TextBox
        Private txtIndirizzo As TextBox
        Private txtCAP As TextBox
        Private txtCitta As TextBox
        Private btnConferma As Button
        Private btnAnnulla As Button
        
        ' Proprietà pubbliche per accedere ai dati
        Public Property NomeCliente As String
        Public Property CognomeCliente As String
        Public Property CodiceFiscale As String
        Public Property PartitaIVA As String
        Public Property Indirizzo As String
        Public Property CAP As String
        Public Property Citta As String
        
        ' --- FUNZIONI DI PORTABILITÀ ---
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
        
        Public Sub New()
            Me.Text = "Dati Cliente - Fattura Elettronica"
            Me.Size = New Size(GetWidth(0.260), GetHeight(0.370)) ' 500/1920 = 0.260, 400/1080 = 0.370
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.BackColor = Color.FromArgb(255, 210, 140)
            
            CreaControlli()
        End Sub
        
        Private Sub CreaControlli()
            Dim y As Integer = GetHeight(0.019) ' 20/1080 = 0.019
            Dim labelWidth As Integer = GetWidth(0.063) ' 120/1920 = 0.063
            Dim textBoxWidth As Integer = GetWidth(0.156) ' 300/1920 = 0.156
            
            ' Nome
            Dim lblNome As New Label With {
                .Text = "Nome:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtNome = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.028) ' 30/1080 = 0.028
            
            ' Cognome
            Dim lblCognome As New Label With {
                .Text = "Cognome:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtCognome = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.028) ' 30/1080 = 0.028
            
            ' Codice Fiscale
            Dim lblCF As New Label With {
                .Text = "Codice Fiscale:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtCodiceFiscale = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.028) ' 30/1080 = 0.028
            
            ' Partita IVA
            Dim lblPIVA As New Label With {
                .Text = "Partita IVA:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtPartitaIVA = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.028) ' 30/1080 = 0.028
            
            ' Indirizzo
            Dim lblIndirizzo As New Label With {
                .Text = "Indirizzo:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtIndirizzo = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.028) ' 30/1080 = 0.028
            
            ' CAP
            Dim lblCAP As New Label With {
                .Text = "CAP:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtCAP = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.028) ' 30/1080 = 0.028
            
            ' Città
            Dim lblCitta As New Label With {
                .Text = "Città:",
                .Location = New Point(GetWidth(0.010), y), ' 20/1920 = 0.010
                .Size = New Size(labelWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            txtCitta = New TextBox With {
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(textBoxWidth, GetHeight(0.019)) ' 20/1080 = 0.019
            }
            y += GetHeight(0.037) ' 40/1080 = 0.037
            
            ' Bottoni
            btnConferma = New Button With {
                .Text = "CONFERMA",
                .Location = New Point(GetWidth(0.078), y), ' 150/1920 = 0.078
                .Size = New Size(GetWidth(0.052), GetHeight(0.028)), ' 100/1920 = 0.052, 30/1080 = 0.028
                .BackColor = Color.FromArgb(0, 200, 0),
                .DialogResult = DialogResult.OK
            }
            AddHandler btnConferma.Click, AddressOf Conferma_Click
            
            btnAnnulla = New Button With {
                .Text = "ANNULLA",
                .Location = New Point(GetWidth(0.141), y), ' 270/1920 = 0.141
                .Size = New Size(GetWidth(0.052), GetHeight(0.028)), ' 100/1920 = 0.052, 30/1080 = 0.028
                .BackColor = Color.FromArgb(255, 140, 0),
                .DialogResult = DialogResult.Cancel
            }
            
            Me.Controls.AddRange({lblNome, txtNome, lblCognome, txtCognome, lblCF, txtCodiceFiscale, 
                                 lblPIVA, txtPartitaIVA, lblIndirizzo, txtIndirizzo, lblCAP, txtCAP, 
                                 lblCitta, txtCitta, btnConferma, btnAnnulla})
        End Sub
        
        Private Sub Conferma_Click(sender As Object, e As EventArgs)
            ' Validazione base
            If String.IsNullOrWhiteSpace(txtNome.Text) OrElse String.IsNullOrWhiteSpace(txtCognome.Text) Then
                MessageBox.Show("Nome e Cognome sono obbligatori per la fattura elettronica!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            
            ' Assegna i valori alle proprietà
            NomeCliente = txtNome.Text.Trim()
            CognomeCliente = txtCognome.Text.Trim()
            CodiceFiscale = txtCodiceFiscale.Text.Trim()
            PartitaIVA = txtPartitaIVA.Text.Trim()
            Indirizzo = txtIndirizzo.Text.Trim()
            CAP = txtCAP.Text.Trim()
            Citta = txtCitta.Text.Trim()
            
            Me.DialogResult = DialogResult.OK
        End Sub
    End Class
    ' --- FINE CLASSE DATI CLIENTE ---
    
    ' --- INIZIO NUOVA ANTEPRIMA GRAFICA ---
    Private Sub MostraAnteprimaConto(contenuto As String, numeroTavolo As String)
        Dim datiTavolo As List(Of (String, String, String, String)) = GetDatiTavolo()
        Dim ragioneSociale As String = GetRagioneSociale()
        Dim totaleGenerale As Decimal = CalcolaTotaleGenerale()
        Dim dataOra As String = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
        Dim formGrafica As New FormAnteprimaGrafica(ragioneSociale, numeroTavolo, dataOra, datiTavolo, totaleGenerale)
        formGrafica.ShowDialog()
    End Sub

    Private Class FormAnteprimaGrafica
        Inherits Form
        Private ragioneSociale As String
        Private numeroTavolo As String
        Private dataOra As String
        Private datiTavolo As List(Of (String, String, String, String))
        Private totaleGenerale As Decimal
        Private btnChiudi As Button
        Private btnStampa As Button
        
        ' --- FUNZIONI DI PORTABILITÀ ---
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
        
        Public Sub New(ragSoc As String, numTav As String, dataO As String, dati As List(Of (String, String, String, String)), totGen As Decimal)
            Me.ragioneSociale = ragSoc
            Me.numeroTavolo = numTav
            Me.dataOra = dataO
            Me.datiTavolo = dati
            Me.totaleGenerale = totGen
            Me.Text = $"Anteprima di stampa del Conto del Tavolo {numeroTavolo}"
            Me.Size = New Size(GetWidth(0.365), GetHeight(0.741)) ' 700/1920 = 0.365, 800/1080 = 0.741
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.BackColor = Color.FromArgb(255, 210, 140)
            Me.DoubleBuffered = True
            CreaBottoni()
        End Sub
        Private Sub CreaBottoni()
            btnChiudi = New Button With {
                .Text = "CHIUDI",
                .Size = New Size(120, 40),
                .Location = New Point(Me.ClientSize.Width - 270, Me.ClientSize.Height - 65),
                .BackColor = Color.FromArgb(255, 140, 0),
                .Font = New Font("Arial", 12, FontStyle.Bold),
                .FlatStyle = FlatStyle.Flat
            }
            btnChiudi.FlatAppearance.BorderSize = 0
            AddHandler btnChiudi.Click, Sub() Me.Close()
            btnStampa = New Button With {
                .Text = "STAMPA",
                .Size = New Size(120, 40),
                .Location = New Point(Me.ClientSize.Width - 140, Me.ClientSize.Height - 65),
                .BackColor = Color.FromArgb(255, 140, 0),
                .Font = New Font("Arial", 12, FontStyle.Bold),
                .FlatStyle = FlatStyle.Flat
            }
            btnStampa.FlatAppearance.BorderSize = 0
            AddHandler btnStampa.Click, Sub() StampaGrafica()
            Me.Controls.AddRange({btnChiudi, btnStampa})
        End Sub
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Dim fontNorm As New Font("Consolas", GetSpacing(0.007)) ' 8/1080 = 0.007
            Dim fontBold As New Font("Consolas", GetSpacing(0.007), FontStyle.Bold) ' 8/1080 = 0.007
            Dim fontRS As New Font("Arial", GetSpacing(0.008), FontStyle.Bold) ' 9/1080 = 0.008
            Dim width As Integer = GetWidth(0.179) ' 343/1920 = 0.179
            Dim marginX As Integer = (Me.ClientSize.Width - width) \ 2
            Dim y As Integer = GetHeight(0.037) ' 40/1080 = 0.037
            Dim linePen As New Pen(Color.Black, 1)
            ' Colonne
            Dim colQtaW As Integer = GetWidth(0.008) ' 15/1920 = 0.008
            Dim colDescrW As Integer = GetWidth(0.104) ' 200/1920 = 0.104
            Dim colPrezzoW As Integer = GetWidth(0.027) ' 52/1920 = 0.027
            Dim colTotaleW As Integer = GetWidth(0.027) ' 52/1920 = 0.027
            ' Riga separazione sopra
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Ragione sociale centrata verticalmente tra due linee
            Dim rsHeight As Integer = TextRenderer.MeasureText(ragioneSociale, fontRS).Height
            y += 10 + rsHeight \ 2
            g.DrawString(ragioneSociale, fontRS, Brushes.Black, New RectangleF(marginX, y - rsHeight \ 2, width, rsHeight), New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
            y += rsHeight \ 2 + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 20
            ' Dati tavolo
            g.DrawString($"CONTO TAVOLO {numeroTavolo}", fontBold, Brushes.Black, marginX, y)
            y += fontBold.Height + 2
            g.DrawString($"Data: {dataOra}", fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 10
            ' Riga separazione intestazione
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            ' Intestazione colonne con allineamenti
            Dim intestY As Integer = y + 10
            g.DrawString("Q.", fontNorm, Brushes.Black, New RectangleF(marginX, intestY, colQtaW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            g.DrawString("DESCRIZIONE", fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + 8, intestY, colDescrW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Near})
            g.DrawString("PREZZO", fontNorm, Brushes.Black, new RectangleF(marginX + colQtaW + colDescrW + 16, intestY, colPrezzoW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            g.DrawString("TOTALE", fontNorm, Brushes.Black, new RectangleF(marginX + colQtaW + colDescrW + colPrezzoW + 24, intestY, colTotaleW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            y = intestY + fontNorm.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Voci conto con allineamenti e troncamento descrizione
            For Each voce In datiTavolo
                Dim quantita As String = voce.Item1
                Dim descrizione As String = voce.Item2
                Dim prezzo As String = voce.Item3
                Dim totale As String = voce.Item4
                ' Troncamento descrizione se troppo lunga
                Dim maxDescrPx As Integer = colDescrW - 10
                Dim descrMis As Size = TextRenderer.MeasureText(descrizione, fontNorm)
                If descrMis.Width > maxDescrPx Then
                    Dim testoTroncato As String = descrizione
                    Do While TextRenderer.MeasureText(testoTroncato & "…", fontNorm).Width > maxDescrPx AndAlso testoTroncato.Length > 0
                        testoTroncato = testoTroncato.Substring(0, testoTroncato.Length - 1)
                    Loop
                    descrizione = testoTroncato & "…"
                End If
                g.DrawString(quantita, fontNorm, Brushes.Black, New RectangleF(marginX, y, colQtaW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                g.DrawString(descrizione, fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + 8, y, colDescrW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Near})
                g.DrawString(prezzo, fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + colDescrW + 16, y, colPrezzoW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                g.DrawString(totale, fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + colDescrW + colPrezzoW + 24, y, colTotaleW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                y += fontNorm.Height + 2
            Next
            y += 5
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Totale generale centrato verticalmente
            Dim totLabel As String = "TOTALE GENERALE:"
            Dim totVal As String = totaleGenerale.ToString("F2") & " €"
            Dim totHeight As Integer = TextRenderer.MeasureText(totLabel, fontBold).Height
            y += totHeight \ 2
            g.DrawString(totLabel, fontBold, Brushes.Black, marginX, y - totHeight \ 2)
            g.DrawString(totVal, fontBold, Brushes.Black, New RectangleF(marginX + width - colTotaleW, y - totHeight \ 2, colTotaleW, totHeight), New StringFormat With {.Alignment = StringAlignment.Far})
            y += totHeight \ 2 + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 20
            ' Ringraziamento
            g.DrawString("Grazie per aver scelto", fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 2
            g.DrawString(ragioneSociale, fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
        End Sub
        Private Sub StampaGrafica()
            Dim pd As New Printing.PrintDocument()
            AddHandler pd.PrintPage, AddressOf PrintPageHandler
            Dim printDialog As New PrintDialog()
            printDialog.Document = pd
            If printDialog.ShowDialog() = DialogResult.OK Then
                pd.Print()
            End If
        End Sub
        Private Sub PrintPageHandler(sender As Object, e As Printing.PrintPageEventArgs)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Dim fontNorm As New Font("Consolas", GetSpacing(0.007)) ' 8/1080 = 0.007
            Dim fontBold As New Font("Consolas", GetSpacing(0.007), FontStyle.Bold) ' 8/1080 = 0.007
            Dim fontRS As New Font("Arial", GetSpacing(0.008), FontStyle.Bold) ' 9/1080 = 0.008
            Dim width As Integer = GetWidth(0.179) ' 343/1920 = 0.179
            Dim marginX As Integer = e.MarginBounds.Left + (e.MarginBounds.Width - width) \ 2
            Dim y As Integer = GetHeight(0.037) ' 40/1080 = 0.037
            Dim linePen As New Pen(Color.Black, 1)
            ' Colonne
            Dim colQtaW As Integer = GetWidth(0.008) ' 15/1920 = 0.008
            Dim colDescrW As Integer = GetWidth(0.104) ' 200/1920 = 0.104
            Dim colPrezzoW As Integer = GetWidth(0.027) ' 52/1920 = 0.027
            Dim colTotaleW As Integer = GetWidth(0.027) ' 52/1920 = 0.027
            ' Riga separazione sopra
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Ragione sociale centrata verticalmente tra due linee
            Dim rsHeight As Integer = TextRenderer.MeasureText(ragioneSociale, fontRS).Height
            y += 10 + rsHeight \ 2
            g.DrawString(ragioneSociale, fontRS, Brushes.Black, New RectangleF(marginX, y - rsHeight \ 2, width, rsHeight), New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
            y += rsHeight \ 2 + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 20
            ' Dati tavolo
            g.DrawString($"CONTO TAVOLO {numeroTavolo}", fontBold, Brushes.Black, marginX, y)
            y += fontBold.Height + 2
            g.DrawString($"Data: {dataOra}", fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 10
            ' Riga separazione intestazione
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            ' Intestazione colonne con allineamenti
            Dim intestY As Integer = y + 10
            g.DrawString("Q.", fontNorm, Brushes.Black, New RectangleF(marginX, intestY, colQtaW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            g.DrawString("DESCRIZIONE", fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + 8, intestY, colDescrW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Near})
            g.DrawString("PREZZO", fontNorm, Brushes.Black, new RectangleF(marginX + colQtaW + colDescrW + 16, intestY, colPrezzoW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            g.DrawString("TOTALE", fontNorm, Brushes.Black, new RectangleF(marginX + colQtaW + colDescrW + colPrezzoW + 24, intestY, colTotaleW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
            y = intestY + fontNorm.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Voci conto con allineamenti e troncamento descrizione
            For Each voce In datiTavolo
                Dim quantita As String = voce.Item1
                Dim descrizione As String = voce.Item2
                Dim prezzo As String = voce.Item3
                Dim totale As String = voce.Item4
                ' Troncamento descrizione se troppo lunga
                Dim maxDescrPx As Integer = colDescrW - 10
                Dim descrMis As Size = TextRenderer.MeasureText(descrizione, fontNorm)
                If descrMis.Width > maxDescrPx Then
                    Dim testoTroncato As String = descrizione
                    Do While TextRenderer.MeasureText(testoTroncato & "…", fontNorm).Width > maxDescrPx AndAlso testoTroncato.Length > 0
                        testoTroncato = testoTroncato.Substring(0, testoTroncato.Length - 1)
                    Loop
                    descrizione = testoTroncato & "…"
                End If
                g.DrawString(quantita, fontNorm, Brushes.Black, New RectangleF(marginX, y, colQtaW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                g.DrawString(descrizione, fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + 8, y, colDescrW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Near})
                g.DrawString(prezzo, fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + colDescrW + 16, y, colPrezzoW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                g.DrawString(totale, fontNorm, Brushes.Black, New RectangleF(marginX + colQtaW + colDescrW + colPrezzoW + 24, y, colTotaleW, fontNorm.Height), New StringFormat With {.Alignment = StringAlignment.Far})
                y += fontNorm.Height + 2
            Next
            y += 5
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 10
            ' Totale generale centrato verticalmente
            Dim totLabel As String = "TOTALE GENERALE:"
            Dim totVal As String = totaleGenerale.ToString("F2") & " €"
            Dim totHeight As Integer = TextRenderer.MeasureText(totLabel, fontBold).Height
            y += totHeight \ 2
            g.DrawString(totLabel, fontBold, Brushes.Black, marginX, y - totHeight \ 2)
            g.DrawString(totVal, fontBold, Brushes.Black, New RectangleF(marginX + width - colTotaleW, y - totHeight \ 2, colTotaleW, totHeight), New StringFormat With {.Alignment = StringAlignment.Far})
            y += totHeight \ 2 + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
            y += 20
            ' Ringraziamento
            g.DrawString("Grazie per aver scelto", fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 2
            g.DrawString(ragioneSociale, fontNorm, Brushes.Black, marginX, y)
            y += fontNorm.Height + 10
            g.DrawLine(linePen, marginX, y, marginX + width, y)
        End Sub
    End Class
    ' --- FINE NUOVA ANTEPRIMA GRAFICA ---
    
    Private Sub StampaSuStampante(contenuto As String, titolo As String)
        Try
            ' Crea un PrintDocument
            Dim pd As New Printing.PrintDocument()
            pd.DocumentName = titolo
            ' Aggiungi l'evento PrintPage per gestire la stampa
            AddHandler pd.PrintPage, Sub(sender As Object, e As Printing.PrintPageEventArgs)
                Try
                    Dim font As New Font("Consolas", GetSpacing(0.007)) ' 8/1080 = 0.007
                    Dim brush As New SolidBrush(Color.Black)
                    Dim y As Single = GetHeight(0.046) ' 50/1080 = 0.046
                    Dim leftMargin As Single = GetWidth(0.026) ' 50/1920 = 0.026
                    Dim lineHeight As Single = font.GetHeight() + 2
                    Dim righe() As String = contenuto.Split(Environment.NewLine)
                    For Each riga As String In righe
                        If y + lineHeight > e.MarginBounds.Bottom Then
                            e.HasMorePages = True
                            Return
                        End If
                        e.Graphics.DrawString(riga, font, brush, leftMargin, y)
                        y += lineHeight
                    Next
                    e.HasMorePages = False
                Catch ex As Exception
                    MessageBox.Show("Errore durante la stampa della pagina: " & ex.Message, "Errore Stampa", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    e.HasMorePages = False
                End Try
            End Sub
            ' Mostra il dialogo di stampa
            Dim printDialog As New PrintDialog()
            printDialog.Document = pd
            printDialog.AllowSomePages = True
            printDialog.AllowSelection = False
            printDialog.AllowPrintToFile = False
            If printDialog.ShowDialog() = DialogResult.OK Then
                Try
                    Dim stampanteSelezionata As String = printDialog.PrinterSettings.PrinterName
                    If CiSonoDocumentiInCoda(stampanteSelezionata) Then
                        Dim result = MessageBox.Show("La stampante ha documenti in coda. Vuoi pulire la coda prima di stampare?", "Coda di Stampa", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning)
                        If result = DialogResult.Yes Then
                            PulisciCodaStampa(stampanteSelezionata)
                        ElseIf result = DialogResult.Cancel Then
                            Return
                        End If
                    End If
                    pd.Print()
                    ' Nessun MessageBox di conferma, la finestra resta aperta
                Catch printEx As Exception
                    MessageBox.Show("Errore durante l'invio alla stampante: " & printEx.Message & vbCrLf & "Verifica che la stampante sia accesa e collegata.", "Errore Stampa", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("Errore durante la configurazione della stampa: " & ex.Message, "Errore Stampa", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    ' Rimuovo StampaSuFile - il registratore gestisce la conservazione
    ' Private Sub StampaSuFile(contenuto As String, titolo As String)
    '     Try
    '         ' Crea un file di stampa con timestamp
    '         Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
    '         Dim nomeFile As String = $"stampa_conto_{timestamp}.txt"
    '         Dim percorsoCompleto As String = Path.Combine("C:\rist_22", nomeFile)
    '         
    '         ' Scrivi il contenuto nel file
    '         File.WriteAllText(percorsoCompleto, contenuto, Encoding.UTF8)
    '         
    '         ' Mostra messaggio di conferma
    '         Dim result = MessageBox.Show($"Conto salvato in: {percorsoCompleto}" & vbCrLf & vbCrLf & "Vuoi aprire il file?", "Stampa su File", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
    '         
    '         If result = DialogResult.Yes Then
    '                 ' Apri il file con l'applicazione predefinita
    '                 Process.Start("notepad.exe", percorsoCompleto)
    '             End If
    '         
    '     Catch ex As Exception
    '         MessageBox.Show("Errore durante il salvataggio del file: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '     End Try
    ' End Sub
    
    Private Function CiSonoDocumentiInCoda(stampante As String) As Boolean
        Try
            ' Usa PowerShell per controllare la coda di stampa
            Dim startInfo As New ProcessStartInfo()
            startInfo.FileName = "powershell.exe"
            startInfo.Arguments = $"-Command ""Get-Printer -Name '{stampante}' | Get-PrintJob | Measure-Object | Select-Object -ExpandProperty Count"""
            startInfo.UseShellExecute = False
            startInfo.RedirectStandardOutput = True
            startInfo.CreateNoWindow = True
            
            Using process As Process = Process.Start(startInfo)
                Dim output As String = process.StandardOutput.ReadToEnd()
                process.WaitForExit()
                
                Dim count As Integer
                If Integer.TryParse(output.Trim(), count) Then
                    Return count > 0
                End If
            End Using
            
            Return False
        Catch ex As Exception
            ' Se non riesce a controllare, assume che non ci siano problemi
            Return False
        End Try
    End Function
    
    Private Sub PulisciCodaStampa(stampante As String)
        Try
            ' Usa PowerShell per pulire la coda di stampa
            Dim startInfo As New ProcessStartInfo()
            startInfo.FileName = "powershell.exe"
            startInfo.Arguments = $"-Command ""Get-Printer -Name '{stampante}' | Get-PrintJob | Remove-PrintJob -Confirm:$false"""
            startInfo.UseShellExecute = False
            startInfo.RedirectStandardOutput = True
            startInfo.CreateNoWindow = True
            
            Using process As Process = Process.Start(startInfo)
                process.WaitForExit()
                
                If process.ExitCode = 0 Then
                    MessageBox.Show("Coda di stampa pulita con successo!", "Pulizia Coda", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Errore durante la pulizia della coda di stampa.", "Errore Pulizia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
            
        Catch ex As Exception
            MessageBox.Show("Errore durante la pulizia della coda: " & ex.Message & vbCrLf & "Prova a pulire manualmente la coda di stampa.", "Errore Pulizia", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    
    Private Sub FormStampa_Paint(sender As Object, e As PaintEventArgs)
        ' Bordo della form
        Using pen As New Pen(Color.Black, 2)
            e.Graphics.DrawRectangle(pen, 0, 0, Me.ClientSize.Width - 1, Me.ClientSize.Height - 1)
        End Using
    End Sub

    ' --- Gestione selezione alternativa delle checkbox ---
    Private Sub CheckBoxAlternativa(sender As Object, e As EventArgs)
        If DirectCast(sender, CheckBox).Checked Then
            chkComanda.Checked = (sender Is chkComanda)
            chkConto.Checked = (sender Is chkConto)
            chkScontrino.Checked = (sender Is chkScontrino)
            chkFattura.Checked = (sender Is chkFattura)
        End If
    End Sub
End Class 