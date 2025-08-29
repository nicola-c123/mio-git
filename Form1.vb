Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.IO
Imports System.Linq
Imports System.Drawing
Imports System.Threading.Tasks

Public Class Form1
    ' Costanti per DataGridView
    Private Const NUMERO_RIGHE_TABELLA As Integer = 31
    Private Const DGV_FONT_SIZE As Single = 8.25F
    Private Const DGV_HEADER_FONT_SIZE As Integer = 12.0F
    Private Const DGV_ROW_HEIGHT As Integer = 20

    Private btnChiudiTavolo As New Button()
    Private btnComanda As New Button()
    Private btnTavoli As New Button()
    ' Pannello tastierino rimosso per semplificare il layout

    Private btnCambiaPrezzo As New Button()
    Private btnNumeri(9) As Button
    Private btnVirgola As New Button()
    Private btnCanc As New Button()
    Private btnSu As New Button()
    Private btnGiu As New Button()
    Private btnCancellaRigo As New Button()





    Private btnRaggruppa As New Button()
    Private btnServizio As New Button()
    Private btnSconto As New Button()
    Private btnOmaggio As New Button()

    Public dgvOrdini As New DataGridView()

    Private btnMenu As New Button()
    Private btnStampa As New Button()
    Private btnEsci As New Button()

    ' Pannelli per i bordi e le linee di separazione
    Private sepV1 As New Panel()
    Private sepV2 As New Panel()
    Private sepH1 As New Panel()
    Private sepH2 As New Panel()
    Private sepH3 As New Panel()
    Private sepVBordo1 As New Panel()
    Private sepVBordo2 As New Panel()

    ' Pannelli per il bordo blu esterno
    Private bordoTop As New Panel()
    Private bordoBottom As New Panel()
    Private bordoLeft As New Panel()
    Private bordoRight As New Panel()

    ' Label per il totale in basso a destra
    Private lblTotale As System.Windows.Forms.Label
    Private lblTotaleVal As System.Windows.Forms.Label

    ' Costanti per dimensioni tastierino (calcolate dinamicamente)
    Private ReadOnly Property btnW As Integer
        Get
            Return GetWidth(0.045) ' 4.5% della larghezza del form
        End Get
    End property

    Private ReadOnly Property btnH As Integer
        Get
            Return GetHeight(0.055) ' 5.5% dell'altezza del form
        End Get
    End property

    ' Variabili per i bottoni delle categorie
    Private btnCategorie As New List(Of Button)
    Private btnScegliDaMenu As Button
    Private btnASceltaLibera As Button
    Private btnPastoCompleto As Button
    Private btnOK As Button

    ' All'inizio della classe Form1
    Private spessoreLinea As Integer = 7

    ' Variabile per salvare i dati originali del tavolo
    Private datiOriginaliTavolo As New List(Of (String, String, String))

    ' Immagini per i tasti freccia
    Private imgFrecciaSu As Image
    Private imgFrecciaGiu As Image

    ' Stato del bottone Cambia Prezzo
    Private cambiaPrezzoAttivo As Boolean = False

    ' Stato del bottone Comanda/Conto
    Private comandaAttivo As Boolean = False
    Private larghezzaDescrizioneOriginale As Integer = 356

    ' Tastiera virtuale


    Private Shadows parentForm As Form1
    Private checkPomodoro, checkMozzarella As CheckBox
    Private lblPizzaBase, lblPrezzoBase As Label
    Private checkButtons As New List(Of CheckBox)
    Private btnConferma, btnAnnulla As Button
    Private pnlIngredienti As Panel
    Private lblSelezione As Label

    ' Label intestazione sopra la DataGridView
    Private lblIntestazione As Label

    ' Costanti di layout per bottoni categoria (calcolate dinamicamente)
    Private ReadOnly Property xCat As Integer
        Get
            Return GetXPosition(0.19) ' 19% della larghezza del form
        End Get
    End property

    Private ReadOnly Property yCat As Integer
        Get
            Return GetYPosition(0.105) ' 10.5% dell'altezza del form
        End Get
    End property

    Private ReadOnly Property catW As Integer
        Get
            Return GetWidth(0.12) ' 12% della larghezza del form
        End Get
    End property

    Private ReadOnly Property catH As Integer
        Get
            Return GetHeight(0.065) ' 6.5% dell'altezza del form
        End Get
    End property

    Private ReadOnly Property colSpacing As Integer
        Get
            Return GetSpacing(0.01) ' 1% della dimensione minore
        End Get
    End property

    Private ReadOnly Property rowSpacing As Integer
        Get
            Return GetSpacing(0.01) ' 1.0% della dimensione minore (diminuito per spostare formaggio/bar più in alto)
        End Get
    End property

    ' ===== NUOVE FUNZIONI PER PORTABILITÀ BASATA SU DIMENSIONI FORM =====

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

    ''' <summary>
    ''' Calcola una posizione relativa rispetto a un controllo di riferimento
    ''' </summary>
    Private Function GetRelativePosition(referenceControl As Control, xOffset As Double, yOffset As Double) As Point
        Dim refX = referenceControl.Location.X + referenceControl.Width
        Dim refY = referenceControl.Location.Y
        Return New Point(CInt(refX + GetWidth(xOffset)), CInt(refY + GetHeight(yOffset)))
    End Function
    
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Apply3DStyle(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.FromArgb(
            Math.Max(btn.BackColor.R - 40, 0),
            Math.Max(btn.BackColor.G - 40, 0),
            Math.Max(btn.BackColor.B - 40, 0)
        )
        btn.Padding = New Padding(0, 0, 5, 5)  ' Ombra meno ampia
        ' Aggiungi l'evento Paint per disegnare l'effetto 3D
        AddHandler btn.Paint, AddressOf Button_Paint
        AddHandler btn.MouseDown, AddressOf Button_MouseDown
        AddHandler btn.MouseUp, AddressOf Button_MouseUp
    End Sub

    ' Effetto 3D specifico per il tastierino numerico - moderatamente accentuato
    Private Sub ApplyKeypad3DStyle(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.FromArgb(255, 228, 196) ' Stesso colore di "a scelta libera" e "pasto completo"
        btn.ForeColor = Color.Black
        btn.Font = New Font("Arial", 12, FontStyle.Bold)
        btn.Padding = New Padding(0, 0, 5, 5)  ' Ombra moderatamente accentuata
        ' Aggiungi l'evento Paint per disegnare l'effetto 3D del tastierino
        AddHandler btn.Paint, AddressOf KeypadButton_Paint
        AddHandler btn.MouseDown, AddressOf KeypadButton_MouseDown
        AddHandler btn.MouseUp, AddressOf KeypadButton_MouseUp
    End Sub

    Private Sub Button_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Ombra meno intensa e meno spostata
        Using shadowBrush As New SolidBrush(Color.FromArgb(110, 0, 0, 0))
            g.FillRectangle(shadowBrush, New Rectangle(5, 5, btn.Width - 5, btn.Height - 5))
        End Using

        ' Bordo chiaro sui lati superiore e sinistro
        Using lightPen As New Pen(Color.White, 5)
            g.DrawLine(lightPen, 2, 2, btn.Width - 6, 2) ' Alto
            g.DrawLine(lightPen, 2, 2, 2, btn.Height - 6) ' Sinistra
        End Using

        ' Bottone principale
        Using btnBrush As New SolidBrush(btn.BackColor)
            g.FillRectangle(btnBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5))
        End Using

        ' Testo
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
        btn.Padding = New Padding(4, 4, 2, 2) ' Pressione meno accentuata
        btn.Invalidate()
    End Sub

    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(0, 0, 5, 5)
        btn.Invalidate()
    End Sub

    ' Effetto 3D specifico per i tasti del tastierino - moderatamente accentuato
    Private Sub KeypadButton_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Ombra moderatamente accentuata
        Using shadowBrush As New SolidBrush(Color.FromArgb(130, 0, 0, 0))
            g.FillRectangle(shadowBrush, New Rectangle(5, 5, btn.Width - 5, btn.Height - 5))
        End Using

        ' Bordo chiaro moderatamente spesso sui lati superiore e sinistro
        Using lightPen As New Pen(Color.White, 4)
            g.DrawLine(lightPen, 1, 1, btn.Width - 6, 1) ' Alto
            g.DrawLine(lightPen, 1, 1, 1, btn.Height - 6) ' Sinistra
        End Using

        ' Bottone principale
        Using btnBrush As New SolidBrush(btn.BackColor)
            g.FillRectangle(btnBrush, New Rectangle(0, 0, btn.Width - 5, btn.Height - 5))
        End Using

        ' Testo centrato
        Using textBrush As New SolidBrush(btn.ForeColor)
            Dim stringFormat As New StringFormat()
            stringFormat.Alignment = StringAlignment.Center
            stringFormat.LineAlignment = StringAlignment.Center
            g.DrawString(btn.Text, btn.Font, textBrush,
                        New Rectangle(0, 0, btn.Width - 5, btn.Height - 5),
                        stringFormat)
        End Using
    End Sub

    Private Sub KeypadButton_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(3, 3, 2, 2) ' Pressione moderatamente accentuata
        btn.Invalidate()
    End Sub

    Private Sub KeypadButton_MouseUp(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.Padding = New Padding(0, 0, 5, 5) ' Ritorno all'ombra moderatamente accentuata
        btn.Invalidate()
    End Sub

    ' Metodo comune per applicare l'ombra ai bordi, senza puntino all'incrocio
    Private Sub ApplyShadowToControl(ctrl As Control)
        AddHandler ctrl.Paint, Sub(sender As Object, e As PaintEventArgs)
                                   Dim g As Graphics = e.Graphics
                                   g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                                   Dim shadowColor As Color = Color.FromArgb(120, 0, 0, 0)
                                   Dim offset As Integer = 6
                                   Dim endOffset As Integer = 6
                                   Dim thickness As Integer = 4
                                   If TypeOf ctrl Is DataGridView Then
                                       offset = 12
                                       endOffset = 12
                                       thickness = 4
                                   End If
                                   ' Bordo destro: parte da offset e arriva fino all'angolo in basso
                                   Using pen As New Pen(shadowColor, thickness)
                                       g.DrawLine(pen, ctrl.Width - thickness, offset, ctrl.Width - thickness, ctrl.Height - thickness)
                                   End Using
                                   ' Bordo inferiore: parte da offset e arriva fino all'angolo destro
                                   Using pen As New Pen(shadowColor, thickness)
                                       g.DrawLine(pen, 0, ctrl.Height - thickness, ctrl.Width - thickness, ctrl.Height - thickness)
                                   End Using
                               End Sub
        ctrl.Invalidate()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Mostra quale database viene utilizzato
        Dim dbPath As String = ""
        Try
            Using conn As OleDbConnection = GetConnection()
                If conn IsNot Nothing Then
                    dbPath = conn.DataSource
                    ' Database rilevato correttamente
                End If
            End Using
        Catch ex As Exception
            ' Errore nel rilevamento database - silenziato
        End Try

        ' IMPOSTAZIONI PER LA MODIFICA IN FASE DI PROGETTAZIONE
        Me.WindowState = FormWindowState.Maximized
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.TopMost = False
        Me.BackColor = Color.FromArgb(255, 228, 196)
        ' Riduci la dimensione iniziale della finestra del 5%
        Me.Width = CInt(Me.Width * 0.95)
        Me.Height = CInt(Me.Height * 0.95)
        ' Imposta dimensioni minime per mantenere la portabilità
        Me.MinimumSize = New Size(1200, 800)

        ' Inizializzo solo le linee di separazione interne - Posizioni identiche alla seconda immagine - corrette
        For Each p As Panel In {sepV1, sepV2, sepH1, sepH2, sepH3}
            p.BackColor = Color.Red
            p.BorderStyle = BorderStyle.None
            Me.Controls.Add(p)
            p.BringToFront()
        Next

        ' PULSANTI IN ALTO - PORTABILITÀ BASATA SU DIMENSIONI FORM - RIDOTTI
        Dim btnTopW As Integer = GetWidth(0.135)  ' 13.5% della larghezza del form (RIDOTTO da 15.5% a 13.5%)
        Dim btnTopH As Integer = GetHeight(0.063) ' 6.3% dell'altezza del form (RIDOTTO da 7.5% a 6.3%)
        Dim btnTopMargin As Integer = GetSpacing(0.02) ' 2% della dimensione minore per margine
        Dim btnTopSpacing As Integer = GetSpacing(0.025) ' 2.5% della dimensione minore per spaziatura
        Dim btnTopY As Integer = GetYPosition(0.015) ' 1.5% dell'altezza del form (circa 14px su 950px)

        Dim btnChiudiTavolo As New Button With {
            .Text = "CHIUDI TAVOLO",
            .Location = New Point(GetXPosition(0.38), btnTopY), ' 38% per allineare il bordo destro con SCEGLI DA MENU
            .Size = New Size(GetWidth(0.16), btnTopH), ' 16% della larghezza per uniformità
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 18, FontStyle.Bold)
        }

        btnComanda = New Button With {
            .Text = "COMANDA",
            .Location = New Point(GetXPosition(0.2), btnTopY), ' 20% per centrare correttamente tra TAVOLI e CHIUDI TAVOLO
            .Size = New Size(GetWidth(0.16), btnTopH), ' 16% della larghezza per uniformità
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 18, FontStyle.Bold)
        }
        Dim btnTavoli As New Button With {
            .Text = "TAVOLI",
            .Location = New Point(btnTopMargin, btnTopY),
            .Size = New Size(GetWidth(0.16), btnTopH), ' 16% della larghezza per uniformità
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", GetSpacing(0.018), FontStyle.Bold)
        }
        Me.Controls.AddRange({btnChiudiTavolo, btnComanda, btnTavoli})

        ' Rimuovi bordi di sistema dai bottoni principali per uniformare l'aspetto
        btnTavoli.FlatAppearance.BorderSize = 0
        btnComanda.FlatAppearance.BorderSize = 0
        btnChiudiTavolo.FlatAppearance.BorderSize = 0

        ' BORDO BLU ESTERNO - Posizioni identiche alla seconda immagine - corrette
        bordoTop.BackColor = Color.Red
        bordoBottom.BackColor = Color.Red
        bordoLeft.BackColor = Color.Red
        bordoRight.BackColor = Color.Red
        bordoTop.BorderStyle = BorderStyle.None
        bordoBottom.BorderStyle = BorderStyle.None
        bordoLeft.BorderStyle = BorderStyle.None
        bordoRight.BorderStyle = BorderStyle.None
        Me.Controls.AddRange({bordoTop, bordoBottom, bordoLeft, bordoRight})
        bordoTop.BringToFront()
        bordoBottom.BringToFront()
        bordoLeft.BringToFront()
        bordoRight.BringToFront()



        ' TASTIERINO NUMERICO - POSIZIONATO SOTTO LA PRIMA RIGA ORIZZONTALE
        Dim xBase As Integer = GetSpacing(0.02) ' 2% della dimensione minore
        Dim keypadSpacing As Integer = GetSpacing(0.005) ' 0.5% della dimensione minore per spaziatura
        Dim yTastierinoBase As Integer = GetYPosition(0.084) + GetSpacing(0.015) ' 8.4% + 1.5% spaziatura

        ' Dimensioni del tastierino numerico - UNIFORMATE CON INIZIALIZZAZIONE
        Dim keypadBtnW As Integer = GetWidth(0.045) ' 4.5% della larghezza del form (UNIFORMATO con btnW)
        Dim keypadBtnH As Integer = GetHeight(0.055) ' 5.5% dell'altezza del form (UNIFORMATO con btnH)

        ' Bottone Cambia Prezzo - POSIZIONATO SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITO
        btnCambiaPrezzo.Location = New Point(xBase, yTastierinoBase)
        Dim cambiaPrezzoW As Integer = CInt((2 * (keypadBtnW + keypadSpacing) + keypadBtnW) * 1.15) ' +15% larghezza
        Dim cambiaPrezzoH As Integer = CInt(keypadBtnH * 1.2) ' +20% altezza
        btnCambiaPrezzo.Size = New Size(cambiaPrezzoW, cambiaPrezzoH)
        btnCambiaPrezzo = New Button With {
            .Text = "CAMBIA PREZZO",
            .Location = New Point(xBase, yTastierinoBase),
            .Size = New Size(cambiaPrezzoW, cambiaPrezzoH),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        Me.Controls.Add(btnCambiaPrezzo)

        ' Tastierino numerico - LAYOUT CLASSICO come nella seconda immagine
        Dim coloreTastierino As Color = Color.FromArgb(255, 228, 196) ' Beige chiaro per tastierino
        Dim i As Integer = 1
        ' Subito prima del ciclo che crea i bottoni delle categorie:
        Dim catH As Integer = 62 ' Dimensioni originali come nella seconda immagine

        ' Layout classico: 7,8,9 in alto, 4,5,6 in mezzo, 1,2,3 in basso, 0 centrato sotto
        ' Posizione Y del tastierino sotto la prima riga orizzontale
        Dim yTastierinoNumerico As Integer = yTastierinoBase + btnH + GetSpacing(0.015) ' Sotto Cambia Prezzo

        ' Riga 1: 7,8,9 - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
        Dim btnNumericoW As Integer = CInt(btnW * 1.15) ' +15% larghezza
        Dim btnNumericoH As Integer = CInt(btnH * 1.2) ' +20% altezza
        btnNumeri(7) = New Button With {
            .Text = "7",
            .Location = New Point(xBase, yTastierinoNumerico),
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
                    .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(8) = New Button With {
            .Text = "8",
            .Location = New Point(xBase + btnNumericoW + keypadSpacing, yTastierinoNumerico), ' UNIFORMATO: usa btnNumericoW
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(9) = New Button With {
            .Text = "9",
            .Location = New Point(xBase + 2 * (btnNumericoW + keypadSpacing), yTastierinoNumerico), ' UNIFORMATO: usa btnNumericoW
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }

        ' Riga 2: 4,5,6 - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
        btnNumeri(4) = New Button With {
            .Text = "4",
            .Location = New Point(xBase, yTastierinoNumerico + btnNumericoH + keypadSpacing), ' UNIFORMATO: usa btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(5) = New Button With {
            .Text = "5",
            .Location = New Point(xBase + btnNumericoW + keypadSpacing, yTastierinoNumerico + btnNumericoH + keypadSpacing), ' UNIFORMATO: usa btnNumericoW e btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(6) = New Button With {
            .Text = "6",
            .Location = New Point(xBase + 2 * (btnNumericoW + keypadSpacing), yTastierinoNumerico + btnNumericoH + keypadSpacing), ' UNIFORMATO: usa btnNumericoW e btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }

        ' Riga 3: 1,2,3 - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
        btnNumeri(1) = New Button With {
            .Text = "1",
            .Location = New Point(xBase, yTastierinoNumerico + 2 * (btnNumericoH + keypadSpacing)), ' UNIFORMATO: usa btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(2) = New Button With {
            .Text = "2",
            .Location = New Point(xBase + btnNumericoW + keypadSpacing, yTastierinoNumerico + 2 * (btnNumericoH + keypadSpacing)), ' UNIFORMATO: usa btnNumericoW e btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(3) = New Button With {
            .Text = "3",
            .Location = New Point(xBase + 2 * (btnNumericoW + keypadSpacing), yTastierinoNumerico + 2 * (btnNumericoH + keypadSpacing)), ' UNIFORMATO: usa btnNumericoW e btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }

        ' Riga 4: virgola, 0 centrato sotto 1,2,3, Canc - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
        btnVirgola = New Button With {
            .Text = ",",
            .Location = New Point(xBase, yTastierinoNumerico + 3 * (btnNumericoH + keypadSpacing)), ' UNIFORMATO: usa btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnNumeri(0) = New Button With {
            .Text = "0",
            .Location = New Point(xBase + btnNumericoW + keypadSpacing, yTastierinoNumerico + 3 * (btnNumericoH + keypadSpacing)), ' UNIFORMATO: usa btnNumericoW e btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        btnCanc = New Button With {
            .Text = "Canc",
            .Location = New Point(xBase + 2 * (btnNumericoW + keypadSpacing), yTastierinoNumerico + 3 * (btnNumericoH + keypadSpacing)), ' UNIFORMATO: usa btnNumericoW e btnNumericoH
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITO
            .BackColor = coloreTastierino,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }

        ' Aggiungi eventi e controlli
        For i = 0 To 9
            AddHandler btnNumeri(i).Click, AddressOf TastoNumerico_Click
            Me.Controls.Add(btnNumeri(i))
        Next
        AddHandler btnVirgola.Click, AddressOf TastoNumerico_Click
        AddHandler btnCanc.Click, AddressOf TastoCanc_Click
        Me.Controls.AddRange({btnVirgola, btnCanc})

        ' Calcolo la posizione orizzontale centrale rispetto a Cancella Rigo - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE
        Dim larghezzaFrecce As Integer = 2 * btnW + GetSpacing(0.02) ' 2% della dimensione minore per distanza tra frecce
        Dim xFrecceBase As Integer = xBase + (2 * (btnW + keypadSpacing) + btnW - larghezzaFrecce) \ 2
        Dim yFrecceBase As Integer = yTastierinoNumerico + 4 * (btnW + keypadSpacing) + GetSpacing(0.01) ' 1% della dimensione minore per spaziatura

        ' Carica le immagini GIF con percorsi hardcoded come per le altre immagini
        Try
            ' Usa il percorso hardcoded come per le altre immagini
            Dim imgPathSu As String = "C:\rist_22\freccia_su.gif"
            Dim imgPathGiu As String = "C:\rist_22\freccia_giu.gif"

            ' Carica le immagini se esistono
            If System.IO.File.Exists(imgPathSu) Then
                imgFrecciaSu = Image.FromFile(imgPathSu)
            Else
                imgFrecciaSu = Nothing
            End If

            If System.IO.File.Exists(imgPathGiu) Then
                imgFrecciaGiu = Image.FromFile(imgPathGiu)
            Else
                imgFrecciaGiu = Nothing
            End If

        Catch ex As Exception
            ' Se le immagini non esistono o ci sono errori, usa simboli Unicode come fallback
            imgFrecciaSu = Nothing
            imgFrecciaGiu = Nothing
        End Try

        ' Freccia su - PORTABILITÀ BASATA SU DIMENSIONI FORM - INGRANDITA
        btnSu = New Button With {
            .Location = New Point(xFrecceBase, yFrecceBase),
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITA
            .BackColor = Color.FromArgb(0, 200, 0),
            .ForeColor = Color.DarkBlue,
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .Image = imgFrecciaSu,
            .ImageAlign = ContentAlignment.MiddleCenter,
            .Text = If(imgFrecciaSu Is Nothing, "▲" & vbCrLf & "│", "")
        }
        Me.Controls.Add(btnSu)
        ' Freccia giù - PORTABILITÀ BASATA SU DIMENSIONI FORM - INGRANDITA
        btnGiu = New Button With {
            .Location = New Point(xFrecceBase + btnNumericoW + GetSpacing(0.02), yFrecceBase), ' 2% della dimensione minore per distanza - UNIFORMATO: usa btnNumericoW
            .Size = New Size(btnNumericoW, btnNumericoH), ' INGRANDITA
            .BackColor = Color.FromArgb(0, 200, 0),
            .ForeColor = Color.DarkRed,
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .Image = imgFrecciaGiu,
            .ImageAlign = ContentAlignment.MiddleCenter,
            .Text = If(imgFrecciaGiu Is Nothing, "│" & vbCrLf & "▼", "")
        }
        Me.Controls.Add(btnGiu)

        ' Eventi per i bottoni freccia
        AddHandler btnSu.Click, AddressOf FrecciaSu_Click
        AddHandler btnGiu.Click, AddressOf FrecciaGiu_Click

        ' Cancella Rigo - POSIZIONATO SOTTO LA PRIMA RIGA ORIZZONTALE - RIDOTTO DEL 30% E SPOSTATO IN BASSO
        Dim cancellaRigoW As Integer = CInt((2 * (GetWidth(0.042) + GetSpacing(0.001)) + GetWidth(0.042)) * 1.15) ' +15% larghezza
        Dim cancellaRigoH As Integer = CInt(GetHeight(0.065) * 1.2) ' +20% altezza
        btnCancellaRigo = New Button With {
            .Text = "CANCELLA RIGO",
            .Location = New Point(xBase, yTastierinoNumerico + 5 * (btnNumericoH + keypadSpacing) + GetSpacing(0.025)), ' 2.5% della dimensione minore per spaziatura aumentata - UNIFORMATO: usa btnNumericoH
            .Size = New Size(cancellaRigoW, cancellaRigoH),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", 12, FontStyle.Bold)
        }
        Me.Controls.Add(btnCancellaRigo)

        ' Evento per Cancella Rigo
        AddHandler btnCancellaRigo.Click, AddressOf CancellaRigo_Click

        ' PULSANTI CATEGORIA CENTRO - Posizioni identiche alla seconda immagine
        Dim categorie = {
            "coperti", "frutta",
            "antipasti", "acqua min.",
            "primi", "birra",
            "secondi", "vini",
            "contorni", "liquori",
            "pizza", "bevande",
            "formaggio", "bar"
        }
        ' BOTTONI CATEGORIA - PORTABILITÀ BASATA SU DIMENSIONI FORM
        ' Posizioni specifiche per ogni bottone
        Dim posizioniBottoni = {
            New Point(xCat, yCat),                    ' coperti
            New Point(xCat + catW + colSpacing, yCat), ' frutta
            New Point(xCat, yCat + catH + rowSpacing), ' antipasti
            New Point(xCat + catW + colSpacing, yCat + catH + rowSpacing), ' acqua min.
            New Point(xCat, yCat + 2 * (catH + rowSpacing)), ' primi
            New Point(xCat + catW + colSpacing, yCat + 2 * (catH + rowSpacing)), ' birra
            New Point(xCat, yCat + 3 * (catH + rowSpacing)), ' secondi
            New Point(xCat + catW + colSpacing, yCat + 3 * (catH + rowSpacing)), ' vini
            New Point(xCat, yCat + 4 * (catH + rowSpacing)), ' contorni
            New Point(xCat + catW + colSpacing, yCat + 4 * (catH + rowSpacing)), ' liquori
            New Point(xCat, yCat + 5 * (catH + rowSpacing)), ' pizza
            New Point(xCat + catW + colSpacing, yCat + 5 * (catH + rowSpacing)), ' bevande
            New Point(xCat, yCat + 6 * (catH + rowSpacing)), ' formaggio
            New Point(xCat + catW + colSpacing, yCat + 6 * (catH + rowSpacing))  ' bar
        }

        For idx = 0 To categorie.Length - 1
            Dim btn As New Button With {
                .Text = categorie(idx),
                .Location = posizioniBottoni(idx),
                .Size = New Size(catW, catH),
                .BackColor = Color.FromArgb(255, 140, 0),
                .Font = New Font("Arial", 18, FontStyle.Bold)
            }
            AddHandler btn.Click, AddressOf BottoneCategoria_Click
            btnCategorie.Add(btn)
            Me.Controls.Add(btn)
        Next

        ' BOTTONI VERDI/BEIGE A DESTRA - PORTABILITÀ BASATA SU DIMENSIONI FORM (10% LARGHEZZA, 8% ALTEZZA +15%)
        Dim btnWright As Integer = GetWidth(0.1) ' 10% della larghezza del form
        ' Calcola l'altezza aggiuntiva come l'altezza del bottone "bar" diviso 4
        Dim extraH As Integer = catH \ 4
        Dim btnHright As Integer = CInt((GetHeight(0.08) + extraH) * 1.15) ' 8% dell'altezza del form + extra + 15%
        Dim xRight As Integer = xCat + 2 * (catW + colSpacing) + GetSpacing(0.005) ' 0.5% della dimensione minore per spaziatura
        Dim yRight As Integer = yCat

        ' Posizioni specifiche per i bottoni verdi/beige come nella seconda immagine - corrette
        btnScegliDaMenu = New Button With {
            .Text = "SCEGLI DA MENU",
            .Location = New Point(xRight, yRight),
            .Size = New Size(btnWright, btnHright),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        btnASceltaLibera = New Button With {
            .Text = "A SCELTA LIBERA",
            .Location = New Point(xRight, yRight + 1 * (btnHright + rowSpacing)),
            .Size = New Size(btnWright, btnHright),
            .BackColor = Color.FromArgb(255, 228, 196),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        btnPastoCompleto = New Button With {
            .Text = "pasto completo",
            .Location = New Point(xRight, yRight + 2 * (btnHright + rowSpacing)),
            .Size = New Size(btnWright, btnHright),
            .BackColor = Color.FromArgb(255, 228, 196),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        btnOK = New Button With {
            .Text = "OK",
            .Location = New Point(xRight, yRight + 3 * (btnHright + rowSpacing)),
            .Size = New Size(btnWright, btnHright),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        Me.Controls.AddRange({btnScegliDaMenu, btnASceltaLibera, btnPastoCompleto, btnOK})

        ' Evento per il bottone OK - va a capo nella tabella
        AddHandler btnOK.Click, AddressOf BottoneOK_Click

        ' Evento per il bottone SCEGLI DA MENU
        AddHandler btnScegliDaMenu.Click, AddressOf BottoneScegliDaMenu_Click

        ' Evento per il bottone A SCELTA LIBERA
        AddHandler btnASceltaLibera.Click, AddressOf BottoneASceltaLibera_Click

        ' Evento per il bottone PASTO COMPLETO - stessa funzione dei tasti categoria
        AddHandler btnPastoCompleto.Click, AddressOf BottoneCategoria_Click

        ' PULSANTI FUNZIONE IN BASSO - PORTABILITÀ BASATA SU DIMENSIONI FORM
        Dim baseY As Integer = GetYPosition(0.674) ' 67.4% dell'altezza del form (circa 640px su 950px)
        Dim baseX As Integer = GetSpacing(0.02)   ' 2% della dimensione minore per margine sinistro
        Dim btnSpacing As Integer = GetSpacing(0.01) ' 1% della dimensione minore per spaziatura
        Dim btnWFunz As Integer = GetWidth(0.102) ' 10.2% della larghezza del form (circa 195px su 1920px)
        Dim btnHFunz As Integer = GetHeight(0.126) ' 12.6% dell'altezza del form (circa 120px su 950px)
        ' Calcola la spaziatura per allineare il bordo destro di OMAGGIO con quello di OK
        btnSpacing = ((xRight + btnWright) - baseX - 4 * btnWFunz) \ 3
        ' Calcola la posizione Y dei bottoni funzione: subito sotto Cancella Rigo
        Dim yFunz As Integer = btnCancellaRigo.Location.Y + btnCancellaRigo.Size.Height + GetSpacing(0.008) + GetSpacing(0.006) + GetSpacing(0.01) + GetSpacing(0.015) - GetSpacing(0.015) ' Spaziature convertite

        ' Posizioni specifiche per i bottoni funzione come nella seconda immagine - corrette
        btnRaggruppa = New Button With {
            .Text = "RAGGRUPPA",
            .Location = New Point(baseX, yFunz),
            .Size = New Size(btnWFunz, btnHFunz),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        btnServizio = New Button With {
            .Text = "SERVIZIO",
            .Location = New Point(baseX + (btnWFunz + btnSpacing), yFunz),
            .Size = New Size(btnWFunz, btnHFunz),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        btnSconto = New Button With {
            .Text = "SCONTO",
            .Location = New Point(baseX + 2 * (btnWFunz + btnSpacing), yFunz),
            .Size = New Size(btnWFunz, btnHFunz),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        btnOmaggio = New Button With {
            .Text = "OMAGGIO",
            .Location = New Point(baseX + 3 * (btnWFunz + btnSpacing), yFunz),
            .Size = New Size(btnWFunz, btnHFunz),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 14.4, FontStyle.Bold)
        }
        Me.Controls.AddRange({btnRaggruppa, btnServizio, btnSconto, btnOmaggio})

        ' Evento per Raggruppa
        AddHandler btnRaggruppa.Click, AddressOf Raggruppa_Click
        ' Evento per Sconto
        AddHandler btnSconto.Click, AddressOf Sconto_Click
        ' Posiziona sepH3 - PORTABILITÀ BASATA SU DIMENSIONI FORM
        sepH3.Location = New Point(0, btnRaggruppa.Location.Y + btnRaggruppa.Height + GetSpacing(0.042) - GetSpacing(0.021) - GetSpacing(0.016)) ' Spaziatura convertita
        sepH3.Size = New Size(sepV2.Location.X + sepV2.Width, spessoreLinea)
        sepH3.BackColor = Color.Red

        ' TABELLA ORDINAZIONI DESTRA - PORTABILITÀ BASATA SU DIMENSIONI FORM
        With dgvOrdini
            ' Posizione e dimensioni - convertite per portabilità
            .Location = New Point(GetXPosition(0.38), GetYPosition(0.147)) ' 38% larghezza, 14.7% altezza (aggiornato per nuova larghezza)
            .Size = New Size(GetWidth(0.38), GetHeight(0.74)) ' 38% larghezza, 74% altezza (aumentato per vedere più righe)

            ' Configurazione base
            .ColumnCount = 4
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .ReadOnly = True
            .ScrollBars = ScrollBars.None
            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect

            ' Stile e aspetto
            .BackgroundColor = Color.White
            .GridColor = Color.Black
            .CellBorderStyle = DataGridViewCellBorderStyle.Single
            .BorderStyle = BorderStyle.None

            ' Font e stili delle celle
            .DefaultCellStyle = New DataGridViewCellStyle With {
                .Font = New Font("Microsoft Sans Serif", 10),
                .BackColor = Color.White,
                .SelectionBackColor = Color.LightBlue,
                .Alignment = DataGridViewContentAlignment.MiddleLeft
            }

            ' Stile intestazioni
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = Color.FromArgb(144, 238, 144),
                .Font = New Font("Consolas", 12, FontStyle.Bold),
                .Alignment = DataGridViewContentAlignment.MiddleCenter
            }
            .Columns(0).HeaderCell.Style.BackColor = Color.FromArgb(144, 238, 144)
            .ColumnHeadersHeight = 25

            ' Stile righe alternate
            .AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = Color.FromArgb(255, 255, 224)
            }

            ' Altezza righe
            .RowTemplate.Height = 20

            ' Imposta le colonne
            .Columns(0).Name = "Quant."
            .Columns(1).Name = "DESCRIZIONE"
            .Columns(2).Name = "PREZZO"
            .Columns(3).Name = "TOTALE"

            ' Larghezza colonne
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .Columns("DESCRIZIONE").Width = 356
            .Columns(0).Width = 100
            .Columns(2).Width = 100
            .Columns(3).Width = 100

            ' Allineamento colonne
            .Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(0).DefaultCellStyle.Font = New Font("Microsoft Sans Serif", 10)
            .Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            ' Aggiungi le righe in modo efficiente
            .Rows.AddRange(Enumerable.Range(1, NUMERO_RIGHE_TABELLA).Select(Function(idx) New DataGridViewRow()).ToArray())
            ' Rimuovo la selezione azzurra
            .DefaultCellStyle.SelectionBackColor = .DefaultCellStyle.BackColor
            .DefaultCellStyle.SelectionForeColor = .DefaultCellStyle.ForeColor
            .RowHeadersDefaultCellStyle.SelectionBackColor = .RowHeadersDefaultCellStyle.BackColor
            .RowHeadersDefaultCellStyle.SelectionForeColor = .RowHeadersDefaultCellStyle.ForeColor
            .SelectionMode = DataGridViewSelectionMode.CellSelect
        End With
        dgvOrdini.ClearSelection()

        ' Evidenzia solo la cella attiva con bordo blu sottile
        AddHandler dgvOrdini.CellPainting, Sub(s, args)
            If args.RowIndex >= 0 AndAlso args.ColumnIndex >= 0 AndAlso dgvOrdini.CurrentCell IsNot Nothing Then
                If args.RowIndex = dgvOrdini.CurrentCell.RowIndex AndAlso args.ColumnIndex = dgvOrdini.CurrentCell.ColumnIndex Then
                    args.Paint(args.ClipBounds, DataGridViewPaintParts.All)
                    Using pen As New Pen(Color.Blue, 2)
                        args.Graphics.DrawRectangle(pen, args.CellBounds.Left, args.CellBounds.Top, args.CellBounds.Width - 2, args.CellBounds.Height - 2)
                    End Using
                    args.Handled = True
                End If
            End If
        End Sub

        ' Evento per spostare automaticamente la cella attiva quando cambiano i dati
        AddHandler dgvOrdini.CellValueChanged, AddressOf DgvOrdini_CellValueChanged

        Me.Controls.Add(dgvOrdini)

        ' Label TAVOLO n°. e label vuota - PORTABILITÀ BASATA SU DIMENSIONI FORM
        ' Posizionate allineate con il bordo destro della tabella
        ' Calcola la posizione del bordo destro della DataGridView (33.9% larghezza centrata nella sezione destra)
        Dim sezioneDestraX As Integer = GetXPosition(0.6) + GetSpacing(0.01) ' 60% + 1% margine
        Dim sezioneDestraW As Integer = GetWidth(0.4) - GetSpacing(0.02) ' 40% - 2% margini
        Dim dgvW As Integer = Math.Min(GetWidth(0.339), sezioneDestraW - 2 * GetSpacing(0.01)) ' 33.9% larghezza o massima disponibile
        Dim dgvX As Integer = sezioneDestraX + (sezioneDestraW - dgvW) \ 2 ' Centra orizzontalmente
        Dim bordoDestroDGV As Integer = dgvX + dgvW ' Bordo destro della DataGridView

        Dim lblTavolo As New Label With {
            .Text = "TAVOLO n.°",
            .Location = New Point(bordoDestroDGV - GetWidth(0.12), GetYPosition(0.09)), ' Bordo destro DGV - 12% larghezza, 9% altezza (leggermente più in basso)
            .Size = New Size(GetWidth(0.08), GetHeight(0.04)), ' 8% larghezza, 4% altezza (dimensione originale)
            .Font = New Font("Consolas", 12, FontStyle.Bold),
            .ForeColor = Color.Black,
            .BackColor = Color.Transparent, ' Sfondo trasparente
            .TextAlign = ContentAlignment.BottomLeft ' Allineamento in basso a sinistra
        }
        Dim lblNumeroTavolo As New Label With {
            .Text = "",
            .Location = New Point(bordoDestroDGV - GetWidth(0.04), GetYPosition(0.09)), ' Bordo destro DGV - 4% larghezza, 9% altezza (leggermente più in basso)
            .Size = New Size(GetWidth(0.04), GetHeight(0.04)), ' 4% larghezza, 4% altezza (dimensione originale)
            .Font = New Font("Consolas", 12, FontStyle.Bold),
            .ForeColor = Color.Black,
            .BackColor = Color.FromArgb(255, 240, 220),
            .BorderStyle = BorderStyle.Fixed3D,
            .TextAlign = ContentAlignment.BottomRight ' Allineamento in basso a destra
        }
        Me.Controls.AddRange({lblTavolo, lblNumeroTavolo})
        ' Evento per caricamento automatico dati tavolo
        AddHandler lblNumeroTavolo.TextChanged, Sub()
            Dim numero = lblNumeroTavolo.Text.Trim()
            If numero <> "" Then
                ' Verifica se esistono dati per questo tavolo
                Dim trovato As Boolean = False
                Using conn As OleDb.OleDbConnection = GetConnection()
                    If conn IsNot Nothing Then
                        Dim query As String = "SELECT COUNT(*) FROM (SELECT DISTINCT numero FROM tavoli) AS T"
                        Using cmd As New OleDbCommand(query, conn)
                            cmd.Parameters.AddWithValue("@numero", numero)
                            conn.Open()
                            Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                            trovato = (count > 0)
                        End Using
                    End If
                End Using
                If trovato Then
                    CaricaDatiTavolo(numero)
                Else
                    ' Svuota la griglia e azzera il totale
                    For i = 0 To NUMERO_RIGHE_TABELLA - 1
                        For c = 0 To 3
                            dgvOrdini.Rows(i).Cells(c).Value = ""
                        Next
                    Next
                    If lblTotaleVal IsNot Nothing Then lblTotaleVal.Text = "0,00 €"
                End If
            Else
                ' Svuota la griglia e azzera il totale
                For i = 0 To NUMERO_RIGHE_TABELLA - 1
                    For c = 0 To 3
                        dgvOrdini.Rows(i).Cells(c).Value = ""
                    Next
                Next
                If lblTotaleVal IsNot Nothing Then lblTotaleVal.Text = "0,00 €"
            End If
        End Sub

        ' RAGIONE SOCIALE - PORTABILITÀ BASATA SU DIMENSIONI FORM
        ' Posizionata nell'area destra del form, più in alto e più larga per contenere il testo per intero
        Dim labelHeight As Integer = GetHeight(0.04) ' 4% dell'altezza del form
        Dim labelY As Integer = GetYPosition(0.03) ' 3% dell'altezza del form (più in alto)
        ' Calcola la posizione centrata nella sezione destra
        Dim sezioneDestraInizio As Integer = GetXPosition(0.55) + GetSpacing(0.01) ' 55% + 1% margine (aggiornato per nuova posizione sepV2)
        Dim sezioneDestraFine As Integer = GetXPosition(1.0) - GetSpacing(0.01) ' 100% - 1% margine
        Dim sezioneDestraLarghezza As Integer = sezioneDestraFine - sezioneDestraInizio
        Dim labelX As Integer = sezioneDestraInizio + GetSpacing(0.01) ' 1% di margine dal bordo sinistro della sezione destra
        Dim labelWidth As Integer = sezioneDestraLarghezza - GetSpacing(0.02) ' Sfrutta tutto lo spazio della sezione destra meno 2% di margine
        lblIntestazione = New Label With {
            .Text = "Caricamento...",
            .Location = New Point(labelX, labelY),
            .Size = New Size(labelWidth, labelHeight),
            .Font = New Font("Consolas", 16, FontStyle.Bold),
            .ForeColor = Color.FromArgb(80, 40, 0), ' Marrone scuro
            .BackColor = Color.Transparent,
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        Me.Controls.Add(lblIntestazione)

        ' La posizione della ragione sociale viene aggiornata nel resize handler principale
        
        ' Carica Ragione Sociale dal database in modo asincrono
        CaricaRagioneSocialeAsync()
        


        ' BOTTONI MENU, STAMPA, ESCI - PORTABILITÀ BASATA SU DIMENSIONI FORM
        Dim btnWMenu As Integer = GetWidth(0.135) ' 13.5% della larghezza del form (circa 260px su 1920px)
        Dim btnHMenu As Integer = GetHeight(0.118) ' 11.8% dell'altezza del form (circa 112px su 950px)
        Dim yBottoniBasso As Integer = sepH3.Location.Y + sepH3.Height + GetSpacing(0.015) ' 1.5% della dimensione minore per spaziatura
        ' Calcola la posizione x del primo bottone (MENU)
        Dim xMenu As Integer = GetSpacing(0.02) ' 2% della dimensione minore per margine
        ' Calcola la posizione x del bottone OMAGGIO (bordo destro)
        Dim bordoDestroOmaggio As Integer = btnOmaggio.Location.X + btnOmaggio.Width
        ' Calcola la spaziatura tra i bottoni per allineare ESCI con OMAGGIO
        Dim spazioTotale As Integer = bordoDestroOmaggio - xMenu - 3 * btnWMenu
        Dim btnSpacingMenu As Integer = (spazioTotale \ 2) * 2 ' Spaziatura raddoppiata

        ' Posizioni specifiche per i bottoni MENU, STAMPA, ESCI come nella seconda immagine - corrette
        btnMenu = New Button With {
            .Text = "MENU",
            .Location = New Point(xMenu, yBottoniBasso),
            .Size = New Size(btnWMenu, btnHMenu),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 18, FontStyle.Bold),
            .Visible = True
        }
        btnStampa = New Button With {
            .Text = "STAMPA",
            .Location = New Point(xMenu + btnWMenu + 4 * GetSpacing(0.02), yBottoniBasso), ' Spaziatura quadruplicata
            .Size = New Size(btnWMenu, btnHMenu),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 18, FontStyle.Bold),
            .Visible = True
        }
        btnEsci = New Button With {
            .Text = "ESCI",
            .Location = New Point(xMenu + 2 * (btnWMenu + 4 * GetSpacing(0.02)), yBottoniBasso), ' Spaziatura quadruplicata
            .Size = New Size(btnWMenu, btnHMenu),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", 18, FontStyle.Bold),
            .Visible = True
        }
        Me.Controls.AddRange({btnMenu, btnStampa, btnEsci})

        ' TOTALE IN BASSO A DESTRA - PORTABILITÀ BASATA SU DIMENSIONI FORM
        lblTotale = New Label With {
            .Text = "TOTALE",
            .Location = New Point(GetXPosition(0.85), yBottoniBasso + btnHMenu + GetSpacing(0.01)), ' 85% larghezza (più a destra)
            .Size = New Size(GetWidth(0.06), GetHeight(0.032)), ' 6% larghezza e 3.2% altezza
            .Font = New Font("Consolas", 12, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleRight
        }
        lblTotaleVal = New Label With {
            .Text = "0,00 €",
            .Location = New Point(GetXPosition(0.91), yBottoniBasso + btnHMenu + GetSpacing(0.01)), ' 91% larghezza (più a destra)
            .Size = New Size(GetWidth(0.06), GetHeight(0.032)), ' 6% larghezza e 3.2% altezza
            .Font = New Font("Consolas", 12, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleRight
        }
        Me.Controls.AddRange({lblTotale, lblTotaleVal})

        ' Porta le label del totale in primo piano per evitare che vengano coperte
        lblTotale.BringToFront()
        lblTotaleVal.BringToFront()

        ' Applica l'ombra a tutti i controlli dopo averli creati (escludendo i bottoni principali)
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Button Then
                ' Escludi i bottoni principali per evitare conflitti di allineamento
                If ctrl IsNot btnTavoli AndAlso ctrl IsNot btnComanda AndAlso ctrl IsNot btnChiudiTavolo Then
                ApplyShadowToControl(ctrl)
                End If
                ' Forza il ridisegno di ogni controllo
                ctrl.Invalidate()
            End If
        Next

        ' Forza il ridisegno dell'intera form
        Me.Invalidate()

        ' Dopo la creazione di btnMenu, aggiungo:
        AddHandler btnMenu.Click, Sub(s, ev)
                                      Dim frm2 As New Form2()
                                      frm2.ShowDialog()
                                  End Sub

        ' Evento per STAMPA
        AddHandler btnStampa.Click, Sub(s, ev)
                                        Dim frmStampa As New FormStampa(Me)
                                        frmStampa.ShowDialog()
                                    End Sub

        ' Dopo la creazione di btnTavoli (dove c'è Me.Controls.AddRange({btnChiudiTavolo, btnComanda, btnTavoli})), aggiungo:
        AddHandler btnTavoli.Click, Sub(s, ev)
                                        ' Controlla se c'è un tavolo aperto prima di verificare le variazioni
                                        If TavoloAperto() AndAlso CiSonoVariazioni() Then
                                            Dim result = MessageBox.Show("Ci sono variazioni non salvate. Vuoi salvare i dati?", "Salvataggio", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                            If result = DialogResult.Yes Then
                                                SalvaDatiTavolo()
                                            End If
                                        End If
                                        Dim frmMappa As New Form3(Me)
                                        frmMappa.ShowDialog()
                                    End Sub

        ' Evento per COMANDA/CONTO
        AddHandler btnComanda.Click, AddressOf Comanda_Click

        ' Evento per CHIUDI TAVOLO
        AddHandler btnChiudiTavolo.Click, Sub(s, ev)
                                              If TavoloAperto() Then
                                                  Dim result = MessageBox.Show("ATTENZIONE! I dati del tavolo verranno cancellati definitivamente. Continuare?", "Chiusura Tavolo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                                  If result = DialogResult.Yes Then
                                                      ChiudiTavolo()
                                                  End If
                                              Else
                                                  ShowStatusMessage("⚠ Nessun tavolo aperto", 3)
                                              End If
                                          End Sub



        ' Dopo la creazione e l'aggiunta di btnEsci:
        AddHandler btnEsci.Click, Sub(s, ev)
                                        ' Controlla se c'è un tavolo aperto prima di verificare le variazioni
                                        If TavoloAperto() AndAlso CiSonoVariazioni() Then
                                            Dim result = MessageBox.Show("Ci sono variazioni non salvate. Vuoi salvare i dati prima di uscire?", "Salvataggio", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                                            If result = DialogResult.Yes Then
                                                SalvaDatiTavolo()
                                            End If
                                        End If
                                        
                                        ' Controlla tavoli aperti nel database
                                        Dim tavoliAperti As Integer = 0
                                        Try
                                            Using conn As OleDbConnection = GetConnection()
                                                If conn IsNot Nothing Then
                                                    conn.Open()
                                                    Dim query As String = "SELECT DISTINCT numero FROM tavoli"
                                                    Using cmd As New OleDbCommand(query, conn)
                                                        Using reader As OleDbDataReader = cmd.ExecuteReader()
                                                            While reader.Read()
                                                                tavoliAperti += 1
                                                            End While
                                                        End Using
                                                    End Using
                                                Else
                                                    MessageBox.Show("Errore: Impossibile connettersi al database", "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                End If
                                            End Using
                                        Catch ex As Exception
                                            MessageBox.Show("Errore nel controllo tavoli: " & ex.Message, "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                            tavoliAperti = 0
                                        End Try
                                        
                                        ' Se ci sono tavoli aperti, chiedi conferma
                                        If tavoliAperti > 0 Then
                                            Dim result = MessageBox.Show($"Ci sono {tavoliAperti} tavoli ancora aperti nel database. Vuoi effettivamente chiudere il programma?", "Tavoli Aperti", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                                            If result = DialogResult.No Then
                                                Return
                                            End If
                                        End If
                                        
                                        Application.Exit()
                                    End Sub

        ' Rimuove le chiamate problematiche che causavano loop infinito di resize

        ' Evento per Cambia Prezzo
        AddHandler btnCambiaPrezzo.Click, AddressOf CambiaPrezzo_Click

        ' Evento per Raggruppa
        AddHandler btnRaggruppa.Click, AddressOf Raggruppa_Click

        ' Evento per Omaggio
        AddHandler btnOmaggio.Click, AddressOf Omaggio_Click

        ' Evento per Servizio
        AddHandler btnServizio.Click, AddressOf Servizio_Click

        ' Pannello tastierino rimosso - tutti i controlli aggiunti direttamente al form

        ' Applica subito il posizionamento corretto chiamando Form1_Resize
        Form1_Resize(Nothing, Nothing)

    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        Dim w As Integer = Me.ClientSize.Width
        Dim h As Integer = Me.ClientSize.Height

        ' Dichiarazioni delle variabili per il posizionamento dei bottoni categoria


        ' Proporzione 60% sinistra (bottoni), 40% destra (tabella)
        Dim leftW As Integer = CInt(w * 0.6)
        Dim rightW As Integer = w - leftW
        Dim margin As Integer = GetSpacing(0.01) ' 1% della dimensione minore per margine
        Dim borderSize As Integer = GetSpacing(0.007) ' 0.7% della dimensione minore per spessore bordi

        ' BORDI - PORTABILITÀ BASATA SU DIMENSIONI FORM
        bordoTop.Location = New Point(0, 0)
        bordoTop.Size = New Size(w, borderSize)
        bordoBottom.Location = New Point(0, h - borderSize)
        bordoBottom.Size = New Size(w, borderSize)
        bordoLeft.Location = New Point(0, 0)
        bordoLeft.Size = New Size(borderSize, h)
        bordoRight.Location = New Point(w - borderSize, 0)
        bordoRight.Size = New Size(borderSize, h)





        ' Area sinistra: tastierino e bottoni - Posizioni identiche alla seconda immagine
        ' Pannello tastierino rimosso - posizionamento diretto dei controlli

        ' Linee rosse di separazione (tutte spessore 7) - Posizioni identiche alla seconda immagine
        ' Calcola sepV2 prima di sepV1 per evitare dipendenze circolari
        sepV2.Location = New Point(GetXPosition(0.55), 0) ' 55.0% della larghezza del form (avvicinato ulteriormente a OK)
        sepV2.Size = New Size(borderSize, h)
        
        ' Calcola la nuova larghezza della sezione sinistra (fino alla posizione di sepV2)
        Dim nuovaLarghezzaSinistra As Integer = sepV2.Location.X
        
        ' Adatta la lunghezza delle righe orizzontali rosse alla posizione di sepV2 - PORTABILITÀ BASATA SU DIMENSIONI FORM
        sepH1.Location = New Point(0, GetYPosition(0.084)) ' 8.4% dell'altezza del form
        sepH1.Size = New Size(nuovaLarghezzaSinistra, borderSize)
        
        ' Calcola la posizione di sepH2 al 64% dell'altezza del form - PORTABILITÀ BASATA SU DIMENSIONI FORM
        Dim sepH2Y As Integer = GetYPosition(0.64) ' 64% dell'altezza del form
        sepH2.Location = New Point(0, sepH2Y)
        sepH2.Size = New Size(nuovaLarghezzaSinistra, borderSize)
        
        sepH3.Location = New Point(0, h - GetHeight(0.126)) ' 12.6% dell'altezza del form dal basso
        sepH3.Size = New Size(nuovaLarghezzaSinistra, borderSize)
        For Each p As Panel In {sepV1, sepV2, sepH1, sepH2, sepH3}
            p.BackColor = Color.Red
        Next

        ' Bottoni in alto a sinistra (TAVOLI, COMANDA, CHIUDI TAVOLO) - UNIFORMATI CON INIZIALIZZAZIONE
        ' Dimensioni uniformate con inizializzazione per evitare conflitti
        Dim btnTopW As Integer = GetWidth(0.135)  ' 13.5% della larghezza del form (UNIFORMATO con inizializzazione)
        Dim btnTopH As Integer = GetHeight(0.063) ' 6.3% dell'altezza del form (UNIFORMATO con inizializzazione)
        ' Calcola la posizione Y per centrare verticalmente i bottoni tra il bordo superiore (0) e la prima linea rossa (sepH1.Location.Y)
        ' Avvicina il tasto COMANDA del 35% in più alla prima linea orizzontale rossa
        Dim spazioDisponibileY As Integer = sepH1.Location.Y - 0 ' Spazio disponibile tra bordo superiore e prima linea rossa
        Dim yCentrato As Integer = (spazioDisponibileY - btnTopH) \ 2 ' Centra verticalmente i bottoni
        Dim yComandaAvvicinato As Integer = yCentrato + CInt((sepH1.Location.Y - yCentrato - btnTopH) * 0.35) ' Avvicina del 35% alla linea rossa
        ' Posizione TAVOLI uniformata con inizializzazione - 2% della dimensione minore
        btnTavoli.Location = New Point(GetSpacing(0.02), yCentrato)
        btnTavoli.Size = New Size(GetWidth(0.16), btnTopH) ' 16% della larghezza per uniformità
        ' Posizioni uniformate con inizializzazione
        Dim btnTopMargin As Integer = GetSpacing(0.02) ' 2% della dimensione minore (come nell'inizializzazione)
        Dim btnTopSpacing As Integer = GetSpacing(0.025) ' 2.5% della dimensione minore (come nell'inizializzazione)
        btnComanda.Location = New Point(GetXPosition(0.2), yComandaAvvicinato) ' 20% per centrare correttamente tra TAVOLI e CHIUDI TAVOLO
        btnComanda.Size = New Size(GetWidth(0.16), btnTopH) ' 16% della larghezza per uniformità
        btnChiudiTavolo.Location = New Point(GetXPosition(0.38), yCentrato) ' 38% per allineare il bordo destro con SCEGLI DA MENU
        btnChiudiTavolo.Size = New Size(GetWidth(0.16), btnTopH) ' 16% della larghezza per mostrare tutto il testo
        btnTavoli.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnComanda.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnChiudiTavolo.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        ' POSIZIONAMENTO sepV1 - PORTABILITÀ BASATA SU DIMENSIONI FORM
        ' Posizione fissa al 18% della larghezza del form per stabilità
        Dim sepV1X As Integer = CInt(w * 0.18) ' 18% della larghezza del form
        Dim sepV1Y As Integer = sepH1.Location.Y ' Stessa Y di sepH1
        Dim sepV1Height As Integer = sepH2.Location.Y - sepH1.Location.Y ' Altezza da sepH1 a sepH2
        Dim sepV1Width As Integer = borderSize ' Stesso spessore dei bordi

        sepV1.Location = New Point(sepV1X, sepV1Y)
        sepV1.Size = New Size(sepV1Width, sepV1Height)
        sepV1.Visible = True
        sepV1.BringToFront()

        ' Bottoni funzione tra sepH2 e sepH3, allineati con il bordo destro del tasto OK - Posizioni identiche alla seconda immagine
        ' Calcola la larghezza per allineare il bordo destro di OMAGGIO con quello di OK
        Dim xRightResize As Integer = CInt(w * 0.19) + 2 * (GetWidth(0.097) + GetSpacing(0.01)) + GetSpacing(0.005) ' xCat + 2 * (catW + colSpacing) + 5 convertito (aggiornato per xCat = 19%)
        Dim btnWrightResize As Integer = GetWidth(0.078) ' 7.8% della larghezza del form (150px su 1920px)
        ' Calcola la larghezza base dei bottoni ridotta del 10% per portabilità e aumentata del 5% + 2%
        Dim btnFunzW As Integer = CInt(Math.Max(GetWidth(0.102), ((xRightResize + btnWrightResize) - margin - 3 * margin) \ 4) * 0.9 * 1.05 * 1.02) ' Calcola larghezza ridotta del 10% + 5% + 2% (195px convertito in proporzioni)
        Dim btnFunzH As Integer = CInt((btnTopH * 2 + GetHeight(0.021)) * 0.9 * 1.05 * 1.02 * 1.05) ' Altezza ridotta del 10% + 5% + 2% + 5% (20px convertito in proporzioni)
        ' Calcola la spaziatura per mantenere RAGGRUPPA a sinistra e OMAGGIO allineato a destra (aumentata del 100% + 40% + 20% + 10% + 10%)
        Dim spazioTotaleDisponibile As Integer = (xRightResize + btnWrightResize) - margin ' Spazio totale disponibile
        Dim larghezzaTotaleBottoni As Integer = 4 * btnFunzW ' Larghezza totale dei 4 bottoni ridotti
        Dim spazioRimanente As Integer = spazioTotaleDisponibile - larghezzaTotaleBottoni ' Spazio rimanente per le 3 spaziature
        Dim btnFunzSpacing As Integer = (spazioRimanente \ 3) * 2 * 1.4 * 1.2 * 1.1 * 1.1 ' Distribuisce lo spazio rimanente in 3 parti uguali, raddoppia, aumenta del 40%, 20%, 10% e 10%
        
        ' Calcola le variabili per i bottoni della colonna OK (accessibili anche per OMAGGIO e ESCI)
        Dim btnWright As Integer = GetWidth(0.1) ' 10% della larghezza del form
        Dim xRight As Integer = xCat + 2 * (catW + colSpacing) + GetSpacing(0.005) ' 0.5% della dimensione minore per spaziatura
        
        ' Calcola il bordo destro del tasto OK per allineare OMAGGIO e ESCI
        Dim bordoDestroOK As Integer = xRight + btnWright ' Bordo destro del tasto OK per allineamenti
        
        Dim yFunzTop As Integer = sepH2.Location.Y + borderSize + GetSpacing(0.016) ' Spazio sopra (15px convertito in proporzioni)
        Dim yFunzBottom As Integer = sepH3.Location.Y - GetSpacing(0.016) ' Spazio sotto (15px convertito in proporzioni)
        Dim yFunz As Integer = yFunzTop + ((yFunzBottom - yFunzTop - btnFunzH) \ 2)
        btnRaggruppa.Location = New Point(margin, yFunz)
        btnRaggruppa.Size = New Size(btnFunzW, btnFunzH)
        ' Sposta SERVIZIO e SCONTO leggermente più a destra e riduci le distanze del 30% + 20% per SCONTO
        Dim spostamentoDestra As Integer = GetWidth(0.001) ' 0.1% della larghezza del form per portabilità
        Dim riduzioneDistanza As Integer = CInt(btnFunzSpacing * 0.3) ' 30% della spaziatura esistente
        Dim riduzioneExtraSconto As Integer = CInt(btnFunzSpacing * 0.2) ' 20% extra per SCONTO (10% + 10%)
        btnServizio.Location = New Point(margin + btnFunzW + btnFunzSpacing - riduzioneDistanza + spostamentoDestra, yFunz) ' Riduce distanza da RAGGRUPPA del 30%
        btnServizio.Size = New Size(btnFunzW, btnFunzH)
        btnSconto.Location = New Point(margin + 2 * (btnFunzW + btnFunzSpacing) - riduzioneDistanza - riduzioneExtraSconto + spostamentoDestra, yFunz) ' Riduce distanza da SERVIZIO del 50% (30% + 20%)
        btnSconto.Size = New Size(btnFunzW, btnFunzH)
        btnOmaggio.Location = New Point(bordoDestroOK - btnFunzW, yFunz) ' Allinea il bordo destro con OK
        btnOmaggio.Size = New Size(btnFunzW, btnFunzH)
        btnRaggruppa.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        btnServizio.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        btnSconto.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        btnOmaggio.Anchor = AnchorStyles.Left Or AnchorStyles.Top

        ' Bottoni MENU, STAMPA, ESCI in basso a sinistra - Allineati con il bordo destro del tasto OK - Posizioni identiche alla seconda immagine
        ' Calcola la larghezza per allineare il bordo destro di ESCI con quello di OK
        Dim xRightResizeMenu As Integer = CInt(w * 0.19) + 2 * (GetWidth(0.097) + GetSpacing(0.01)) + GetSpacing(0.005) ' xCat + 2 * (catW + colSpacing) + 5 convertito (aggiornato per xCat = 19%)
        Dim btnWrightResizeMenu As Integer = GetWidth(0.078) ' 7.8% della larghezza del form (150px su 1920px)
        Dim btnMenuW As Integer = Math.Max(GetWidth(0.135), ((xRightResizeMenu + btnWrightResizeMenu) - margin - 2 * margin) \ 3) ' Calcola larghezza per allineamento (260px convertito in proporzioni)
        Dim btnMenuH As Integer = GetHeight(0.074) ' 7.4% dell'altezza del form (70px su 950px)
        ' Calcola la posizione Y per centrare verticalmente i bottoni nel loro riquadro
        Dim areaBottoniH As Integer = h - sepH3.Location.Y - sepH3.Height - margin ' Altezza dell'area disponibile per i bottoni
        Dim yMenu As Integer = sepH3.Location.Y + sepH3.Height + (areaBottoniH - btnMenuH) \ 2 ' Centra verticalmente
        btnMenu.Location = New Point(margin, yMenu)
        btnMenu.Size = New Size(btnMenuW, btnMenuH)
        ' Centra STAMPA tra MENU ed ESCI
        Dim bordoDestroMenu As Integer = margin + btnMenuW ' Bordo destro di MENU
        Dim bordoSinistroEsci As Integer = bordoDestroOK - btnMenuW ' Bordo sinistro di ESCI
        Dim centroStampa As Integer = bordoDestroMenu + (bordoSinistroEsci - bordoDestroMenu) \ 2 ' Centro tra i due bottoni
        btnStampa.Location = New Point(centroStampa - btnMenuW \ 2, yMenu) ' Centra STAMPA
        btnStampa.Size = New Size(btnMenuW, btnMenuH)
        ' Allinea ESCI con il bordo destro del tasto OK
        btnEsci.Location = New Point(bordoDestroOK - btnMenuW, yMenu) ' Allinea il bordo destro con OK
        btnEsci.Size = New Size(btnMenuW, btnMenuH)
        btnMenu.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        btnStampa.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        btnEsci.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom

        ' Area destra: DataGridView - PORTABILITÀ BASATA SU DIMENSIONI FORM
        Dim sezioneDestraX As Integer = sepV2.Location.X + sepV2.Width + GetSpacing(0.01) ' 1% della dimensione minore per margine
        Dim sezioneDestraW As Integer = w - sezioneDestraX - GetSpacing(0.01) ' Larghezza sezione destra
        Dim dgvW As Integer = Math.Min(GetWidth(0.42), sezioneDestraW - 2 * GetSpacing(0.01)) ' 42% larghezza o massima disponibile (aumentato per sfruttare spazio aggiuntivo)
        Dim dgvX As Integer = sezioneDestraX + (sezioneDestraW - dgvW) \ 2 ' Centra orizzontalmente
        Dim dgvH As Integer = h - 2 * GetSpacing(0.01) - GetHeight(0.063) ' Altezza totale meno margini e spazio per label (mantenuto per compatibilità)
        Dim dgvY As Integer = GetYPosition(0.147) ' 14.7% dell'altezza del form (circa 140px su 950px)
        dgvOrdini.Location = New Point(dgvX, dgvY)
        dgvOrdini.Size = New Size(dgvW, dgvH)
        dgvOrdini.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        ' Label totale in basso a destra - PORTABILITÀ BASATA SU DIMENSIONI FORM
        If lblTotale IsNot Nothing AndAlso lblTotaleVal IsNot Nothing Then
            lblTotale.Location = New Point(GetXPosition(0.85), yMenu + btnMenuH - GetHeight(0.032)) ' 85% larghezza (più a destra)
            lblTotale.Size = New Size(GetWidth(0.06), GetHeight(0.032)) ' 6% larghezza e 3.2% altezza
            lblTotale.TextAlign = ContentAlignment.MiddleRight ' Forza allineamento a destra
            lblTotale.BringToFront() ' Porta in primo piano
            lblTotaleVal.Location = New Point(GetXPosition(0.91), yMenu + btnMenuH - GetHeight(0.032)) ' 91% larghezza (più a destra)
            lblTotaleVal.Size = New Size(GetWidth(0.06), GetHeight(0.032)) ' 6% larghezza e 3.2% altezza
            lblTotaleVal.TextAlign = ContentAlignment.MiddleRight ' Forza allineamento a destra
            lblTotaleVal.BringToFront() ' Porta in primo piano
        End If

        ' Ridisegna i controlli - Posizioni identiche alla seconda immagine
            For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Button Then
                ctrl.Invalidate()
                End If
            Next

        ' Aggiorna posizioni delle label del tavolo e ragione sociale - PORTABILITÀ BASATA SU DIMENSIONI FORM
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label Then
                If ctrl.Text = "TAVOLO n.°" Then
                    ' Calcola la posizione del bordo destro della DataGridView nel resize
                    Dim sezioneDestraXResize As Integer = sepV2.Location.X + sepV2.Width + GetSpacing(0.01) ' 1% della dimensione minore per margine
                    Dim sezioneDestraWResize As Integer = w - sezioneDestraXResize - GetSpacing(0.01) ' Larghezza sezione destra
                    Dim dgvWResize As Integer = Math.Min(GetWidth(0.42), sezioneDestraWResize - 2 * GetSpacing(0.01)) ' 42% larghezza o massima disponibile (aumentato per sfruttare spazio aggiuntivo)
                    Dim dgvXResize As Integer = sezioneDestraXResize + (sezioneDestraWResize - dgvWResize) \ 2 ' Centra orizzontalmente
                    Dim bordoDestroDGVResize As Integer = dgvXResize + dgvWResize ' Bordo destro della DataGridView

                    ctrl.Location = New Point(bordoDestroDGVResize - GetWidth(0.12), GetYPosition(0.09)) ' Bordo destro DGV - 12% larghezza, 9% altezza (leggermente più in basso)
                    ctrl.Size = New Size(GetWidth(0.08), GetHeight(0.04)) ' 8% larghezza, 4% altezza (dimensione originale)
                    DirectCast(ctrl, Label).TextAlign = ContentAlignment.BottomLeft ' Allineamento in basso a sinistra
                ElseIf ctrl.Text = "" AndAlso ctrl.BackColor = Color.FromArgb(255, 240, 220) Then ' Label numero tavolo
                    ' Calcola la posizione del bordo destro della DataGridView nel resize
                    Dim sezioneDestraXResize2 As Integer = sepV2.Location.X + sepV2.Width + GetSpacing(0.01) ' 1% della dimensione minore per margine
                    Dim sezioneDestraWResize2 As Integer = w - sezioneDestraXResize2 - GetSpacing(0.01) ' Larghezza sezione destra
                    Dim dgvWResize2 As Integer = Math.Min(GetWidth(0.42), sezioneDestraWResize2 - 2 * GetSpacing(0.01)) ' 42% larghezza o massima disponibile (aumentato per sfruttare spazio aggiuntivo)
                    Dim dgvXResize2 As Integer = sezioneDestraXResize2 + (sezioneDestraWResize2 - dgvWResize2) \ 2 ' Centra orizzontalmente
                    Dim bordoDestroDGVResize2 As Integer = dgvXResize2 + dgvWResize2 ' Bordo destro della DataGridView

                    ctrl.Location = New Point(bordoDestroDGVResize2 - GetWidth(0.04), GetYPosition(0.09)) ' Bordo destro DGV - 4% larghezza, 9% altezza (leggermente più in basso)
                    ctrl.Size = New Size(GetWidth(0.04), GetHeight(0.04)) ' 4% larghezza, 4% altezza (dimensione originale)
                    DirectCast(ctrl, Label).TextAlign = ContentAlignment.BottomRight ' Allineamento in basso a destra
                ElseIf ctrl Is lblIntestazione Then ' Ragione sociale
                    ' Calcola la posizione centrata nella sezione destra
                    Dim sezioneDestraInizioResize As Integer = sepV2.Location.X + sepV2.Width + GetSpacing(0.01) ' Dopo sepV2 + 1% margine
                    Dim sezioneDestraFineResize As Integer = w - GetSpacing(0.01) ' Fine form - 1% margine
                    Dim sezioneDestraLarghezzaResize As Integer = sezioneDestraFineResize - sezioneDestraInizioResize
                    Dim labelWidthResize As Integer = sezioneDestraLarghezzaResize - GetSpacing(0.02) ' Sfrutta tutto lo spazio della sezione destra meno 2% di margine
                    Dim labelXResize As Integer = sezioneDestraInizioResize + GetSpacing(0.01) ' 1% di margine dal bordo sinistro della sezione destra
                    ctrl.Location = New Point(labelXResize, GetYPosition(0.03)) ' Allineata a sinistra nella sezione destra, 3% altezza
                    ctrl.Size = New Size(labelWidthResize, GetHeight(0.04)) ' Larghezza dinamica, 4% altezza (sfrutta tutto lo spazio disponibile)
                End If
            End If
        Next

        ' Riposiziona i controlli del tastierino SOTTO LA PRIMA RIGA ORIZZONTALE - PORTABILITÀ BASATA SU DIMENSIONI FORM
        ' Pannello tastierino rimosso - posizionamento diretto dei controlli

        ' Dimensioni del tastierino numerico - UNIFORMATE CON INIZIALIZZAZIONE
        Dim keypadBtnW As Integer = GetWidth(0.045) ' 4.5% della larghezza del form (UNIFORMATO con btnW)
        Dim keypadBtnH As Integer = GetHeight(0.055) ' 5.5% dell'altezza del form (UNIFORMATO con btnH)

        ' Posizionamento diretto dei controlli del tastierino - UNIFORMATO CON INIZIALIZZAZIONE
        If True Then ' Sostituito controllo pannello con sempre vero
            ' Calcola la posizione X del tastierino per portabilità - UNIFORMATA A 2% COME TAVOLI
            Dim xBase As Integer = GetSpacing(0.02) ' 2% della dimensione minore (stesso valore di TAVOLI)

            ' Tastierino numerico con spaziatura uniformata - PORTABILITÀ BASATA SU DIMENSIONI FORM
            Dim keypadSpacing As Integer = GetSpacing(0.005) ' 0.5% della dimensione minore (UNIFORMATO con inizializzazione)

            ' Posizione Y sotto la prima riga orizzontale (sepH1) - PORTABILITÀ BASATA SU DIMENSIONI FORM
            Dim yTastierinoBase As Integer = GetYPosition(0.084) + GetSpacing(0.015) ' 8.4% + 1.5% spaziatura
            Dim yTastierinoNumerico As Integer = yTastierinoBase + keypadBtnH + GetSpacing(0.015) ' Sotto Cambia Prezzo

            ' Cambia Prezzo - POSIZIONATO SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITO
            btnCambiaPrezzo.Location = New Point(xBase, yTastierinoBase)
            Dim cambiaPrezzoW As Integer = CInt((2 * (keypadBtnW + keypadSpacing) + keypadBtnW) * 1.15) ' +15% larghezza
            Dim cambiaPrezzoH As Integer = CInt(keypadBtnH * 1.2) ' +20% altezza
            btnCambiaPrezzo.Size = New Size(cambiaPrezzoW, cambiaPrezzoH)

            ' Riga 1: 7,8,9 - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
            Dim keypadBtnIngranditoW As Integer = CInt(keypadBtnW * 1.15) ' +15% larghezza
            Dim keypadBtnIngranditoH As Integer = CInt(keypadBtnH * 1.2) ' +20% altezza
            If btnNumeri(7) IsNot Nothing Then 
                btnNumeri(7).Location = New Point(xBase, yTastierinoNumerico)
                btnNumeri(7).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(7))
            End If
            If btnNumeri(8) IsNot Nothing Then 
                btnNumeri(8).Location = New Point(xBase + keypadBtnIngranditoW + keypadSpacing, yTastierinoNumerico) ' UNIFORMATO: usa keypadBtnIngranditoW
                btnNumeri(8).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(8))
            End If
            If btnNumeri(9) IsNot Nothing Then 
                btnNumeri(9).Location = New Point(xBase + 2 * (keypadBtnIngranditoW + keypadSpacing), yTastierinoNumerico) ' UNIFORMATO: usa keypadBtnIngranditoW
                btnNumeri(9).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(9))
        End If

            ' Riga 2: 4,5,6 - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
            If btnNumeri(4) IsNot Nothing Then 
                btnNumeri(4).Location = New Point(xBase, yTastierinoNumerico + keypadBtnIngranditoH + keypadSpacing) ' UNIFORMATO: usa keypadBtnIngranditoH
                btnNumeri(4).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(4))
            End If
            If btnNumeri(5) IsNot Nothing Then 
                btnNumeri(5).Location = New Point(xBase + keypadBtnIngranditoW + keypadSpacing, yTastierinoNumerico + keypadBtnIngranditoH + keypadSpacing) ' UNIFORMATO: usa keypadBtnIngranditoW e keypadBtnIngranditoH
                btnNumeri(5).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(5))
            End If
            If btnNumeri(6) IsNot Nothing Then 
                btnNumeri(6).Location = New Point(xBase + 2 * (keypadBtnIngranditoW + keypadSpacing), yTastierinoNumerico + keypadBtnIngranditoH + keypadSpacing) ' UNIFORMATO: usa keypadBtnIngranditoW e keypadBtnIngranditoH
                btnNumeri(6).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(6))
            End If

            ' Riga 3: 1,2,3 - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
            If btnNumeri(1) IsNot Nothing Then 
                btnNumeri(1).Location = New Point(xBase, yTastierinoNumerico + 2 * (keypadBtnIngranditoH + keypadSpacing)) ' UNIFORMATO: usa keypadBtnIngranditoH
                btnNumeri(1).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(1))
            End If
            If btnNumeri(2) IsNot Nothing Then 
                btnNumeri(2).Location = New Point(xBase + keypadBtnIngranditoW + keypadSpacing, yTastierinoNumerico + 2 * (keypadBtnIngranditoH + keypadSpacing)) ' UNIFORMATO: usa keypadBtnIngranditoW e keypadBtnIngranditoH
                btnNumeri(2).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(2))
            End If
            If btnNumeri(3) IsNot Nothing Then 
                btnNumeri(3).Location = New Point(xBase + 2 * (keypadBtnIngranditoW + keypadSpacing), yTastierinoNumerico + 2 * (keypadBtnIngranditoH + keypadSpacing)) ' UNIFORMATO: usa keypadBtnIngranditoW e keypadBtnIngranditoH
                btnNumeri(3).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(3))
            End If

            ' Riga 4: virgola, 0 centrato sotto 1,2,3, Canc - POSIZIONATI SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITI
            If btnVirgola IsNot Nothing Then 
                btnVirgola.Location = New Point(xBase, yTastierinoNumerico + 3 * (keypadBtnIngranditoH + keypadSpacing)) ' UNIFORMATO: usa keypadBtnIngranditoH
                btnVirgola.Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnVirgola)
            End If
            If btnNumeri(0) IsNot Nothing Then 
                btnNumeri(0).Location = New Point(xBase + keypadBtnIngranditoW + keypadSpacing, yTastierinoNumerico + 3 * (keypadBtnIngranditoH + keypadSpacing)) ' UNIFORMATO: usa keypadBtnIngranditoW e keypadBtnIngranditoH
                btnNumeri(0).Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnNumeri(0))
            End If
            If btnCanc IsNot Nothing Then 
                btnCanc.Location = New Point(xBase + 2 * (keypadBtnIngranditoW + keypadSpacing), yTastierinoNumerico + 3 * (keypadBtnIngranditoH + keypadSpacing)) ' UNIFORMATO: usa keypadBtnIngranditoW e keypadBtnIngranditoH
                btnCanc.Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
                ApplyKeypad3DStyle(btnCanc)
            End If

            ' Frecce - POSIZIONATE SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITE
            Dim yFrecceBase As Integer = yTastierinoNumerico + 4 * (keypadBtnIngranditoH + keypadSpacing) + GetSpacing(0.009) ' 0.9% della dimensione minore per distanza - UNIFORMATO: usa keypadBtnIngranditoH
            Dim larghezzaFrecce As Integer = 2 * keypadBtnIngranditoW + GetSpacing(0.019) ' 1.9% della dimensione minore per spaziatura tra frecce - UNIFORMATO: usa keypadBtnIngranditoW
            Dim xFrecceBase As Integer = xBase + (2 * (keypadBtnIngranditoW + keypadSpacing) + keypadBtnIngranditoW - larghezzaFrecce) \ 2 ' UNIFORMATO: usa keypadBtnIngranditoW
            If btnSu IsNot Nothing Then
                btnSu.Location = New Point(xFrecceBase, yFrecceBase)
                btnSu.Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
            End If
            If btnGiu IsNot Nothing Then
                btnGiu.Location = New Point(xFrecceBase + keypadBtnIngranditoW + GetSpacing(0.019), yFrecceBase) ' 1.9% della dimensione minore per spaziatura - UNIFORMATO: usa keypadBtnIngranditoW
                btnGiu.Size = New Size(keypadBtnIngranditoW, keypadBtnIngranditoH)
            End If

            ' Cancella Rigo - POSIZIONATO SOTTO LA PRIMA RIGA ORIZZONTALE - INGRANDITO E SPOSTATO IN BASSO
            If btnCancellaRigo IsNot Nothing Then
                btnCancellaRigo.Location = New Point(xBase, yTastierinoNumerico + 5 * (keypadBtnIngranditoH + keypadSpacing) + GetSpacing(0.025)) ' 2.5% della dimensione minore per spaziatura aumentata - UNIFORMATO: usa keypadBtnIngranditoH
                Dim cancellaRigoW As Integer = CInt((2 * (keypadBtnW + keypadSpacing) + keypadBtnW) * 1.15) ' +15% larghezza
                Dim cancellaRigoH As Integer = CInt(keypadBtnH * 1.2) ' +20% altezza
                btnCancellaRigo.Size = New Size(cancellaRigoW, cancellaRigoH)
            End If
        End If

        ' Riposiziona i bottoni delle categorie (pietanze) - PORTABILITÀ BASATA SU DIMENSIONI FORM
        If btnCategorie.Count > 0 Then
            ' Posizioni specifiche per ogni bottone
            Dim posizioniBottoni = {
                New Point(xCat, yCat),                    ' coperti
                New Point(xCat + catW + colSpacing, yCat), ' frutta
                New Point(xCat, yCat + catH + rowSpacing), ' antipasti
                New Point(xCat + catW + colSpacing, yCat + catH + rowSpacing), ' acqua min.
                New Point(xCat, yCat + 2 * (catH + rowSpacing)), ' primi
                New Point(xCat + catW + colSpacing, yCat + 2 * (catH + rowSpacing)), ' birra
                New Point(xCat, yCat + 3 * (catH + rowSpacing)), ' secondi
                New Point(xCat + catW + colSpacing, yCat + 3 * (catH + rowSpacing)), ' vini
                New Point(xCat, yCat + 4 * (catH + rowSpacing)), ' contorni
                New Point(xCat + catW + colSpacing, yCat + 4 * (catH + rowSpacing)), ' liquori
                New Point(xCat, yCat + 5 * (catH + rowSpacing)), ' pizza
                New Point(xCat + catW + colSpacing, yCat + 5 * (catH + rowSpacing)), ' bevande
                New Point(xCat, yCat + 6 * (catH + rowSpacing)), ' formaggio
                New Point(xCat + catW + colSpacing, yCat + 6 * (catH + rowSpacing))  ' bar
            }

            ' Posiziona i bottoni categoria
            For idx As Integer = 0 To Math.Min(btnCategorie.Count - 1, posizioniBottoni.Length - 1)
                btnCategorie(idx).Location = posizioniBottoni(idx)
                btnCategorie(idx).Size = New Size(catW, catH)
            Next
        End If

        ' Riposiziona i bottoni verdi/beige a destra - PORTABILITÀ BASATA SU DIMENSIONI FORM (10% LARGHEZZA, 8% ALTEZZA +15%)
        If btnScegliDaMenu IsNot Nothing AndAlso btnASceltaLibera IsNot Nothing AndAlso btnPastoCompleto IsNot Nothing AndAlso btnOK IsNot Nothing Then
            ' Calcola l'altezza aggiuntiva come l'altezza del bottone "bar" diviso 4
            Dim extraH As Integer = catH \ 4
            Dim btnHright As Integer = CInt((GetHeight(0.08) + extraH) * 1.25) ' 8% dell'altezza del form + extra + 25% (aumentato per più altezza
            Dim yRight As Integer = yCat

            ' Spaziatura ridotta per i tasti della colonna OK per avvicinare il tasto OK alla linea
            Dim okSpacing As Integer = GetSpacing(0.012) ' 1.2% della dimensione minore (aggiustato per mantenere posizione originale)

            btnScegliDaMenu.Location = New Point(xRight, yRight)
            btnScegliDaMenu.Size = New Size(btnWright, btnHright)
            btnASceltaLibera.Location = New Point(xRight, yRight + 1 * (btnHright + okSpacing))
            btnASceltaLibera.Size = New Size(btnWright, btnHright)
            btnPastoCompleto.Location = New Point(xRight, yRight + 2 * (btnHright + okSpacing))
            btnPastoCompleto.Size = New Size(btnWright, btnHright)
            btnOK.Location = New Point(xRight, yRight + 3 * (btnHright + okSpacing))
            btnOK.Size = New Size(btnWright, btnHright)
        End If
    End Sub

    Private Sub btnEsci_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub

    Public Shared Function GetConnection() As System.Data.OleDb.OleDbConnection
        Try
            ' Percorso fisso del database in C:\rist_22
            Dim dbPath As String = "C:\rist_22\mio_menu_22.accdb"
            
            ' Verifica se il file esiste
            If Not System.IO.File.Exists(dbPath) Then
                MessageBox.Show("Database non trovato nel percorso:" & vbCrLf &
                              "C:\rist_22\mio_menu_22.accdb" & vbCrLf &
                              "Assicurati che il file mio_menu_22.accdb sia presente in C:\rist_22\.",
                              "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End If
            
            ' Stringa di connessione
            Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & dbPath & ";"
            
            ' Crea e restituisce la connessione
            Dim conn As New System.Data.OleDb.OleDbConnection(connString)
            Return conn
        Catch ex As Exception
            MessageBox.Show("Errore nella connessione al database: " & ex.Message, 
                           "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ' Funzione di test per verificare la connessione
    Private Function TestConnection() As Boolean
        Try
            Using conn As System.Data.OleDb.OleDbConnection = GetConnection()
                If conn Is Nothing Then Return False
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Test connessione fallito: " & ex.Message, "Errore Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' Funzione per eseguire query di lettura
    Private Function ExecuteQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As System.Data.OleDb.OleDbConnection = GetConnection()
            Using cmd As New System.Data.OleDb.OleDbCommand(query, conn)
                If parameters IsNot Nothing Then
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                End If
                conn.Open()
                Using adapter As New System.Data.OleDb.OleDbDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' Funzione per eseguire query di modifica (INSERT, UPDATE, DELETE)
    Private Function ExecuteNonQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Integer
        Using conn As System.Data.OleDb.OleDbConnection = GetConnection()
            Using cmd As New System.Data.OleDb.OleDbCommand(query, conn)
                If parameters IsNot Nothing Then
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                End If
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ' Funzione per ottenere un singolo valore
    Private Function ExecuteScalar(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Object
        Using conn As System.Data.OleDb.OleDbConnection = GetConnection()
            Using cmd As New System.Data.OleDb.OleDbCommand(query, conn)
                If parameters IsNot Nothing Then
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                End If
                conn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ' Funzioni di database ottimizzate
    Private Function SalvaOrdine(numeroTavolo As Integer, dataOra As DateTime, totale As Decimal) As Integer
        Return ExecuteNonQuery("INSERT INTO Ordini (NumeroTavolo, DataOra, Totale) VALUES (?, ?, ?)",
                             New Dictionary(Of String, Object) From {{"@NumeroTavolo", numeroTavolo}, {"@DataOra", dataOra}, {"@Totale", totale}})
    End Function

    Private Function GetOrdiniTavolo(numeroTavolo As Integer) As DataTable
        Return ExecuteQuery("SELECT * FROM Ordini WHERE NumeroTavolo = ? ORDER BY DataOra DESC",
                          New Dictionary(Of String, Object) From {{"@NumeroTavolo", numeroTavolo}})
    End Function

    Private Function GetTotaleTavolo(numeroTavolo As Integer) As Decimal
        Dim result = ExecuteScalar("SELECT SUM(Totale) FROM Ordini WHERE NumeroTavolo = ?",
                                  New Dictionary(Of String, Object) From {{"@NumeroTavolo", numeroTavolo}})
        Return If(result IsNot DBNull.Value, Convert.ToDecimal(result), 0D)
    End Function

    Public ReadOnly Property SepV2Left As Integer
        Get
            Return sepV2.Left
        End Get
    End property

    Public Sub AggiornaTavolo(numeroTavolo As String)
        ' Trova e aggiorna la label del numero tavolo
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label Then
                Dim lbl = DirectCast(ctrl, Label)
                If lbl.BorderStyle = BorderStyle.Fixed3D Then
                    lbl.Text = numeroTavolo
                    Exit For
                End If
            End If
        Next
        
        ' Carica i dati dal database
        CaricaDatiTavolo(numeroTavolo)
    End Sub

    Private Sub CaricaDatiTavolo(numeroTavolo As String)
        Try
            ' Pulisci i dati originali
            datiOriginaliTavolo.Clear()
            
            ' Carica i dati dal database
            Dim dati As New List(Of (String, String, String, Decimal))
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim query As String = "SELECT [quantità], descrizione, prezzo FROM tavoli WHERE numero = ?"
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@numero", numeroTavolo)
                    conn.Open()
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read() AndAlso dati.Count < NUMERO_RIGHE_TABELLA
                            Dim quantita As String = reader("quantità").ToString()
                            Dim descrizione As String = reader("descrizione").ToString()
                            Dim prezzoRaw As String = reader("prezzo").ToString()
                            ' Rimuovo simbolo euro e spazi, sostituisco virgola con punto
                            Dim prezzoPulito As String = prezzoRaw.Replace("€", "").Replace(" ", "").Replace(",", ".")
                            Dim prezzoNum As Decimal = 0
                            Decimal.TryParse(prezzoPulito, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, prezzoNum)
                            Dim quantitaNum As Decimal = 0
                            Decimal.TryParse(quantita, Globalization.NumberStyles.Any, Globalization.CultureInfo.InvariantCulture, quantitaNum)
                            Dim totale As Decimal

                            ' Se la descrizione contiene "servizio", il totale è il prezzo stesso e la quantità è "•"
                            If descrizione.ToLower().Contains("servizio") OrElse descrizione.ToLower().Contains("sconto") Then
                                totale = prezzoNum
                                quantita = "•"
                            Else
                                ' Per gli altri articoli, calcola il totale standard
                                totale = quantitaNum * prezzoNum
                            End If
                            
                            ' Formatta il prezzo per la visualizzazione in euro
                            Dim prezzoFormattato As String = prezzoNum.ToString("F2") & " €"
                            dati.Add((quantita, descrizione, prezzoFormattato, totale))
                            
                            ' Salva i dati originali
                            datiOriginaliTavolo.Add((quantita, descrizione, prezzoFormattato))
                        End While
                    End Using
                End Using
            End Using
            ' Scrivi i dati nelle prime righe della griglia
            For i = 0 To NUMERO_RIGHE_TABELLA - 1
                If i < dati.Count Then
                    dgvOrdini.Rows(i).Cells(0).Value = dati(i).Item1
                    dgvOrdini.Rows(i).Cells(1).Value = dati(i).Item2
                    dgvOrdini.Rows(i).Cells(2).Value = dati(i).Item3
                    dgvOrdini.Rows(i).Cells(3).Value = dati(i).Item4.ToString("F2") & " €"
                Else
                    For c = 0 To 3
                        dgvOrdini.Rows(i).Cells(c).Value = ""
                    Next
                End If
            Next
            ' Calcola e aggiorna il totale generale
            Dim totaleGenerale As Decimal = dati.Sum(Function(x) x.Item4)
            If lblTotaleVal IsNot Nothing Then
                lblTotaleVal.Text = totaleGenerale.ToString("F2") & " €"
            End If
            ' Sposta la cella attiva sotto l'ultima riga con dati
            SpostaCellaAttiva()
        Catch ex As Exception
            ' In caso di errore, lascia la griglia invariata
        End Try
    End Sub

    ' Metodo per spostare la cella attiva sotto l'ultima riga con dati
    Public Sub SpostaCellaAttiva()
        Dim ultimaRigaConDati As Integer = -1
        ' Trova l'ultima riga con almeno un dato
        For i As Integer = 0 To NUMERO_RIGHE_TABELLA - 1
            Dim haDati As Boolean = False
            For c As Integer = 0 To 3
                If Not String.IsNullOrEmpty(dgvOrdini.Rows(i).Cells(c).Value?.ToString()) Then
                    haDati = True
                    Exit For
                End If
            Next
            If haDati Then
                ultimaRigaConDati = i
            End If
        Next
        ' Sposta la cella attiva sotto l'ultima riga con dati (prima colonna)
        If ultimaRigaConDati >= 0 AndAlso ultimaRigaConDati < NUMERO_RIGHE_TABELLA - 1 Then
            dgvOrdini.CurrentCell = dgvOrdini.Rows(ultimaRigaConDati + 1).Cells(0)
        ElseIf ultimaRigaConDati = -1 Then
            ' Se non ci sono dati, posiziona sulla prima riga
            dgvOrdini.CurrentCell = dgvOrdini.Rows(0).Cells(0)
        End If
        ' Rimuove la selezione azzurra mantenendo la cella attiva
        dgvOrdini.ClearSelection()
    End Sub

    Private Sub CalcolaTotaleGenerale()
        Dim totale As Decimal = 0
        For Each row As DataGridViewRow In dgvOrdini.Rows
            If row.Cells(3).Value IsNot Nothing AndAlso Decimal.TryParse(row.Cells(3).Value.ToString().Replace("€", "").Trim(), Nothing) Then
                totale += Convert.ToDecimal(row.Cells(3).Value.ToString().Replace("€", "").Trim())
            End If
        Next
        
        ' Aggiorna la label del totale
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label AndAlso ctrl.Text = "0" AndAlso ctrl.Font.Bold Then
                DirectCast(ctrl, Label).Text = totale.ToString("F2") & " €"
                Exit For
            End If
        Next
    End Sub

    ' Eventi per tastierino numerico e bottoni categoria
    Private Sub TastoNumerico_Click(sender As Object, e As EventArgs)
        If Not TavoloAperto() Then
            MessageBox.Show("Apri prima un tavolo!", "Tavolo Richiesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim valoreAttuale As String = If(dgvOrdini.CurrentCell.Value IsNot Nothing, dgvOrdini.CurrentCell.Value.ToString(), "")
            
            ' Se Cambia Prezzo è attivo, gestisce solo la colonna prezzo
            If cambiaPrezzoAttivo Then
                ' Permette massimo 6 cifre per il prezzo (es. 999,99)
                If valoreAttuale.Length < 6 Then
                    dgvOrdini.CurrentCell.Value = valoreAttuale & DirectCast(sender, Button).Text
                End If
            ElseIf dgvOrdini.CurrentCell.ColumnIndex = 0 Then
                ' Permette massimo 3 cifre per la quantità
            If valoreAttuale.Length < 3 Then
                dgvOrdini.CurrentCell.Value = valoreAttuale & DirectCast(sender, Button).Text
                End If
            End If
        End If
    End Sub

    Private Sub TastoCanc_Click(sender As Object, e As EventArgs)
        If Not TavoloAperto() Then
            MessageBox.Show("Apri prima un tavolo!", "Tavolo Richiesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        If dgvOrdini.CurrentCell IsNot Nothing Then
            ' Se Cambia Prezzo è attivo, gestisce solo la colonna prezzo
            If cambiaPrezzoAttivo Then
                dgvOrdini.CurrentCell.Value = ""
            ElseIf dgvOrdini.CurrentCell.ColumnIndex = 0 Then
            dgvOrdini.CurrentCell.Value = ""
            End If
        End If
    End Sub

    Private Sub BottoneCategoria_Click(sender As Object, e As EventArgs)
        If Not TavoloAperto() Then
            MessageBox.Show("Apri prima un tavolo!", "Tavolo Richiesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        ' Controllo se la cella della colonna quantità è vuota
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim rigaCorrente As Integer = dgvOrdini.CurrentCell.RowIndex
            Dim quantita As String = dgvOrdini.Rows(rigaCorrente).Cells(0).Value?.ToString()
            If String.IsNullOrEmpty(quantita) Then
                MessageBox.Show("Inserisci prima la quantità!", "Quantità Richiesta", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If
        
        If dgvOrdini.CurrentCell IsNot Nothing Then
            ' Disabilito temporaneamente l'evento CellValueChanged per evitare il passaggio automatico
            RemoveHandler dgvOrdini.CellValueChanged, AddressOf DgvOrdini_CellValueChanged
            
            Dim rigaCorrente As Integer = dgvOrdini.CurrentCell.RowIndex
            Dim descrizione As String = DirectCast(sender, Button).Text
            
            ' Sposto sempre nella colonna Descrizione della riga corrente
            dgvOrdini.CurrentCell = dgvOrdini.Rows(rigaCorrente).Cells(1)
            ' Scrivo la descrizione nella colonna Descrizione
            dgvOrdini.CurrentCell.Value = descrizione
            
            ' Carico il prezzo dal database e calcolo il totale
            CaricaPrezzoECalcolaTotale(rigaCorrente, descrizione)
            
            ' Rimuovo la selezione azzurra mantenendo la cella attiva
            dgvOrdini.ClearSelection()
            
            ' Riabilito l'evento CellValueChanged
            AddHandler dgvOrdini.CellValueChanged, AddressOf DgvOrdini_CellValueChanged
        End If
    End Sub

    Private Sub CaricaPrezzoECalcolaTotale(riga As Integer, descrizione As String)
        Try
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim query As String = "SELECT prezzo FROM primi WHERE tasti = ?"
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@tasti", descrizione)
                    conn.Open()
                    Dim prezzoObj = cmd.ExecuteScalar()
                    If prezzoObj IsNot Nothing AndAlso prezzoObj IsNot DBNull.Value Then
                        Dim prezzo As Decimal = Convert.ToDecimal(prezzoObj)
                        dgvOrdini.Rows(riga).Cells(2).Value = prezzo.ToString("F2") & " €"
                        
                        ' Calcolo totale se c'è una quantità
                        Dim quantitaStr As String = dgvOrdini.Rows(riga).Cells(0).Value?.ToString()
                        If Not String.IsNullOrEmpty(quantitaStr) AndAlso Decimal.TryParse(quantitaStr, Nothing) Then
                            Dim quantita As Decimal = Convert.ToDecimal(quantitaStr)
                            Dim totale As Decimal = quantita * prezzo
                            dgvOrdini.Rows(riga).Cells(3).Value = totale.ToString("F2") & " €"
                            AggiornaTotaleGenerale()
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Gestione silenziosa degli errori
        End Try
    End Sub

    Private Sub CalcolaTotaleRiga(riga As Integer)
        Try
            Dim quantitaStr As String = dgvOrdini.Rows(riga).Cells(0).Value?.ToString()
            Dim prezzoStr As String = dgvOrdini.Rows(riga).Cells(2).Value?.ToString()
            
            If Not String.IsNullOrEmpty(quantitaStr) AndAlso Not String.IsNullOrEmpty(prezzoStr) Then
                Dim quantita As Decimal = 0
                Decimal.TryParse(quantitaStr, quantita)
                Dim prezzoPulito As String = prezzoStr.Replace("€", "").Trim()
                Dim prezzo As Decimal = 0
                Decimal.TryParse(prezzoPulito, prezzo)
                
                If quantita > 0 AndAlso prezzo > 0 Then
                    Dim totale As Decimal = quantita * prezzo
                    dgvOrdini.Rows(riga).Cells(3).Value = totale.ToString("F2") & " €"
                    AggiornaTotaleGenerale()
                End If
            End If
        Catch ex As Exception
            ' Gestione silenziosa degli errori
        End Try
    End Sub

    ' Funzione per mostrare messaggi di status
    Private Sub ShowStatusMessage(message As String, statusType As Integer)
        Try
            ' Cerca la label di status (se esiste)
            Dim statusLabel As Label = Nothing
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is Label AndAlso ctrl.Name = "lblStatus" Then
                    statusLabel = DirectCast(ctrl, Label)
                    Exit For
                End If
            Next

            ' Se non esiste, creala
            If statusLabel Is Nothing Then
                statusLabel = New Label()
                statusLabel.Name = "lblStatus"
                statusLabel.AutoSize = False
                ' Dimensione rettangolare centrata
                Dim labelWidth As Integer = GetWidth(0.2) ' 20% della larghezza
                Dim labelHeight As Integer = GetHeight(0.1) ' 10% dell'altezza
                statusLabel.Size = New Size(labelWidth, labelHeight)
                ' Posizione a destra, nel centro della tabella
                Dim tableCenterX As Integer = dgvOrdini.Location.X + (dgvOrdini.Width \ 2)
                Dim tableCenterY As Integer = dgvOrdini.Location.Y + (dgvOrdini.Height \ 2)
                Dim statusX As Integer = tableCenterX - (labelWidth \ 2)
                Dim statusY As Integer = tableCenterY - (labelHeight \ 2)
                statusLabel.Location = New Point(statusX, statusY)
                statusLabel.Font = New Font("Microsoft Sans Serif", 16, FontStyle.Bold)
                statusLabel.ForeColor = Color.Black
                statusLabel.TextAlign = ContentAlignment.MiddleCenter
                statusLabel.BorderStyle = BorderStyle.FixedSingle
                statusLabel.BackColor = Color.White
                statusLabel.Visible = True
                Me.Controls.Add(statusLabel)
                statusLabel.BringToFront()
            End If

            ' Ripristina le dimensioni originali e imposta il messaggio
            Dim originalWidth As Integer = GetWidth(0.2) ' 20% della larghezza
            Dim originalHeight As Integer = GetHeight(0.1) ' 10% dell'altezza
            statusLabel.Size = New Size(originalWidth, originalHeight)
            
            ' Ripristina la posizione originale
            Dim tableCenterX2 As Integer = dgvOrdini.Location.X + (dgvOrdini.Width \ 2)
            Dim tableCenterY2 As Integer = dgvOrdini.Location.Y + (dgvOrdini.Height \ 2)
            Dim statusX2 As Integer = tableCenterX2 - (originalWidth \ 2)
            Dim statusY2 As Integer = tableCenterY2 - (originalHeight \ 2)
            statusLabel.Location = New Point(statusX2, statusY2)
            
            statusLabel.Text = message
            statusLabel.Visible = True
            Select Case statusType
                Case 0 ' Success
                    statusLabel.ForeColor = Color.Green
                    statusLabel.BackColor = Color.LightGreen
                Case 1 ' Error
                    statusLabel.ForeColor = Color.White
                    statusLabel.BackColor = Color.Red
                Case 2 ' Info
                    statusLabel.ForeColor = Color.Blue
                    statusLabel.BackColor = Color.LightBlue
                Case 3 ' Warning
                    statusLabel.ForeColor = Color.Orange
                    statusLabel.BackColor = Color.LightYellow
            End Select

            ' Timer per nascondere il messaggio dopo 2 secondi con dissolvenza
            Static timerStatus As Timer = Nothing
            Static fadeTimer As Timer = Nothing
            
            If timerStatus Is Nothing Then
                timerStatus = New Timer()
                timerStatus.Interval = 500
                AddHandler timerStatus.Tick, Sub()
                                               ' Inizia l'effetto di dissolvenza
                                               If fadeTimer Is Nothing Then
                                                   fadeTimer = New Timer()
                                                   fadeTimer.Interval = 50
                                                   Dim originalSize As Size = statusLabel.Size
                                                   Dim originalOpacity As Double = 1.0
                                                   Dim stepCount As Integer = 0
                                                   Dim totalSteps As Integer = 20
                                                   
                                                   AddHandler fadeTimer.Tick, Sub()
                                                                              stepCount += 1
                                                                              Dim progress As Double = stepCount / totalSteps
                                                                              Dim newOpacity As Double = 1.0 - progress
                                                                              Dim scaleFactor As Double = 1.0 - (progress * 0.3)
                                                                              
                                                                              ' Rimpicciolisce e sfuma
                                                                              Dim newWidth As Integer = CInt(originalSize.Width * scaleFactor)
                                                                              Dim newHeight As Integer = CInt(originalSize.Height * scaleFactor)
                                                                              statusLabel.Size = New Size(newWidth, newHeight)
                                                                              
                                                                              ' Centra durante il rimpicciolimento
                                                                              Dim centerX As Integer = dgvOrdini.Location.X + (dgvOrdini.Width \ 2)
                                                                              Dim centerY As Integer = dgvOrdini.Location.Y + (dgvOrdini.Height \ 2)
                                                                              Dim newX As Integer = centerX - (newWidth \ 2)
                                                                              Dim newY As Integer = centerY - (newHeight \ 2)
                                                                              statusLabel.Location = New Point(newX, newY)
                                                                              
                                                                              If stepCount >= totalSteps Then
                                                                                  statusLabel.Visible = False
                                                                                  fadeTimer.Stop()
                                                                                  fadeTimer.Dispose()
                                                                                  fadeTimer = Nothing
                                                                              End If
                                                                          End Sub
                                               End If
                                               fadeTimer.Start()
                                               timerStatus.Stop()
                                           End Sub
            End If

            statusLabel.Visible = True
            statusLabel.BringToFront()
            ' Porta lo status bar al livello più alto possibile
            Me.Controls.SetChildIndex(statusLabel, 0)
            timerStatus.Start()

        Catch ex As Exception
            ' Fallback al MessageBox se c'è errore
            MessageBox.Show("Errore in ShowStatusMessage: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub AggiornaTotaleGenerale()
        Dim totale As Decimal = 0
        For Each row As DataGridViewRow In dgvOrdini.Rows
            Dim totaleStr As String = row.Cells(3).Value?.ToString()
            If Not String.IsNullOrEmpty(totaleStr) Then
                Dim valorePulito As String = totaleStr.Replace("€", "").Trim()
                If Decimal.TryParse(valorePulito, Nothing) Then
                    totale += Convert.ToDecimal(valorePulito)
                End If
            End If
        Next
        If lblTotaleVal IsNot Nothing Then
            lblTotaleVal.Text = totale.ToString("F2") & " €"
        End If
    End Sub

    Private Sub DgvOrdini_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            ' Calcola totale se cambia la quantità (colonna 0)
            If e.ColumnIndex = 0 Then
                CalcolaTotaleRiga(e.RowIndex)
            End If
            
            ' Non spostare se Cambia Prezzo è attivo o se sto scrivendo nella colonna Quantità
            If Not cambiaPrezzoAttivo AndAlso e.ColumnIndex <> 0 Then
                SpostaCellaAttiva()
            End If
        End If
    End Sub

    Private Sub BottoneOK_Click(sender As Object, e As EventArgs)
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim rigaCorrente As Integer = dgvOrdini.CurrentCell.RowIndex
            ' Controlla se la riga è completa (ha quantità, descrizione e prezzo)
            Dim quantita As String = dgvOrdini.Rows(rigaCorrente).Cells(0).Value?.ToString()
            Dim descrizione As String = dgvOrdini.Rows(rigaCorrente).Cells(1).Value?.ToString()
            Dim prezzo As String = dgvOrdini.Rows(rigaCorrente).Cells(2).Value?.ToString()
            
            If Not String.IsNullOrEmpty(quantita) AndAlso Not String.IsNullOrEmpty(descrizione) AndAlso Not String.IsNullOrEmpty(prezzo) Then
                ' Riga completa, vai alla riga successiva se non siamo all'ultima
                If rigaCorrente < NUMERO_RIGHE_TABELLA - 1 Then
                    dgvOrdini.CurrentCell = dgvOrdini.Rows(rigaCorrente + 1).Cells(0)
                    dgvOrdini.ClearSelection()
                End If
            Else
                ' Riga incompleta, mostra avviso
                MessageBox.Show("Completa prima la riga corrente con quantità, descrizione e prezzo.", "Riga Incompleta", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub BottoneScegliDaMenu_Click(sender As Object, e As EventArgs)
        ' Implementa la logica per aprire il form del menu dinamico
        Dim frmMenuDinamico As New Form4(Me)
        If frmMenuDinamico.DatiDisponibili Then
            frmMenuDinamico.ShowDialog()
        End If
    End Sub

    ' Funzione per verificare se c'è un tavolo aperto
    Private Function TavoloAperto() As Boolean
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label AndAlso DirectCast(ctrl, Label).BorderStyle = BorderStyle.Fixed3D Then
                Return Not String.IsNullOrEmpty(ctrl.Text?.ToString().Trim())
            End If
        Next
        Return False
    End Function

    Private Function CiSonoVariazioni() As Boolean
        Try
            ' Confronta con i dati attuali nella tabella
            Dim datiAttuali As New List(Of (String, String, String))
            For Each row As DataGridViewRow In dgvOrdini.Rows
                Dim quantita As String = If(row.Cells(0).Value?.ToString(), "")
                Dim descrizione As String = If(row.Cells(1).Value?.ToString(), "")
                Dim prezzo As String = If(row.Cells(2).Value?.ToString(), "")
                
                If Not String.IsNullOrEmpty(quantita) OrElse Not String.IsNullOrEmpty(descrizione) OrElse Not String.IsNullOrEmpty(prezzo) Then
                    datiAttuali.Add((quantita, descrizione, prezzo))
                End If
            Next
            
            ' Se non ci sono dati attuali, non ci sono variazioni
            If datiAttuali.Count = 0 Then Return False
            
            ' Se ci sono dati attuali ma nessun dato originale, ci sono variazioni
            If datiOriginaliTavolo.Count = 0 Then Return True
            
            ' Se il numero di righe è diverso, ci sono variazioni
            If datiOriginaliTavolo.Count <> datiAttuali.Count Then Return True
            
            ' Confronta ogni riga
            For i As Integer = 0 To datiAttuali.Count - 1
                If i >= datiOriginaliTavolo.Count OrElse 
                   datiOriginaliTavolo(i).Item1 <> datiAttuali(i).Item1 OrElse 
                   datiOriginaliTavolo(i).Item2 <> datiAttuali(i).Item2 OrElse 
                   datiOriginaliTavolo(i).Item3 <> datiAttuali(i).Item3 Then
                    Return True
                End If
            Next
            
            Return False
            
        Catch ex As Exception
            ' In caso di errore, assume che ci siano variazioni per sicurezza
            Return True
        End Try
    End Function

    Private Sub SalvaDatiTavolo()
        Try
            ' Ottieni il numero del tavolo dalla label
            Dim numeroTavolo As String = ""
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is Label AndAlso DirectCast(ctrl, Label).BorderStyle = BorderStyle.Fixed3D Then
                    numeroTavolo = ctrl.Text?.ToString().Trim()
                    Exit For
                End If
            Next
            If String.IsNullOrEmpty(numeroTavolo) Then
                ShowStatusMessage("⚠ Nessun tavolo aperto", 3)
                Return
            End If

            ' --- LEGGI IL VALORE ATTUALE DI COMANDA PRIMA DEL DELETE ---
            Dim valoreComanda As String = ""
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim selectQuery As String = "SELECT Comanda FROM tavoli WHERE numero = ?"
                Using cmd As New OleDbCommand(selectQuery, conn)
                    cmd.Parameters.AddWithValue("@numero", numeroTavolo)
                    conn.Open()
                    Dim val = cmd.ExecuteScalar()
                    If val IsNot Nothing AndAlso Not IsDBNull(val) Then
                        valoreComanda = val.ToString()
                    End If
                End Using
            End Using
            ' ----------------------------------------------------------

            ' Prima elimina i dati esistenti per questo tavolo
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim deleteQuery As String = "DELETE FROM tavoli WHERE numero = ?"
                Using cmd As New OleDbCommand(deleteQuery, conn)
                    cmd.Parameters.AddWithValue("@numero", numeroTavolo)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Poi inserisci i nuovi dati, mantenendo il campo Comanda
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim insertQuery As String = "INSERT INTO tavoli (numero, quantità, descrizione, prezzo, Comanda) VALUES (?, ?, ?, ?, ?)"
                Using cmd As New OleDbCommand(insertQuery, conn)
                    conn.Open()
                    datiOriginaliTavolo.Clear()
                    For Each row As DataGridViewRow In dgvOrdini.Rows
                        Dim quantita As String = row.Cells(0).Value?.ToString()
                        Dim descrizione As String = row.Cells(1).Value?.ToString()
                        Dim prezzo As String = row.Cells(2).Value?.ToString()
                        If Not String.IsNullOrEmpty(quantita) OrElse Not String.IsNullOrEmpty(descrizione) OrElse Not String.IsNullOrEmpty(prezzo) Then
                            cmd.Parameters.Clear()
                            cmd.Parameters.AddWithValue("@numero", numeroTavolo)
                            Dim quantitaNum As Integer = 0
                            Integer.TryParse(quantita, quantitaNum)
                            cmd.Parameters.AddWithValue("@quantità", quantitaNum)
                            cmd.Parameters.AddWithValue("@descrizione", If(descrizione, ""))
                            cmd.Parameters.AddWithValue("@prezzo", If(prezzo, ""))
                            cmd.Parameters.AddWithValue("@Comanda", valoreComanda)
                            cmd.ExecuteNonQuery()
                            datiOriginaliTavolo.Add((If(quantita, ""), If(descrizione, ""), If(prezzo, "")))
                        End If
                    Next
                End Using
            End Using
            ShowStatusMessage("✓ Dati salvati con successo", 0)
        Catch ex As Exception
            ShowStatusMessage("✗ Errore durante il salvataggio: " & ex.Message, 1)
        End Try
    End Sub

    Private Sub ChiudiTavolo()
        Try
            ' Ottieni il numero del tavolo dalla label
            Dim numeroTavolo As String = ""
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is Label AndAlso DirectCast(ctrl, Label).BorderStyle = BorderStyle.Fixed3D Then
                    numeroTavolo = ctrl.Text?.ToString().Trim()
                    Exit For
                End If
            Next
            
            If String.IsNullOrEmpty(numeroTavolo) Then Return
            
            ' Cancella i dati dal database
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim deleteQuery As String = "DELETE FROM tavoli WHERE numero = ?"
                Using cmd As New OleDbCommand(deleteQuery, conn)
                    cmd.Parameters.AddWithValue("@numero", numeroTavolo)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            
            ' Pulisci la tabella
            For i = 0 To NUMERO_RIGHE_TABELLA - 1
                For c = 0 To 3
                    dgvOrdini.Rows(i).Cells(c).Value = ""
                Next
            Next
            
            ' Pulisci i dati originali
            datiOriginaliTavolo.Clear()
            
            ' Pulisci la label del numero tavolo
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is Label AndAlso DirectCast(ctrl, Label).BorderStyle = BorderStyle.Fixed3D Then
                    ctrl.Text = ""
                    Exit For
                End If
            Next
            
            ' Azzera il totale
            If lblTotaleVal IsNot Nothing Then
                lblTotaleVal.Text = "0,00 €"
            End If
            
            ShowStatusMessage("✓ Tavolo " & numeroTavolo & " chiuso con successo", 0)
            
        Catch ex As Exception
            ShowStatusMessage("✗ Errore durante la chiusura del tavolo: " & ex.Message, 1)
        End Try
    End Sub

    ' Funzioni per i bottoni freccia
    Private Sub FrecciaSu_Click(sender As Object, e As EventArgs)
        If dgvOrdini.CurrentCell IsNot Nothing AndAlso dgvOrdini.CurrentCell.RowIndex > 0 Then
            dgvOrdini.CurrentCell = dgvOrdini.Rows(dgvOrdini.CurrentCell.RowIndex - 1).Cells(dgvOrdini.CurrentCell.ColumnIndex)
            dgvOrdini.ClearSelection()
        End If
    End Sub

    Private Sub FrecciaGiu_Click(sender As Object, e As EventArgs)
        If dgvOrdini.CurrentCell IsNot Nothing AndAlso dgvOrdini.CurrentCell.RowIndex < NUMERO_RIGHE_TABELLA - 1 Then
            dgvOrdini.CurrentCell = dgvOrdini.Rows(dgvOrdini.CurrentCell.RowIndex + 1).Cells(dgvOrdini.CurrentCell.ColumnIndex)
            dgvOrdini.ClearSelection()
        End If
    End Sub

    Private Sub CancellaRigo_Click(sender As Object, e As EventArgs)
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim rigaCorrente As Integer = dgvOrdini.CurrentCell.RowIndex
            
            ' Cancella la riga corrente
            For c = 0 To 3
                dgvOrdini.Rows(rigaCorrente).Cells(c).Value = ""
            Next
            
            ' Compatta le righe successive
            For r As Integer = rigaCorrente To NUMERO_RIGHE_TABELLA - 2
                For c As Integer = 0 To 3
                    dgvOrdini.Rows(r).Cells(c).Value = dgvOrdini.Rows(r + 1).Cells(c).Value
                Next
            Next
            
            ' Cancella l'ultima riga
            For c As Integer = 0 To 3
                dgvOrdini.Rows(NUMERO_RIGHE_TABELLA - 1).Cells(c).Value = ""
            Next
            
            ' Aggiorna il totale generale
            AggiornaTotaleGenerale()
            
            ' Sposta la cella attiva sotto l'ultima riga con dati
            SpostaCellaAttiva()
        End If
    End Sub

    Private Sub Raggruppa_Click(sender As Object, e As EventArgs)
        ' Raccoglie tutti i dati non vuoti
        Dim datiRighe As New List(Of (Integer, String, String, String, String))
        For r As Integer = 0 To NUMERO_RIGHE_TABELLA - 1
            Dim quantita As String = dgvOrdini.Rows(r).Cells(0).Value?.ToString()
            Dim descrizione As String = dgvOrdini.Rows(r).Cells(1).Value?.ToString()
            Dim prezzo As String = dgvOrdini.Rows(r).Cells(2).Value?.ToString()
            Dim totale As String = dgvOrdini.Rows(r).Cells(3).Value?.ToString()
            
            If Not String.IsNullOrEmpty(descrizione) Then
                datiRighe.Add((r, quantita, descrizione, prezzo, totale))
            End If
        Next
        
        ' Raggruppa per descrizione
        Dim raggruppati As New Dictionary(Of String, (String, String, String))
        For Each dato In datiRighe
            Dim descrizione As String = dato.Item3
            If raggruppati.ContainsKey(descrizione) Then
                ' Somma le quantità
                Dim quantitaEsistente As Integer = 0
                Integer.TryParse(raggruppati(descrizione).Item1, quantitaEsistente)
                Dim quantitaNuova As Integer = 0
                Integer.TryParse(dato.Item2, quantitaNuova)
                Dim quantitaTotale As Integer = quantitaEsistente + quantitaNuova
                
                raggruppati(descrizione) = (quantitaTotale.ToString(), descrizione, dato.Item4)
            Else
                raggruppati(descrizione) = (dato.Item2, descrizione, dato.Item4)
            End If
        Next
        
        ' Svuota la tabella
        For r As Integer = 0 To NUMERO_RIGHE_TABELLA - 1
            For c As Integer = 0 To 3
                dgvOrdini.Rows(r).Cells(c).Value = ""
            Next
        Next
        
        ' Inserisce i dati raggruppati
        Dim riga As Integer = 0
        For Each item In raggruppati.Values
            If riga < NUMERO_RIGHE_TABELLA Then
                dgvOrdini.Rows(riga).Cells(0).Value = item.Item1
                dgvOrdini.Rows(riga).Cells(1).Value = item.Item2
                dgvOrdini.Rows(riga).Cells(2).Value = item.Item3
                
                ' Calcola il totale
                Dim quantita As Integer = 0
                Integer.TryParse(item.Item1, quantita)
                Dim prezzoStr As String = item.Item3.Replace("€", "").Trim()
                Dim prezzo As Decimal = 0
                Decimal.TryParse(prezzoStr, prezzo)
                Dim totale As Decimal = quantita * prezzo
                dgvOrdini.Rows(riga).Cells(3).Value = totale.ToString("F2") & " €"
                
                riga += 1
            End If
        Next
        
        ' Aggiorna il totale generale
        AggiornaTotaleGenerale()
        
        ' Sposta la cella attiva
        SpostaCellaAttiva()
    End Sub

    Private Sub CambiaPrezzo_Click(sender As Object, e As EventArgs)
        If Not cambiaPrezzoAttivo Then
            ' Attiva la modalità cambio prezzo
            cambiaPrezzoAttivo = True
            btnCambiaPrezzo.Text = "CONFERMA CAMBIA PREZZO"
            btnCambiaPrezzo.BackColor = Color.Red
            
            ' Sposta la cella attiva nella colonna prezzo
            If dgvOrdini.CurrentCell IsNot Nothing Then
                dgvOrdini.CurrentCell = dgvOrdini.Rows(dgvOrdini.CurrentCell.RowIndex).Cells(2)
                dgvOrdini.ClearSelection()
            End If
        Else
            ' Conferma il cambio prezzo
            cambiaPrezzoAttivo = False
            btnCambiaPrezzo.Text = "CAMBIA PREZZO"
            btnCambiaPrezzo.BackColor = Color.FromArgb(0, 200, 0)
            
            ' Ricalcola il totale della riga
            If dgvOrdini.CurrentCell IsNot Nothing Then
                Dim riga As Integer = dgvOrdini.CurrentCell.RowIndex
                Dim quantitaStr As String = dgvOrdini.Rows(riga).Cells(0).Value?.ToString()
                Dim prezzoStr As String = dgvOrdini.Rows(riga).Cells(2).Value?.ToString()
                
                If Not String.IsNullOrEmpty(quantitaStr) AndAlso Not String.IsNullOrEmpty(prezzoStr) Then
                    Dim quantita As Decimal = 0
                    Decimal.TryParse(quantitaStr, quantita)
                    Dim prezzoPulito As String = prezzoStr.Replace("€", "").Trim()
                    Dim prezzo As Decimal = 0
                    Decimal.TryParse(prezzoPulito, prezzo)
                    Dim totale As Decimal = quantita * prezzo
                    dgvOrdini.Rows(riga).Cells(3).Value = totale.ToString("F2") & " €"
                    
                    ' Aggiorna il totale generale
                    AggiornaTotaleGenerale()
                End If
            End If
        End If
    End Sub

    Private Sub Omaggio_Click(sender As Object, e As EventArgs)
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = dgvOrdini.CurrentCell.RowIndex
            Dim descrizione As String = dgvOrdini.Rows(riga).Cells(1).Value?.ToString()
            
            If Not String.IsNullOrEmpty(descrizione) Then
                ' Aggiunge "(omaggio)" in corsivo alla descrizione
                dgvOrdini.Rows(riga).Cells(1).Value = descrizione & " (omaggio)"
                
                ' Azzera prezzo e totale scrivendo 0,00 €
                dgvOrdini.Rows(riga).Cells(2).Value = "0,00 €"
                dgvOrdini.Rows(riga).Cells(3).Value = "0,00 €"
                
                ' Sposta la cella attiva nella prima colonna vuota
                SpostaCellaAttiva()
                
                ' Aggiorna il totale generale
                AggiornaTotaleGenerale()
            End If
        End If
    End Sub
    
    ' Evento per Servizio
    Private Sub Servizio_Click(sender As Object, e As EventArgs)
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = dgvOrdini.CurrentCell.RowIndex
            
            ' Calcola il 10% del totale generale
            Dim totaleGenerale As Decimal = 0
            For Each row As DataGridViewRow In dgvOrdini.Rows
                Dim totaleStr As String = row.Cells(3).Value?.ToString()
                If Not String.IsNullOrEmpty(totaleStr) Then
                    Dim valorePulito As String = totaleStr.Replace("€", "").Trim()
                    If Decimal.TryParse(valorePulito, Nothing) Then
                        totaleGenerale += Convert.ToDecimal(valorePulito)
                    End If
                End If
            Next
            
            Dim servizio As Decimal = totaleGenerale * 0.1D
            
            ' Inserisce automaticamente il simbolo "•" nella quantità
            dgvOrdini.Rows(riga).Cells(0).Value = "•"
            
            ' Scrive "servizio (10%)" nella descrizione
            dgvOrdini.Rows(riga).Cells(1).Value = "servizio (10%)"
            
            ' Aggiorna prezzo e totale con il valore del servizio
            dgvOrdini.Rows(riga).Cells(2).Value = servizio.ToString("F2") & " €"
            dgvOrdini.Rows(riga).Cells(3).Value = servizio.ToString("F2") & " €"
            
            ' Sposta la cella attiva nella prima colonna vuota
            SpostaCellaAttiva()
            
            ' Aggiorna il totale generale
            AggiornaTotaleGenerale()
        End If
    End Sub
    
    ' Evento per Sconto
    Private Sub Sconto_Click(sender As Object, e As EventArgs)
        If Not TavoloAperto() Then
            MessageBox.Show("Apri prima un tavolo!", "Tavolo Richiesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim frmSconto As New Form5(Me)
            frmSconto.ShowDialog()
        End If
    End Sub
    
    ' Evento per A SCELTA LIBERA
    Private Sub BottoneASceltaLibera_Click(sender As Object, e As EventArgs)
        If Not TavoloAperto() Then
            MessageBox.Show("Apri prima un tavolo!", "Tavolo Richiesto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        If dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = dgvOrdini.CurrentCell.RowIndex
            Dim descrizione As String = dgvOrdini.Rows(riga).Cells(1).Value?.ToString()
            
            If Not String.IsNullOrEmpty(descrizione) Then
                Dim descNorm As String = descrizione.Trim().ToLower()
                If descNorm.Contains("primi") Then
                    Dim frmSceltaLibera As New Form6(Me)
                    frmSceltaLibera.ShowDialog()
                ElseIf descNorm = "pizza" Then
                    Dim frmPizza As New FormPizza(Me)
                    frmPizza.ShowDialog()
                Else
                    MessageBox.Show("La cella descrizione deve contenere 'primi' o essere 'pizza' per utilizzare questa funzione!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        End If
    End Sub



    Private Sub Comanda_Click(sender As Object, e As EventArgs)
        If Not comandaAttivo Then
            ' Cambia caption da "COMANDA" a " CONTO "
            btnComanda.Text = " CONTO "
            
            ' Disabilita AutoSizeColumnsMode per controllare manualmente le larghezze
            dgvOrdini.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            
            ' Allarga la colonna descrizione della somma delle colonne prezzo e totale
            Dim larghezzaPrezzo As Integer = dgvOrdini.Columns(2).Width
            Dim larghezzaTotale As Integer = dgvOrdini.Columns(3).Width
            Dim larghezzaAggiuntiva As Integer = larghezzaPrezzo + larghezzaTotale
            
            ' Salva la larghezza originale e applica la nuova
            larghezzaDescrizioneOriginale = dgvOrdini.Columns("DESCRIZIONE").Width
            dgvOrdini.Columns("DESCRIZIONE").Width = larghezzaDescrizioneOriginale + larghezzaAggiuntiva
            
            ' Riduce le colonne prezzo e totale a 0 per "nasconderle"
            dgvOrdini.Columns(2).Width = 0
            dgvOrdini.Columns(3).Width = 0
            
            comandaAttivo = True
        Else
            ' Ripristina caption da "CONTO" a "COMANDA"
            btnComanda.Text = "COMANDA"
            
            ' Ripristina le larghezze originali
            dgvOrdini.Columns("DESCRIZIONE").Width = larghezzaDescrizioneOriginale
            dgvOrdini.Columns(2).Width = 100
            dgvOrdini.Columns(3).Width = 100
            
            ' Riabilita AutoSizeColumnsMode per il layout normale
            dgvOrdini.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            
            comandaAttivo = False
        End If
    End Sub

    Private Sub CaricaRagioneSocialeAsync()
        ' Carica la ragione sociale dal database in modo asincrono
        Task.Run(Sub()
                     Try
                         Using conn As OleDb.OleDbConnection = GetConnection()
                             If conn IsNot Nothing Then
                                 Dim query As String = "SELECT [Ragione Sociale] FROM Anagrafica WHERE [Ragione Sociale] IS NOT NULL AND [Ragione Sociale] <> ''"
                                 Using cmd As New OleDb.OleDbCommand(query, conn)
                                     conn.Open()
                                     Dim result = cmd.ExecuteScalar()
                                     Dim ragioneSociale As String = If(result?.ToString(), "Ristorante")
                                     
                                     If Me.InvokeRequired Then
                                         Me.Invoke(Sub() lblIntestazione.Text = ragioneSociale)
                                     Else
                                         lblIntestazione.Text = ragioneSociale
                                     End If
                                 End Using
                             End If
                         End Using
                     Catch ex As Exception
                         If Me.InvokeRequired Then
                             Me.Invoke(Sub() lblIntestazione.Text = "Ristorante")
                         Else
                             lblIntestazione.Text = "Ristorante"
                         End If
                     End Try
                 End Sub)
    End Sub
    


End Class
