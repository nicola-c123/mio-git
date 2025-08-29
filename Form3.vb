Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.OleDb

Public Class Form3
    Inherits Form
    Private Const NUM_BOTTONI As Integer = 50
    Private Const NUM_COLONNE As Integer = 10
    Private Const NUM_RIGHE As Integer = 5
    Private bottoni As New List(Of Button)()
    Private Shadows parentForm As Form1
    Private rightPanelRef As Panel ' riferimento al blocco destro
    Private txtNuovo As TextBox
    
    ' Tastiera virtuale


    ' ===== FUNZIONI PER PORTABILITÀ BASATA SU PERCENTUALI =====

    ''' <summary>
    ''' Calcola le dimensioni del form quando è massimizzato
    ''' </summary>
    Private Shared Function GetFormMaximizedSize() As Size
        Return Screen.PrimaryScreen.WorkingArea.Size
    End Function

    ''' <summary>
    ''' Calcola una posizione X come percentuale della larghezza del form massimizzato
    ''' </summary>
    Private Shared Function GetXPosition(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Width * percentage)
    End Function

    ''' <summary>
    ''' Calcola una posizione Y come percentuale dell'altezza del form massimizzato
    ''' </summary>
    Private Shared Function GetYPosition(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Height * percentage)
    End Function

    ''' <summary>
    ''' Calcola una larghezza come percentuale della larghezza del form massimizzato
    ''' </summary>
    Private Shared Function GetWidth(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Width * percentage)
    End Function

    ''' <summary>
    ''' Calcola un'altezza come percentuale dell'altezza del form massimizzato
    ''' </summary>
    Private Shared Function GetHeight(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Height * percentage)
    End Function

    ''' <summary>
    ''' Calcola una spaziatura come percentuale della dimensione minore del form massimizzato
    ''' </summary>
    Private Shared Function GetSpacing(percentage As Double) As Integer
        Dim maxSize = GetFormMaximizedSize()
        Return CInt(Math.Min(maxSize.Width, maxSize.Height) * percentage)
    End Function

    Public Sub New(parent As Form1)
        Me.parentForm = parent
        Me.Text = "La mappa del locale"
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.Manual
        Me.Top = parent.Top
        Me.Left = parent.Left
        Me.Height = CInt(parent.Height * 0.95) ' Altezza al 95% di Form1
        'Dim sepV2X As Integer = parent.Controls("sepV2").Left
        Me.Width = parent.SepV2Left
        Me.BackColor = Color.FromArgb(255, 210, 140)

        ' Abilita il doppio buffering per eliminare le macchie scure
        Me.SetStyle(ControlStyles.DoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)

        CreaHeader()
        CreaBottoni()
        CaricaNumeriTavoli()
        CreaOkButton()

        ' Allineamento preciso della TextBox rispetto al bordo destro del secondo blocco di tasti
        If rightPanelRef IsNot Nothing Then
            Dim distanzaDestra As Integer = Me.ClientSize.Width - (rightPanelRef.Left + rightPanelRef.Width)
            txtNuovo.Left = Me.ClientSize.Width - distanzaDestra - txtNuovo.Width
        End If
        
        ' Applica subito il posizionamento proporzionale
        AggiornaControlliPortabili()
    End Sub

    Private Sub CreaHeader()
        ' Tastierino
        Dim tastierinoLabels As String(,) = {
            {"A", "E", "7", "8", "9"},
            {"B", "F", "4", "5", "6"},
            {"C", "G", "1", "2", "3"},
            {"D", "H", "0", "Canc", ""}
        }
        Dim btnW As Integer = GetWidth(0.031), btnH As Integer = GetHeight(0.056), margin As Integer = GetWidth(0.001) ' 60/1920=0.031, 60/1080=0.056, 2/1920=0.001
        Dim startX As Integer = (Me.ClientSize.Width - GetWidth(0.401)) \ 2 - GetWidth(0.008), startY As Integer = GetHeight(0.028) ' 770/1920=0.401, 15/1920=0.008, 30/1080=0.028
        For r = 0 To tastierinoLabels.GetLength(0) - 1
            For c = 0 To tastierinoLabels.GetLength(1) - 1
                If tastierinoLabels(r, c) = "" Then Continue For
                Dim isNumeroOCanc As Boolean = Char.IsDigit(tastierinoLabels(r, c), 0) Or tastierinoLabels(r, c) = "Canc"
                Dim btnWidth As Integer = btnW
                If tastierinoLabels(r, c) = "Canc" Then
                    btnWidth = btnW * 2 + margin ' Largo il doppio, includendo la spaziatura
                End If
                Dim btn As New Button With {
                    .Text = tastierinoLabels(r, c),
                    .Width = btnWidth,
                    .Height = btnH,
                    .Left = startX + c * (btnW + margin),
                    .Top = startY + r * (btnH + margin),
                    .BackColor = If(isNumeroOCanc, Color.Orange, Color.FromArgb(255, 230, 200)),
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Arial", GetSpacing(0.013), FontStyle.Bold)
                }
                btn.FlatAppearance.BorderSize = 1
                btn.TabStop = False

                ' Aggiungi evento Click per tutti i tasti tranne Canc
                If btn.Text <> "Canc" Then
                    AddHandler btn.Click, AddressOf TastierinoButton_Click
                Else
                    AddHandler btn.Click, AddressOf CancButton_Click
                End If

                Me.Controls.Add(btn)
            Next
        Next

        ' Calcolo il bordo destro del tastierino
        Dim tastierinoWidth As Integer = 5 * btnW + 4 * margin
        Dim tastierinoRight As Integer = startX + tastierinoWidth

        ' Calcolo la posizione di riferimento a destra PRIMA di usarla
        Dim rightX As Integer = If(rightPanelRef IsNot Nothing, rightPanelRef.Left + rightPanelRef.Width, Me.ClientSize.Width - 20)

        ' ===== BOTTONE GESTIONE PRENOTAZIONI - PORTABILITÀ BASATA SU PERCENTUALI =====
        Dim btnPrenWidth As Integer = GetWidth(0.18)  ' 18% della larghezza del form (RIDOTTO da 25% a 18%)
        Dim btnPrenHeight As Integer = GetHeight(0.06) ' 6% dell'altezza del form
        ' Calcolo la posizione per allineare il bordo destro con la textbox del valore
        Dim btnPrenLeft As Integer = rightX - btnPrenWidth - GetSpacing(0.01) ' Allineato a destra con la textbox
        Dim btnPren As New Button With {
            .Text = "GESTIONE PRENOTAZIONI",
            .Width = btnPrenWidth,
            .Height = btnPrenHeight,
            .Left = btnPrenLeft,
            .Top = startY + btnH,
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Arial", GetSpacing(0.01), FontStyle.Bold) ' Font adattabile
        }
        btnPren.FlatAppearance.BorderColor = Color.Black
        btnPren.FlatAppearance.BorderSize = 2
        AddHandler btnPren.Paint, AddressOf DrawWhiteTopLeftBorder
        AddHandler btnPren.Click, AddressOf GestionePrenotazioni_Click
        Me.Controls.Add(btnPren)
        ' Rimuovo i pannelli di bordo che causano il "riverbero" visivo
        ' Il bottone ha già FlatAppearance.BorderSize = 2 che fornisce l'effetto 3D necessario

        ' ===== LABEL E TEXTBOX NUOVO TAVOLO - PORTABILITÀ BASATA SU PERCENTUALI =====
        ' rightX è già dichiarata sopra, la riuso
        
        ' Prima creo la textbox per calcolare la sua posizione
        txtNuovo = New TextBox With {
            .Width = GetWidth(0.032),  ' 3.2% della larghezza del form (RIDOTTO al 40% di 8% = 3.2%)
            .Height = GetHeight(0.035), ' 3.5% dell'altezza del form
            .Font = New Font("Consolas", GetSpacing(0.012), FontStyle.Bold), ' Font adattabile
            .BackColor = Color.FromArgb(255, 240, 220),
            .BorderStyle = BorderStyle.Fixed3D,
            .TextAlign = HorizontalAlignment.Right
        }
        
        ' Posiziono la textbox a destra
        Dim cancTop As Integer = startY + 3 * (btnH + margin)
        Dim cancBottom As Integer = cancTop + btnH
        txtNuovo.Top = cancBottom - txtNuovo.Height
        txtNuovo.Left = rightX - txtNuovo.Width - GetSpacing(0.01) ' Posizionata a destra con spaziatura
        Me.Controls.Add(txtNuovo)
        
        ' Ora creo la label posizionandola a sinistra della textbox
        Dim lblNuovo As New Label With {
            .Text = "NUOVO TAVOLO",
            .ForeColor = Color.Black,
            .Font = New Font("Consolas", GetSpacing(0.012), FontStyle.Bold), ' Font adattabile
            .BackColor = Color.Transparent,
            .TextAlign = ContentAlignment.MiddleRight, ' Allineamento a destra
            .AutoSize = False,
            .Size = New Size(GetWidth(0.12), GetHeight(0.035)) ' 12% larghezza, 3.5% altezza
        }
        lblNuovo.Top = cancBottom - lblNuovo.Height
        lblNuovo.Left = txtNuovo.Left - lblNuovo.Width - GetSpacing(0.02) ' AUMENTATA spaziatura per evitare sovrapposizioni
        Me.Controls.Add(lblNuovo)

        ' Rimuovo i pannelli di bordo 3D che causano il "riverbero" visivo
        ' La textbox ha già BorderStyle.Fixed3D che fornisce l'effetto 3D necessario
    End Sub

    Private Sub CreaBottoni()
        ' Calcolo la base del tastierino numerico
        Dim tastierinoRighe As Integer = 4
        Dim tastierinoBtnH As Integer = GetHeight(0.051) ' 55/1080=0.051
        Dim tastierinoMargin As Integer = GetWidth(0.002) ' 4/1920=0.002
        Dim tastierinoStartY As Integer = GetHeight(0.028) ' 30/1080=0.028
        Dim baseTastierino As Integer = tastierinoStartY + tastierinoRighe * (tastierinoBtnH + tastierinoMargin)
        ' Posiziono i 40 tasti a 100 pixel sotto il tastierino
        Dim paddingTop As Integer = baseTastierino + GetHeight(0.093) ' 100/1080=0.093
        Dim padding As Integer = GetHeight(0.017) ' 18/1080=0.017
        Dim btnSize As Integer = GetHeight(0.051) ' 55/1080=0.051
        Dim btnWidth As Integer = GetWidth(0.042) ' 80px
        Dim btnHeight As Integer = GetHeight(0.046) ' 50px
        Dim spacing As Integer = GetWidth(0.008) ' 15/1920=0.008
        Dim bloccoColonne As Integer = 5
        Dim bloccoGap As Integer = GetWidth(0.026) ' 50/1920=0.026
        Dim bloccoWidth As Integer = btnWidth * bloccoColonne + spacing * (bloccoColonne - 1)
        Dim blocchiTotaliWidth As Integer = bloccoWidth * 2 + bloccoGap
        Dim startX As Integer = (Me.ClientSize.Width - blocchiTotaliWidth) \ 2
        Dim startY As Integer = paddingTop
        Dim btnsLeft As New List(Of Button)()
        Dim btnsRight As New List(Of Button)()
        For r = 0 To 5 ' 6 righe (60 bottoni / 10 colonne)
            For c = 0 To 9 ' 10 colonne
                Dim idx = r * 10 + c ' 10 colonne
                If idx >= NUM_BOTTONI + 10 Then Exit For ' Aumentato di 10 per la nuova riga
                Dim xPos As Integer
                If c < 5 Then
                    xPos = startX + c * (btnWidth + spacing)
                Else
                    xPos = startX + bloccoWidth + bloccoGap + (c - 5) * (btnWidth + spacing)
                End If
                Dim btn As New Button With {
                    .Width = btnWidth,
                    .Height = btnHeight,
                    .Left = xPos,
                    .Top = startY + r * (btnHeight + spacing),
                    .BackColor = If(r Mod 2 = 0, Color.White, Color.FromArgb(255, 235, 180)),
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Arial", GetSpacing(0.011), FontStyle.Bold)
                }
                btn.FlatAppearance.BorderSize = 1
                btn.TabStop = False
                Me.Controls.Add(btn)
                bottoni.Add(btn)
                If c < 5 Then
                    btnsLeft.Add(btn)
                Else
                    btnsRight.Add(btn)
                End If

                ' Aggiungi evento Click per aggiornare il tavolo in Form1
                AddHandler btn.Click, AddressOf TavoloButton_Click
            Next
        Next
        ' Crea i due riquadri
        If btnsLeft.Count = 30 AndAlso btnsRight.Count = 30 Then
            Dim pad As Integer = GetWidth(0.008) ' 15/1920=0.008
            Dim leftPanel As New SunkenPanel With {
                .Left = btnsLeft(0).Left - pad,
                .Top = btnsLeft(0).Top - pad,
                .Width = btnsLeft(4).Right - btnsLeft(0).Left + pad * 2,
                .Height = btnsLeft(25).Bottom - btnsLeft(0).Top + pad * 2, ' Modificato per includere la sesta riga
                .BackColor = Color.FromArgb(255, 230, 200),
                .BorderStyle = BorderStyle.None
            }
            leftPanel.BringToFront()
            Me.Controls.Add(leftPanel)
            leftPanel.SendToBack()
            Dim rightPanel As New SunkenPanel With {
                .Left = btnsRight(0).Left - pad,
                .Top = btnsRight(0).Top - pad,
                .Width = btnsRight(4).Right - btnsRight(0).Left + pad * 2,
                .Height = btnsRight(25).Bottom - btnsRight(0).Top + pad * 2, ' Modificato per includere la sesta riga
                .BackColor = Color.FromArgb(255, 230, 200),
                .BorderStyle = BorderStyle.None
            }
            rightPanel.BringToFront()
            Me.Controls.Add(rightPanel)
            rightPanel.SendToBack()
            rightPanelRef = rightPanel ' salvo riferimento
        End If
    End Sub

    Private Sub CreaOkButton()
        Dim btnOk As New Button With {
            .Text = "OK",
            .Width = GetWidth(0.104), ' 200/1920=0.104
            .Height = GetHeight(0.046), ' 50/1080=0.046
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Arial", GetSpacing(0.01), FontStyle.Bold) ' Font adattabile
        }
        btnOk.FlatAppearance.BorderColor = Color.Black
        btnOk.FlatAppearance.BorderSize = 2
        Dim margin As Integer = GetWidth(0.005) ' 10/1920=0.005
        Dim rightX As Integer = If(rightPanelRef IsNot Nothing, rightPanelRef.Left + rightPanelRef.Width, Me.ClientSize.Width - GetWidth(0.010)) ' 20/1920=0.010
        btnOk.Left = rightX + margin - btnOk.Width - GetWidth(0.010) ' 20px più a sinistra
        btnOk.Top = Me.ClientSize.Height - btnOk.Height - GetHeight(0.019) - GetHeight(0.028) ' 20/1080=0.019, 30/1080=0.028
        AddHandler btnOk.Click, Sub() Me.Close()
        AddHandler btnOk.Paint, AddressOf DrawWhiteTopLeftBorder
        Me.Controls.Add(btnOk)
        ' Rimuovo i pannelli di bordo che causano il "riverbero" visivo
        ' Il bottone ha già FlatAppearance.BorderSize = 2 che fornisce l'effetto 3D necessario
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        ' Rimuovo la riduzione dell'altezza che nascondeva il bottone
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        ' Me.Height = Me.Height - 40 ' RIMOSSO
    End Sub

    ' ===== EVENTO RESIZE PER PORTABILITÀ =====
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AggiornaControlliPortabili()
    End Sub

    ''' <summary>
    ''' Aggiorna le dimensioni e posizioni dei controlli per mantenere la portabilità
    ''' </summary>
    Private Sub AggiornaControlliPortabili()
        ' Calcolo la posizione di riferimento a destra
        Dim rightX As Integer = If(rightPanelRef IsNot Nothing, rightPanelRef.Left + rightPanelRef.Width, Me.ClientSize.Width - 20)
        
        ' Trova e aggiorna il bottone Gestione Prenotazioni
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Button AndAlso ctrl.Text = "GESTIONE PRENOTAZIONI" Then
                ctrl.Width = GetWidth(0.18)  ' 18% della larghezza del form (RIDOTTO)
                ctrl.Height = GetHeight(0.06) ' 6% dell'altezza del form
                ctrl.Font = New Font("Arial", GetSpacing(0.01), FontStyle.Bold) ' Font adattabile
                ' Allinea il bordo destro con la textbox del valore
                ctrl.Left = rightX - ctrl.Width - GetSpacing(0.01)
                Exit For
            End If
        Next

        ' Trova e aggiorna la textbox del nuovo tavolo (prima per calcolare la posizione)
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox AndAlso ctrl.BackColor = Color.FromArgb(255, 240, 220) Then
                ctrl.Width = GetWidth(0.032)  ' 3.2% della larghezza del form (RIDOTTO al 40%)
                ctrl.Height = GetHeight(0.035) ' 3.5% dell'altezza del form
                ctrl.Font = New Font("Consolas", GetSpacing(0.012), FontStyle.Bold) ' Font adattabile
                ' Posiziona a destra
                ctrl.Left = rightX - ctrl.Width - GetSpacing(0.01)
                Exit For
            End If
        Next

        ' Trova e aggiorna la label NUOVO TAVOLO
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label AndAlso ctrl.Text = "NUOVO TAVOLO" Then
                ctrl.Size = New Size(GetWidth(0.12), GetHeight(0.035)) ' 12% larghezza, 3.5% altezza
                ctrl.Font = New Font("Consolas", GetSpacing(0.012), FontStyle.Bold) ' Font adattabile
                ' Trova la textbox per posizionare la label a sinistra
                For Each txtCtrl As Control In Me.Controls
                    If TypeOf txtCtrl Is TextBox AndAlso txtCtrl.BackColor = Color.FromArgb(255, 240, 220) Then
                        ctrl.Left = txtCtrl.Left - ctrl.Width - GetSpacing(0.02) ' AUMENTATA spaziatura per evitare sovrapposizioni
                        Exit For
                    End If
                Next
                Exit For
            End If
        Next
    End Sub

    Private Sub InitializeComponent()

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using pen As New Pen(Color.Black, 2)
            e.Graphics.DrawRectangle(pen, 0, 0, Me.ClientSize.Width - 1, Me.ClientSize.Height - 1)
        End Using
    End Sub

    ' Classe custom per pannello incavato
    Private Class SunkenPanel
        Inherits Panel
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            ControlPaint.DrawBorder3D(e.Graphics, 0, 0, Me.Width - 1, Me.Height - 1, Border3DStyle.Sunken)
        End Sub
    End Class

    ' Stile 3D copiato da Form1
    Private Sub ButtonMenuStyle_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Using shadowBrush As New SolidBrush(Color.FromArgb(110, 0, 0, 0))
            g.FillRectangle(shadowBrush, New Rectangle(5, 5, btn.Width - 5, btn.Height - 5))
        End Using
        Using lightPen As New Pen(Color.White, 5)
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
            g.DrawString(btn.Text, btn.Font, textBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5), stringFormat)
        End Using
    End Sub
    Private Sub ButtonMenuStyle_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(4, 4, 2, 2)
        btn.Invalidate()
    End Sub
    Private Sub ButtonMenuStyle_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(0, 0, 5, 5)
        btn.Invalidate()
    End Sub

    ' Disegna bordo bianco sopra e a sinistra
    Private Sub DrawWhiteTopLeftBorder(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Using pen As New Pen(Color.White, 2)
            e.Graphics.DrawLine(pen, 0, 0, btn.Width - 1, 0) ' sopra
            e.Graphics.DrawLine(pen, 0, 0, 0, btn.Height - 1) ' sinistra
        End Using
    End Sub

    ' Evento per i bottoni del tastierino numerico
    Private Sub TastierinoButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim numero As String = btn.Text

        ' Inserisci direttamente nella txtNuovo dichiarata a livello di classe
        If txtNuovo IsNot Nothing Then
            ' Se è la prima digitazione (txtNuovo è vuota), cancella la label in Form1
            If txtNuovo.Text.Length = 0 Then
                ' Trova e cancella la label del numero tavolo in Form1
                For Each ctrl As Control In parentForm.Controls
                    If TypeOf ctrl Is Label Then
                        Dim lbl As Label = DirectCast(ctrl, Label)
                        If lbl.BorderStyle = BorderStyle.Fixed3D Then
                            lbl.Text = ""
                            Exit For
                        End If
                    End If
                Next
            End If
            txtNuovo.Text &= numero
        End If

        ' Trova la label del numero tavolo in Form1
        For Each ctrl As Control In parentForm.Controls
            If TypeOf ctrl Is Label Then
                Dim lbl As Label = DirectCast(ctrl, Label)
                If lbl.BorderStyle = BorderStyle.Fixed3D Then
                    lbl.Text &= numero
                    Exit For
                End If
            End If
        Next
    End Sub

    ' Evento per il tasto Canc
    Private Sub CancButton_Click(sender As Object, e As EventArgs)
        ' Trova la textbox NUOVO TAVOLO in Form3 usando il colore di sfondo invece della larghezza
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox AndAlso ctrl.BackColor = Color.FromArgb(255, 240, 220) Then
                DirectCast(ctrl, TextBox).Text = ""
                Exit For
            End If
        Next

        ' Trova la label del numero tavolo in Form1
        For Each ctrl As Control In parentForm.Controls
            If TypeOf ctrl Is Label Then
                Dim lbl As Label = DirectCast(ctrl, Label)
                If lbl.BorderStyle = BorderStyle.Fixed3D Then
                    lbl.Text = ""
                    Exit For
                End If
            End If
        Next
    End Sub

    Private Function RidimensionaImmagine(originalImage As Image, newWidth As Integer, newHeight As Integer) As Image
        Try
            Dim resizedImage As New Bitmap(newWidth, newHeight)
            Using g As Graphics = Graphics.FromImage(resizedImage)
                g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                g.DrawImage(originalImage, 0, 0, newWidth, newHeight)
            End Using
            Return resizedImage
        Catch ex As Exception
            Return originalImage
        End Try
    End Function

    Private Sub CaricaNumeriTavoli()
        Try
            ' Estrai i numeri dei tavoli dal database
            Dim numeriTavoli As New List(Of String)()
            Dim numeriConLettere As New List(Of String)()

            Using conn As OleDbConnection = Form1.GetConnection()
                If conn Is Nothing Then Return

                Dim query As String = "SELECT DISTINCT numero FROM tavoli ORDER BY numero"
                Using cmd As New OleDbCommand(query, conn)
                    conn.Open()
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim numero As String = reader("numero").ToString().Trim()
                            ' Verifica se contiene lettere
                            If numero.Any(Function(c) Char.IsLetter(c)) Then
                                numeriConLettere.Add(numero)
                            Else
                                numeriTavoli.Add(numero)
                            End If
                        End While
                    End Using
                End Using
            End Using

            ' Inizializza tutti i bottoni come vuoti senza immagine
            For i As Integer = 0 To Math.Min(bottoni.Count - 1, 59)
                bottoni(i).Text = ""
                bottoni(i).Image = Nothing
                bottoni(i).FlatStyle = FlatStyle.Flat
                bottoni(i).FlatAppearance.BorderSize = 1
            Next

            ' Assegna numeri da 1 a 50 nelle prime 5 righe nelle posizioni corrispondenti
            For Each numero As String In numeriTavoli
                Dim numeroInt As Integer
                If Integer.TryParse(numero, numeroInt) AndAlso numeroInt >= 1 AndAlso numeroInt <= 50 Then
                    ' Calcola posizione: riga = (numeroInt - 1) \ 10, colonna = (numeroInt - 1) Mod 10
                    Dim riga As Integer = (numeroInt - 1) \ 10
                    Dim colonna As Integer = (numeroInt - 1) Mod 10
                    Dim indice As Integer = riga * 10 + colonna

                    If indice < bottoni.Count Then
                        bottoni(indice).Text = numero
                        bottoni(indice).Image = Nothing
                    End If
                End If
            Next

            ' Assegna tutti gli altri numeri (51+ e con lettere) nella 6° riga
            Dim indiceSestaRiga As Integer = 50 ' Inizio 6° riga (indici 50-59)
            Dim numeriAltri As New List(Of String)()

            ' Aggiungi numeri > 50
            For Each numero As String In numeriTavoli
                Dim numeroInt As Integer
                If Integer.TryParse(numero, numeroInt) AndAlso numeroInt > 50 Then
                    numeriAltri.Add(numero)
                End If
            Next

            ' Aggiungi numeri con lettere
            numeriAltri.AddRange(numeriConLettere)

            ' Assegna alla 6° riga
            For i As Integer = 0 To Math.Min(numeriAltri.Count - 1, 9)
                If indiceSestaRiga + i < bottoni.Count Then
                    bottoni(indiceSestaRiga + i).Text = numeriAltri(i)
                    bottoni(indiceSestaRiga + i).Image = Nothing
                End If
            Next

            ' Forza il ridisegno finale per eliminare le macchie scure
            Me.Invalidate()

        Catch ex As Exception
            ' In caso di errore, lascia i bottoni vuoti
            For Each btn As Button In bottoni
                btn.Text = ""
                btn.Image = Nothing
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 1
            Next

            ' Forza il ridisegno anche in caso di errore
            Me.Invalidate()
        End Try
    End Sub

    ' Evento per aggiornare il tavolo in Form1
    Private Sub TavoloButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim numero As String = btn.Text

        If Not String.IsNullOrEmpty(numero) Then
            ' Aggiorna il tavolo in Form1 e carica i dati
            parentForm.AggiornaTavolo(numero)
        End If
    End Sub

    ' Evento per il bottone Gestione Prenotazioni
    Private Sub GestionePrenotazioni_Click(sender As Object, e As EventArgs)
        Dim frmPrenotazioni As New FormPrenotazioni()
        frmPrenotazioni.ShowDialog()
    End Sub


End Class