Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.OleDb

Public Class FormDettaglioPrenotazione
    Inherits Form
    Private txtNome As TextBox
    Private txtTelefono As TextBox
    Private dtpData As DateTimePicker
    Private txtOra As TextBox
    Private numPersone As NumericUpDown
    Private txtTavolo As TextBox
    Private txtNote As TextBox
    Private cboStato As ComboBox
    Private btnSalva As Button
    Private btnAnnulla As Button

    
         ' Tastiera integrata direttamente nel form
     Private pnlTastiera As Panel
     Private isTastieraVisible As Boolean = False
     Private isNumericMode As Boolean = False
     Private isShiftMode As Boolean = False
     Private tastieraWidth As Integer
     Private tastieraHeight As Integer
     Private tastieraX As Integer
     Private tastieraY As Integer
     Private ultimoControlloAttivo As TextBox ' Ricorda l'ultimo TextBox attivo
    
    Private prenotazioneId As Integer = -1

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

    Public Sub New()
        Me.New(-1)
    End Sub

    Public Sub New(id As Integer)
        prenotazioneId = id
        Me.Name = "FormDettaglioPrenotazione" ' Imposta esplicitamente il nome del form
        Me.Text = If(id = -1, "Nuova Prenotazione", "Modifica Prenotazione")
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(255, 210, 140)
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.SizeGripStyle = SizeGripStyle.Show

        ' Imposta le dimensioni finali del form (+25% larghezza, +20% altezza per centrare tastiera)
        Dim larghezzaBase As Integer = GetWidth(0.35)
        Dim altezzaBase As Integer = GetHeight(0.6)
        Dim nuovaLarghezza As Integer = CInt(larghezzaBase * 1.25)
        Dim nuovaAltezza As Integer = CInt(altezzaBase * 1.2)
        
        Me.Size = New Size(nuovaLarghezza, nuovaAltezza)
        
        ' Crea i controlli DOPO aver impostato le dimensioni finali
        CreaControlli()
        
        ' Inizializza la tastiera DOPO aver creato i controlli e impostato le dimensioni
        InizializzaTastiera()
        
        If id <> -1 Then
            CaricaDati(id)
        End If
        
        ' Aggiungi evento Load per inizializzazioni post-costruzione
        AddHandler Me.Load, AddressOf FormDettaglioPrenotazione_Load
    End Sub
    
    Private Sub FormDettaglioPrenotazione_Load(sender As Object, e As EventArgs)
        ' Mostra la tastiera all'apertura del form
        MostraTastiera()
    End Sub

    Private Sub CreaControlli()
        ' Calcola dimensioni adattive
        Dim marginTop As Integer = GetHeight(0.02)      ' 2% dell'altezza schermo
        Dim marginLeft As Integer = GetWidth(0.02)      ' 2% della larghezza schermo
        Dim labelWidth As Integer = GetWidth(0.08)      ' 8% della larghezza schermo
        Dim controlWidth As Integer = GetWidth(0.25)    ' 25% della larghezza schermo
        Dim height As Integer = GetHeight(0.035)        ' 3.5% dell'altezza schermo
        Dim spacing As Integer = GetHeight(0.04)        ' 4% dell'altezza schermo
        Dim y As Integer = marginTop

        ' Nome Cliente
        Dim lblNome As New Label
        With lblNome
            .Text = "Nome:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblNome)

        txtNome = New TextBox
        With txtNome
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
        End With
        AddHandler txtNome.GotFocus, AddressOf TextBox_GotFocus
        Me.Controls.Add(txtNome)
        y += spacing

        ' Telefono
        Dim lblTelefono As New Label
        With lblTelefono
            .Text = "Telefono:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblTelefono)

        txtTelefono = New TextBox
        With txtTelefono
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
        End With
        AddHandler txtTelefono.GotFocus, AddressOf TextBox_GotFocus
        Me.Controls.Add(txtTelefono)
        y += spacing

        ' Data
        Dim lblData As New Label
        With lblData
            .Text = "Data:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblData)

        dtpData = New DateTimePicker
        With dtpData
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
            .Format = DateTimePickerFormat.Short
            .Value = Today
        End With
        Me.Controls.Add(dtpData)
        y += spacing

        ' Ora
        Dim lblOra As New Label
        With lblOra
            .Text = "Ora:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblOra)

        txtOra = New TextBox
        With txtOra
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
            .Text = "20:00"
        End With
        AddHandler txtOra.GotFocus, AddressOf TextBox_GotFocus
        Me.Controls.Add(txtOra)
        y += spacing

        ' Numero Persone
        Dim lblPersone As New Label
        With lblPersone
            .Text = "Persone:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblPersone)

        numPersone = New NumericUpDown
        With numPersone
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
            .Minimum = 1
            .Maximum = 20
            .Value = 2
        End With
        Me.Controls.Add(numPersone)
        y += spacing

        ' Tavolo
        Dim lblTavolo As New Label
        With lblTavolo
            .Text = "Tavolo:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblTavolo)

        txtTavolo = New TextBox
        With txtTavolo
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
        End With
        AddHandler txtTavolo.GotFocus, AddressOf TextBox_GotFocus
        Me.Controls.Add(txtTavolo)
        y += spacing

        ' Note
        Dim lblNote As New Label
        With lblNote
            .Text = "Note:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblNote)

        txtNote = New TextBox
        With txtNote
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
        End With
        AddHandler txtNote.GotFocus, AddressOf TextBox_GotFocus
        Me.Controls.Add(txtNote)
        y += spacing

        ' Stato
        Dim lblStato As New Label
        With lblStato
            .Text = "Stato:"
            .Location = New Point(marginLeft, y)
            .Size = New Size(labelWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        End With
        Me.Controls.Add(lblStato)

        cboStato = New ComboBox
        With cboStato
            .Location = New Point(marginLeft + labelWidth + GetWidth(0.01), y)
            .Size = New Size(controlWidth, height)
            .Font = New Font("Arial", GetSpacing(0.012))
            .DropDownStyle = ComboBoxStyle.DropDownList
        End With
        cboStato.Items.AddRange(New String() {"Confermata", "In attesa", "Cancellata"})
        cboStato.SelectedIndex = 0
        Me.Controls.Add(cboStato)
        
        ' Calcola la posizione Y per centrare verticalmente i tre tasti tra Stato e tastiera
        Dim posizioneYStato As Integer = y ' Posizione Y della ComboBox Stato
        Dim posizioneYTastiera As Integer = Me.Height - CInt(Me.Height * 0.25 * 1.2) - GetHeight(0.08) ' Posizione Y della tastiera (aggiornata)
        Dim posizioneYCentrale As Integer = posizioneYStato + ((posizioneYTastiera - posizioneYStato) \ 2) ' Posizione centrale
        
        y = posizioneYCentrale ' Posiziona i tasti al centro

        ' Pulsanti centrati orizzontalmente
        Dim buttonWidth As Integer = CInt(GetWidth(0.12) * 0.98) ' Riduce la larghezza del 2% per far respirare i tasti
        Dim buttonHeight As Integer = GetHeight(0.05)
        Dim buttonSpacing As Integer = GetWidth(0.02)
        Dim iconWidth As Integer = CInt(buttonWidth * 0.3) ' Larghezza dimezzata del tasto tastiera (icona)
        
        ' Calcola la posizione per centrare i due tasti
        Dim totalWidth As Integer = buttonWidth + buttonSpacing + buttonWidth
        Dim startX As Integer = (Me.Width - totalWidth) \ 2

        btnSalva = New Button
        With btnSalva
            .Text = "SALVA"
            .Location = New Point(startX, y)
            .Size = New Size(buttonWidth, buttonHeight)
            .Font = New Font("Arial", GetHeight(0.015), FontStyle.Regular)
            .BackColor = Color.FromArgb(255, 255, 230, 140)
            .ForeColor = Color.Black
            .FlatStyle = FlatStyle.Flat
        End With
        AddHandler btnSalva.Click, AddressOf Salva_Click
        Me.Controls.Add(btnSalva)

        btnAnnulla = New Button
        With btnAnnulla
            .Text = "ANNULLA"
            .Location = New Point(startX + buttonWidth + buttonSpacing, y)
            .Size = New Size(buttonWidth, buttonHeight)
            .Font = New Font("Arial", GetHeight(0.015), FontStyle.Regular)
            .BackColor = Color.FromArgb(255, 255, 230, 140)
            .ForeColor = Color.Black
            .FlatStyle = FlatStyle.Flat
        End With
        AddHandler btnAnnulla.Click, AddressOf Annulla_Click
        Me.Controls.Add(btnAnnulla)
    End Sub

    Private Sub InizializzaTastiera()
        ' Calcola dimensioni della tastiera - bilanciata per estetica
        tastieraWidth = CInt(Me.Width * 0.74 * 1.02)  ' 74% della larghezza del form + 2% per più spazio
        tastieraHeight = CInt(Me.Height * 0.25 * 1.2) ' 25% dell'altezza del form + 20%
        
        ' Posiziona la tastiera centrata
        tastieraX = (Me.Width - tastieraWidth) \ 2
        tastieraY = Me.Height - tastieraHeight - GetHeight(0.08) ' 8% dell'altezza schermo dal basso per distanza estetica
        
        ' Crea il pannello della tastiera con lo stesso stile del form
        pnlTastiera = New Panel
        With pnlTastiera
            .Size = New Size(tastieraWidth, tastieraHeight)
            .Location = New Point(tastieraX, tastieraY)
            .BackColor = Color.FromArgb(245, 245, 220) ' Beige chiaro elegante per lo sfondo
            .BorderStyle = BorderStyle.FixedSingle
            .Visible = False
        End With
        
        ' Aggiungi al form stesso
        Me.Controls.Add(pnlTastiera)
        
        ' Crea i controlli della tastiera
        CreaControlliTastiera()
    End Sub

    Private Sub CreaControlliTastiera()
        ' Crea i tasti della tastiera (senza bottone chiudi)
        CreaTastiTastiera()
    End Sub

    Private Sub CreaTastiTastiera()
        ' Rimuovi tutti i tasti esistenti
        Dim controlsToRemove As New List(Of Control)
        For Each ctrl As Control In pnlTastiera.Controls
            If ctrl.GetType() = GetType(Button) Then
                controlsToRemove.Add(ctrl)
            End If
        Next
        
        For Each ctrl In controlsToRemove
            pnlTastiera.Controls.Remove(ctrl)
            ctrl.Dispose()
        Next
        
        ' Ridimensiona il pannello per la modalità numerica
        If isNumericMode Then
            pnlTastiera.Size = New Size(CInt(tastieraWidth * 0.42), tastieraHeight)
            pnlTastiera.Location = New Point((Me.Width - CInt(tastieraWidth * 0.42)) \ 2, tastieraY)
        Else
            pnlTastiera.Size = New Size(tastieraWidth, tastieraHeight)
            pnlTastiera.Location = New Point(tastieraX, tastieraY)
        End If

                 ' Calcola dimensioni e posizioni per il layout QWERTY esatto
         Dim buttonWidth As Integer = CInt((tastieraWidth - GetWidth(0.07)) / 10) ' 10 tasti per riga max, usa tastieraWidth originale invece del panel corrente
         Dim buttonHeight As Integer = CInt((pnlTastiera.Height - 60) / 4) ' 4 righe con più spazio per la nuova altezza
         Dim spacing As Integer = 8 ' Spacing aumentato per la nuova altezza
         Dim startY As Integer = 15 ' Inizia molto più in alto per bilanciare meglio la tastiera

                If isNumericMode Then
            ' Layout numerico su 4 righe con tasti ABC e DEL
            ' Allarga leggermente il pannello per dare respiro al tastierino numerico
            Dim numericPanelWidth As Integer = CInt(tastieraWidth * 0.42) ' 42% della larghezza originale per dare respiro ai tasti
            Dim numericButtonWidth As Integer = CInt(buttonWidth * 1.6) ' 60% più larghi per contenere perfettamente ABC e DEL
            Dim numericSpacing As Integer = CInt(spacing * 0.3) ' Spacing mantenuto per tasti compatti
            
            ' Riga 1: 1, 2, 3
            Dim riga1Num As String() = {"1", "2", "3"}
            Dim startX1Num As Integer = (numericPanelWidth - (riga1Num.Length * numericButtonWidth + (riga1Num.Length - 1) * numericSpacing)) \ 2
            
            For i As Integer = 0 To riga1Num.Length - 1
                Dim btn As New Button
                With btn
                    .Text = riga1Num(i)
                    .Size = New Size(numericButtonWidth, buttonHeight)
                    .Location = New Point(startX1Num + i * (numericButtonWidth + numericSpacing), startY)
                    .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                    .ForeColor = Color.Black ' Testo nero per tutti i tasti
                    .Font = New Font("Arial", 12, FontStyle.Bold)
                    .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                    .FlatStyle = FlatStyle.Flat
                    .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                    .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                End With
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                pnlTastiera.Controls.Add(btn)
            Next
            
            ' Riga 2: 4, 5, 6
            Dim riga2Num As String() = {"4", "5", "6"}
            Dim startX2Num As Integer = (numericPanelWidth - (riga2Num.Length * numericButtonWidth + (riga2Num.Length - 1) * numericSpacing)) \ 2
            
            For i As Integer = 0 To riga2Num.Length - 1
                Dim btn As New Button
                With btn
                    .Text = riga2Num(i)
                    .Size = New Size(numericButtonWidth, buttonHeight)
                    .Location = New Point(startX2Num + i * (numericButtonWidth + numericSpacing), startY + buttonHeight + spacing)
                    .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                    .ForeColor = Color.Black ' Testo nero per tutti i tasti
                    .Font = New Font("Arial", 12, FontStyle.Bold)
                    .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                    .FlatStyle = FlatStyle.Flat
                    .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                    .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                End With
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                pnlTastiera.Controls.Add(btn)
            Next
            
            ' Riga 3: 7, 8, 9
            Dim riga3Num As String() = {"7", "8", "9"}
            Dim startX3Num As Integer = (numericPanelWidth - (riga3Num.Length * numericButtonWidth + (riga3Num.Length - 1) * numericSpacing)) \ 2
            
            For i As Integer = 0 To riga3Num.Length - 1
                Dim btn As New Button
                With btn
                    .Text = riga3Num(i)
                    .Size = New Size(numericButtonWidth, buttonHeight)
                    .Location = New Point(startX3Num + i * (numericButtonWidth + numericSpacing), startY + 2 * (buttonHeight + spacing))
                    .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                    .ForeColor = Color.Black ' Testo nero per tutti i tasti
                    .Font = New Font("Arial", 12, FontStyle.Bold)
                    .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                    .FlatStyle = FlatStyle.Flat
                    .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                    .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                End With
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                pnlTastiera.Controls.Add(btn)
            Next
            
                        ' Riga 4: 0, ABC, DEL
            Dim riga4Num As String() = {"0", "ABC", "DEL"}
            Dim startX4Num As Integer = (numericPanelWidth - (riga4Num.Length * numericButtonWidth + (riga4Num.Length - 1) * numericSpacing)) \ 2
            
            For i As Integer = 0 To riga4Num.Length - 1
                Dim btn As New Button
                With btn
                    .Text = riga4Num(i)
                    .Size = New Size(numericButtonWidth, buttonHeight)
                    .Location = New Point(startX4Num + i * (numericButtonWidth + numericSpacing), startY + 3 * (buttonHeight + spacing))
                    .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                    .ForeColor = Color.Black ' Testo nero per tutti i tasti
                    .Font = New Font("Arial", 12, FontStyle.Bold)
                    .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                    .FlatStyle = FlatStyle.Flat
                    .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                    .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                End With
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                pnlTastiera.Controls.Add(btn)
            Next
        Else
            ' Layout QWERTY esatto come nelle immagini
            
            ' Riga 1: q, w, e, r, t, y, u, i, o, p
            Dim riga1 As String() = {"q", "w", "e", "r", "t", "y", "u", "i", "o", "p"}
            Dim startX1 As Integer = (pnlTastiera.Width - (riga1.Length * buttonWidth + (riga1.Length - 1) * spacing)) \ 2
            
            For i As Integer = 0 To riga1.Length - 1
                Dim btn As New Button
                                 With btn
                     .Text = If(isShiftMode, riga1(i).ToUpper(), riga1(i))
                     .Size = New Size(buttonWidth, buttonHeight)
                     .Location = New Point(startX1 + i * (buttonWidth + spacing), startY)
                     .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                     .ForeColor = Color.Black ' Testo nero per tutti i tasti
                     .Font = New Font("Arial", 12, FontStyle.Bold)
                     .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                     .FlatStyle = FlatStyle.Flat
                     .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                     .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                 End With
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                pnlTastiera.Controls.Add(btn)
            Next

            ' Riga 2: a, s, d, f, g, h, j, k, l
            Dim riga2 As String() = {"a", "s", "d", "f", "g", "h", "j", "k", "l"}
            Dim startX2 As Integer = (pnlTastiera.Width - (riga2.Length * buttonWidth + (riga2.Length - 1) * spacing)) \ 2
            
            For i As Integer = 0 To riga2.Length - 1
                Dim btn As New Button
                                 With btn
                     .Text = If(isShiftMode, riga2(i).ToUpper(), riga2(i))
                     .Size = New Size(buttonWidth, buttonHeight)
                     .Location = New Point(startX2 + i * (buttonWidth + spacing), startY + buttonHeight + spacing)
                     .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                     .ForeColor = Color.Black ' Testo nero per tutti i tasti
                     .Font = New Font("Arial", 12, FontStyle.Bold)
                     .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                     .FlatStyle = FlatStyle.Flat
                     .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                     .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                 End With
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                pnlTastiera.Controls.Add(btn)
            Next

                                      ' Riga 3: SHIFT, z, x, c, v, b, n, m, DEL (con tasti speciali più larghi)
             Dim riga3 As String() = {"SHIFT", "z", "x", "c", "v", "b", "n", "m", "DEL"}
             
             ' Calcola la larghezza totale considerando i tasti speciali più larghi
             Dim specialKeyWidth As Integer = CInt(buttonWidth * 1.8) ' Riduco da 2.0 a 1.8 per dare più spazio a destra
             Dim totalWidth3 As Integer = specialKeyWidth + buttonWidth + spacing + buttonWidth + spacing + buttonWidth + spacing + buttonWidth + spacing + buttonWidth + spacing + buttonWidth + spacing + buttonWidth + spacing + specialKeyWidth
             Dim startX3 As Integer = (pnlTastiera.Width - totalWidth3) \ 2
             
             For i As Integer = 0 To riga3.Length - 1
                 Dim btn As New Button
                 With btn
                     ' Tasti speciali più larghi e con icone più visibili e perfettamente centrate
                     If riga3(i) = "SHIFT" OrElse riga3(i) = "DEL" Then
                         If riga3(i) = "SHIFT" Then
                             ' Carica l'immagine maius.gif per il tasto SHIFT
                             Try
                                 Dim shiftImage As Image = Image.FromFile("C:\rist_22\maius.gif")
                                 ' Mantiene le proporzioni dell'immagine
                                 Dim aspectRatio As Double = shiftImage.Width / shiftImage.Height
                                 Dim maxWidth As Integer = CInt(specialKeyWidth * 0.8)
                                 Dim maxHeight As Integer = CInt(buttonHeight * 0.8)
                                 
                                 Dim finalWidth, finalHeight As Integer
                                 If maxWidth / maxHeight > aspectRatio Then
                                     ' Altezza è il fattore limitante
                                     finalHeight = maxHeight
                                     finalWidth = CInt(maxHeight * aspectRatio)
                                 Else
                                     ' Larghezza è il fattore limitante
                                     finalWidth = maxWidth
                                     finalHeight = CInt(maxWidth / aspectRatio)
                                 End If
                                 
                                 Dim resizedImage As New Bitmap(shiftImage, finalWidth, finalHeight)
                                 .Image = resizedImage
                                 .ImageAlign = ContentAlignment.MiddleCenter
                                 .Text = "" ' Rimuove il testo/icona precedente
                                 .Tag = "SHIFT" ' Salva il tag per identificare il tasto
                                 .BackColor = Color.FromArgb(255, 248, 220) ' Stesso sfondo degli altri tasti
                             Catch ex As Exception
                                 .Text = "⬆" ' Fallback alla freccia quadrata se l'immagine non si carica
                                 .Tag = "SHIFT"
                                 .BackColor = Color.FromArgb(255, 248, 220) ' Stesso sfondo degli altri tasti
                             End Try
                         ElseIf riga3(i) = "DEL" Then
                             ' Carica l'immagine canc.gif per il tasto DEL
                             Try
                                 Dim delImage As Image = Image.FromFile("C:\rist_22\canc.gif")
                                 ' Ridimensiona l'immagine leggermente più piccola per portabilità
                                 Dim resizedImage As New Bitmap(delImage, CInt(specialKeyWidth * 0.8), CInt(buttonHeight * 0.8))
                                 .Image = resizedImage
                                 .ImageAlign = ContentAlignment.MiddleCenter
                                 .Text = "" ' Rimuove il testo DEL
                                 .Tag = "DEL" ' Salva il tag per identificare il tasto
                                 .BackColor = Color.FromArgb(255, 248, 220) ' Stesso sfondo degli altri tasti
                             Catch ex As Exception
                                 .Text = "DEL" ' Fallback se l'immagine non si carica
                                 .Tag = "DEL"
                                 .BackColor = Color.FromArgb(255, 248, 220) ' Stesso sfondo degli altri tasti
                             End Try
                         End If
                         .Size = New Size(specialKeyWidth, buttonHeight)
                         .Font = New Font("Arial", CInt(GetHeight(0.012)), FontStyle.Bold)
                         .ForeColor = Color.Black ' Testo nero per tutti i tasti
                         .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta orizzontale e verticale
                     Else
                         ' Tasti lettera con supporto per modalità shift - SEMPRE con testo per la scrittura
                         Dim lettera As String = riga3(i)
                         .Text = If(isShiftMode, lettera.ToUpper(), lettera)
                         .Tag = If(isShiftMode, lettera.ToUpper(), lettera) ' Tag per la scrittura
                         .Size = New Size(buttonWidth, buttonHeight)
                         .Font = New Font("Arial", 12, FontStyle.Bold)
                         .ForeColor = Color.Black ' Testo nero per tutti i tasti
                         .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                     End If
                     
                     ' Calcola la posizione X considerando le diverse larghezze
                     Dim currentX As Integer = startX3
                     For j As Integer = 0 To i - 1
                         If riga3(j) = "SHIFT" OrElse riga3(j) = "DEL" Then
                             currentX += specialKeyWidth + spacing
                         Else
                             currentX += buttonWidth + spacing
                         End If
                     Next
                     
                     .Location = New Point(currentX, startY + 2 * (buttonHeight + spacing))
                     .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                     .FlatStyle = FlatStyle.Flat
                     .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                     .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
                 End With
                 AddHandler btn.Click, AddressOf TastoTastiera_Click
                 pnlTastiera.Controls.Add(btn)
             Next

                          ' Riga 4: 123, spazio, vai (con altezza uniforme, spacing uniforme e centrata orizzontalmente)
             Dim lastRowY As Integer = startY + 3 * (buttonHeight + spacing) ' Spacing uniforme con le altre righe
             Dim lastRowSpacing As Integer = 8 ' Spacing uniforme con le altre righe
             
             ' Calcola la larghezza totale dell'ultima riga per centrarla
             Dim totalLastRowWidth As Integer = CInt(buttonWidth * 1.4) + lastRowSpacing + (buttonWidth * 5 + lastRowSpacing * 4) + lastRowSpacing + (buttonWidth * 2)
             Dim lastRowStartX As Integer = (pnlTastiera.Width - totalLastRowWidth) \ 2 ' Centra orizzontalmente
             
             Dim btn123 As New Button
             With btn123
                 .Text = "123"
                 .Size = New Size(CInt(buttonWidth * 1.4), buttonHeight) ' 40% più largo per mostrare completamente "123"
                 .Location = New Point(lastRowStartX, lastRowY)
                 .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                 .ForeColor = Color.Black ' Testo nero per tutti i tasti
                 .Font = New Font("Arial", 12, FontStyle.Bold)
                 .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                 .FlatStyle = FlatStyle.Flat
                 .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                 .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
             End With
             AddHandler btn123.Click, AddressOf ToggleModalitaTastiera
             pnlTastiera.Controls.Add(btn123)

             Dim btnSpazio As New Button
             With btnSpazio
                 .Text = "spazio"
                 .Size = New Size(buttonWidth * 5 + lastRowSpacing * 4, buttonHeight) ' Altezza uniforme con gli altri tasti
                 .Location = New Point(lastRowStartX + CInt(buttonWidth * 1.4) + lastRowSpacing, lastRowY)
                 .BackColor = Color.FromArgb(255, 248, 220) ' Beige dorato chiaro per i tasti
                 .ForeColor = Color.Black ' Testo nero per tutti i tasti
                 .Font = New Font("Arial", 12, FontStyle.Bold)
                 .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                 .FlatStyle = FlatStyle.Flat
                 .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                 .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
             End With
             AddHandler btnSpazio.Click, AddressOf TastoTastiera_Click
             pnlTastiera.Controls.Add(btnSpazio)

             Dim btnVai As New Button
             With btnVai
                 ' Carica l'immagine enter.gif per il tasto vai
                 Try
                     Dim vaiImage As Image = Image.FromFile("C:\rist_22\enter.gif")
                     ' Ridimensiona l'immagine al massimo dentro i limiti del tasto
                     Dim resizedImage As New Bitmap(vaiImage, CInt(buttonWidth * 1.8), CInt(buttonHeight * 0.9))
                     .Image = resizedImage
                     .ImageAlign = ContentAlignment.MiddleCenter
                     .Text = "" ' Rimuove il testo vai
                     .Tag = "vai" ' Salva il tag per identificare il tasto
                     .BackColor = Color.FromArgb(255, 248, 220) ' Stesso sfondo degli altri tasti
                 Catch ex As Exception
                     .Text = "vai" ' Fallback se l'immagine non si carica
                     .Tag = "vai"
                     .BackColor = Color.FromArgb(255, 248, 220) ' Stesso sfondo degli altri tasti
                 End Try
                 .Size = New Size(buttonWidth * 2, buttonHeight) ' Altezza uniforme con gli altri tasti
                 .Location = New Point(lastRowStartX + CInt(buttonWidth * 1.4) + lastRowSpacing + buttonWidth * 5 + lastRowSpacing * 4 + lastRowSpacing, lastRowY)
                 .ForeColor = Color.Black ' Testo nero per tutti i tasti
                 .Font = New Font("Arial", 12, FontStyle.Bold)
                 .TextAlign = ContentAlignment.MiddleCenter ' Centratura perfetta per tutti i tasti
                 .FlatStyle = FlatStyle.Flat
                 .FlatAppearance.BorderSize = 2 ' Bordo più spesso per effetto 3D
                 .FlatAppearance.BorderColor = Color.FromArgb(180, 150, 110) ' Bordo più scuro per effetto 3D
             End With
             AddHandler btnVai.Click, AddressOf TastoTastiera_Click
             pnlTastiera.Controls.Add(btnVai)
        End If
    End Sub

    Private Sub ToggleModalitaTastiera()
        isNumericMode = Not isNumericMode
        CreaTastiTastiera()
    End Sub

         Private Sub TastoTastiera_Click(sender As Object, e As EventArgs)
         Dim btn As Button = DirectCast(sender, Button)
         Dim tasto As String = If(btn.Tag?.ToString(), btn.Text) ' Usa il Tag se disponibile, altrimenti il Text
         
         ' Trova il controllo attivo (solo i TextBox specifici)
         Dim controlloAttivo As Control = TrovaControlloAttivo()
         
         If controlloAttivo Is Nothing Then Return
         
         Select Case tasto
             Case "spazio"
                 If TypeOf controlloAttivo Is TextBox Then
                     Dim txt As TextBox = DirectCast(controlloAttivo, TextBox)
                     Dim currentPos As Integer = txt.SelectionStart
                     txt.Text = txt.Text.Insert(currentPos, " ")
                     txt.SelectionStart = currentPos + 1
                     txt.Focus()
                 End If
                 
             Case "←"
                 If TypeOf controlloAttivo Is TextBox Then
                     Dim txt As TextBox = DirectCast(controlloAttivo, TextBox)
                     If txt.SelectionStart > 0 Then
                         Dim currentPos As Integer = txt.SelectionStart
                         txt.Text = txt.Text.Remove(currentPos - 1, 1)
                         txt.SelectionStart = currentPos - 1
                         txt.Focus()
                     End If
                 End If
                 
             Case "vai"
                 ' Sposta il focus al controllo successivo
                 SpostaFocusAvanti()
                 Return ' Esci subito per non ripristinare il focus
                 
             Case "SHIFT"
                 ' Toggle modalità shift
                 isShiftMode = Not isShiftMode
                 CreaTastiTastiera()
                 Return
                 
             Case "ABC"
                 ' Torna alla modalità QWERTY dal tastierino numerico
                 isNumericMode = False
                 CreaTastiTastiera()
                 Return
                 
             Case "DEL"
                 ' Backspace per il tastierino numerico
                 If TypeOf controlloAttivo Is TextBox Then
                     Dim txt As TextBox = DirectCast(controlloAttivo, TextBox)
                     If txt.SelectionStart > 0 Then
                         Dim currentPos As Integer = txt.SelectionStart
                         txt.Text = txt.Text.Remove(currentPos - 1, 1)
                         txt.SelectionStart = currentPos - 1
                         txt.Focus()
                     End If
                 End If
                 
             Case Else
                 ' Tasto normale (lettere o numeri)
                 If TypeOf controlloAttivo Is TextBox Then
                     Dim txt As TextBox = DirectCast(controlloAttivo, TextBox)
                     Dim currentPos As Integer = txt.SelectionStart
                     txt.Text = txt.Text.Insert(currentPos, tasto)
                     txt.SelectionStart = currentPos + 1
                     txt.Focus()
                 End If
         End Select
         
         ' Ripristina il focus sul controllo attivo dopo ogni operazione (tranne "vai")
         If controlloAttivo IsNot Nothing Then
             controlloAttivo.Focus()
         End If
     End Sub

    Private Sub MostraTastiera()
        If pnlTastiera IsNot Nothing Then
            ' Aggiorna posizione per il nuovo layout
            tastieraX = (Me.Width - tastieraWidth) \ 2
            tastieraY = Me.Height - tastieraHeight - GetHeight(0.08) ' Mantiene 8% dell'altezza schermo dal basso per distanza estetica
            pnlTastiera.Location = New Point(tastieraX, tastieraY)
            
            ' Mostra la tastiera
            pnlTastiera.Visible = True
            pnlTastiera.BringToFront()
            isTastieraVisible = True
        End If
    End Sub

    Private Sub NascondiTastiera()
        If pnlTastiera IsNot Nothing Then
            pnlTastiera.Visible = False
            isTastieraVisible = False
        End If
    End Sub

         Private Sub BtnTastiera_Click(sender As Object, e As EventArgs)
         If isTastieraVisible Then
             NascondiTastiera()
         Else
             MostraTastiera()
         End If
         
         ' Forza il focus sul primo controllo
         ForceFocusOnFirstControl()
     End Sub

     ' Metodo per spostare il focus al TextBox successivo
     Private Sub SpostaFocusAvanti()
         ' Usa l'ultimo controllo attivo se nessuno ha il focus
         Dim controlloCorrente As TextBox = ultimoControlloAttivo
         
                 ' Determina quale controllo ha il focus per il debug
        Dim controlloAttuale As String = "Nessuno"
        
        If controlloCorrente Is txtNome Then
            controlloAttuale = "Nome"
        ElseIf controlloCorrente Is txtTelefono Then
            controlloAttuale = "Telefono"
        ElseIf controlloCorrente Is txtOra Then
            controlloAttuale = "Ora"
        ElseIf controlloCorrente Is txtTavolo Then
            controlloAttuale = "Tavolo"
        ElseIf controlloCorrente Is txtNote Then
            controlloAttuale = "Note"
        End If
         
         ' Sposta al controllo successivo
         If controlloCorrente Is txtNome Then
             txtTelefono.Focus()
             txtTelefono.SelectAll()
             ultimoControlloAttivo = txtTelefono
         ElseIf controlloCorrente Is txtTelefono Then
             txtOra.Focus()
             txtOra.SelectAll()
             ultimoControlloAttivo = txtOra
         ElseIf controlloCorrente Is txtOra Then
             txtTavolo.Focus()
             txtTavolo.SelectAll()
             ultimoControlloAttivo = txtTavolo
         ElseIf controlloCorrente Is txtTavolo Then
             txtNote.Focus()
             txtNote.SelectAll()
             ultimoControlloAttivo = txtNote
         ElseIf controlloCorrente Is txtNote Then
             txtNome.Focus()
             txtNome.SelectAll()
             ultimoControlloAttivo = txtNome
         Else
             txtNome.Focus()
             txtNome.SelectAll()
             ultimoControlloAttivo = txtNome
         End If
         
         ' Forza l'aggiornamento
         Application.DoEvents()
     End Sub



    Private Sub Salva_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtNome.Text) Then
            MessageBox.Show("Inserisci il nome del cliente")
            txtNome.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtOra.Text) Then
            MessageBox.Show("Inserisci l'ora della prenotazione")
            txtOra.Focus()
            Return
        End If

        Try
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                conn.Open()

                If prenotazioneId = -1 Then
                    ' Inserimento nuovo
                    Dim query As String = "INSERT INTO prenotazioni ([nome_cliente], [telefono], [data_prenotazione], [ora_prenotazione], [numero_persone], [numero_tavolo], [note], [stato]) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
                    Using cmd As New OleDbCommand(query, conn)
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim())
                        cmd.Parameters.AddWithValue("@data", dtpData.Value.Date)
                        cmd.Parameters.AddWithValue("@ora", txtOra.Text.Trim())
                        cmd.Parameters.AddWithValue("@persone", numPersone.Value)
                        cmd.Parameters.AddWithValue("@tavolo", txtTavolo.Text.Trim())
                        cmd.Parameters.AddWithValue("@note", txtNote.Text.Trim())
                        cmd.Parameters.AddWithValue("@stato", cboStato.Text)
                        cmd.ExecuteNonQuery()
                    End Using
                Else
                    ' Modifica esistente
                    Dim query As String = "UPDATE prenotazioni SET [nome_cliente]=?, [telefono]=?, [data_prenotazione]=?, [ora_prenotazione]=?, [numero_persone]=?, [numero_tavolo]=?, [note]=?, [stato]=? WHERE [id]=?"
                    Using cmd As New OleDbCommand(query, conn)
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim())
                        cmd.Parameters.AddWithValue("@data", dtpData.Value.Date)
                        cmd.Parameters.AddWithValue("@ora", txtOra.Text.Trim())
                        cmd.Parameters.AddWithValue("@persone", numPersone.Value)
                        cmd.Parameters.AddWithValue("@tavolo", txtTavolo.Text.Trim())
                        cmd.Parameters.AddWithValue("@note", txtNote.Text.Trim())
                        cmd.Parameters.AddWithValue("@stato", cboStato.Text)
                        cmd.Parameters.AddWithValue("@id", prenotazioneId)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Errore nel salvataggio: " & ex.Message)
        End Try
    End Sub

    Private Sub Annulla_Click(sender As Object, e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub CaricaDati(id As Integer)
        Try
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                conn.Open()

                Dim query As String = "SELECT [nome_cliente], [telefono], [data_prenotazione], [ora_prenotazione], [numero_persone], [numero_tavolo], [note], [stato] FROM prenotazioni WHERE [id]=?"
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtNome.Text = reader("nome_cliente").ToString()
                            txtTelefono.Text = reader("telefono").ToString()
                            dtpData.Value = Convert.ToDateTime(reader("data_prenotazione"))
                            txtOra.Text = reader("ora_prenotazione").ToString()
                            numPersone.Value = Convert.ToInt32(reader("numero_persone"))
                            txtTavolo.Text = reader("numero_tavolo").ToString()
                            txtNote.Text = reader("note").ToString()
                            
                            Dim stato As String = reader("stato").ToString()
                            Dim index As Integer = cboStato.Items.IndexOf(stato)
                            If index >= 0 Then
                                cboStato.SelectedIndex = index
                            End If
        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Errore nel caricamento dei dati: " & ex.Message)
        End Try
    End Sub

     Private Sub TextBox_GotFocus(sender As Object, e As EventArgs)
         ' Quando un TextBox ottiene il focus, salvalo come ultimo controllo attivo
         If TypeOf sender Is TextBox Then
             Dim txt As TextBox = DirectCast(sender, TextBox)
             ultimoControlloAttivo = txt
             txt.Focus()
         End If
     End Sub

    ' Metodo per forzare il focus sul primo controllo disponibile
    Public Sub ForceFocusOnFirstControl()
        If txtNome IsNot Nothing AndAlso txtNome.Visible AndAlso txtNome.Enabled Then
            txtNome.Focus()
            Application.DoEvents()
        End If
    End Sub

    ' Metodo per verificare quale controllo ha il focus
    Public Function GetFocusedControl() As Control
        Return Me.ActiveControl
    End Function

     ' Metodo per trovare il controllo attivo tra i TextBox specifici
     Private Function TrovaControlloAttivo() As Control
         ' Prima controlla se un TextBox ha il focus
         If txtNome.Focused Then Return txtNome
         If txtTelefono.Focused Then Return txtTelefono
         If txtOra.Focused Then Return txtOra
         If txtTavolo.Focused Then Return txtTavolo
         If txtNote.Focused Then Return txtNote
         
         ' Se nessuno ha il focus, usa l'ultimo controllo attivo salvato
         If ultimoControlloAttivo IsNot Nothing Then
             Return ultimoControlloAttivo
         End If
         
         ' Fallback: ritorna il primo TextBox disponibile
         Return txtNome
     End Function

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
End Class 