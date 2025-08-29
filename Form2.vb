Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization

Public Class Form2
    ' ===== FUNZIONI PER PORTABILITÀ BASATA SU PERCENTUALI =====

    ''' <summary>
    ''' Calcola le dimensioni del form quando è massimizzato
    ''' </summary>
    Private Function GetFormMaximizedSize() As Size
        Return Screen.PrimaryScreen.WorkingArea.Size
    End Function

    ''' <summary>
    ''' Calcola una larghezza come percentuale della larghezza del form massimizzato
    ''' </summary>
    Private Function GetWidth(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Width * percentage)
    End Function

    ''' <summary>
    ''' Calcola un'altezza come percentuale dell'altezza del form massimizzato
    ''' </summary>
    Private Function GetHeight(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Height * percentage)
    End Function

    ''' <summary>
    ''' Calcola uno spacing come percentuale della larghezza del form massimizzato
    ''' </summary>
    Private Function GetSpacing(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Width * percentage)
    End Function

    ' --- Controlli ---
    Private dgvMenu As New DataGridView()
    Private btnChiudi As New Button()
    Private btnColonnaPrecedente As New Button()
    Private btnColonnaSuccessiva As New Button()
    Private bottoniLaterali As New List(Of Button)()
    
    ' Tastiera virtuale integrata

    Private pnlTastiera As Panel
    Private isTastieraVisible As Boolean = False
    Private isNumericMode As Boolean = False
    Private isShiftMode As Boolean = False
    Private tastieraWidth As Integer
    Private tastieraHeight As Integer
    Private tastieraX As Integer
    Private tastieraY As Integer
    Private isDraggingKeyboard As Boolean = False
    Private dragOffset As Point
    Private enteredByKeyboard As Boolean = False
    Private lastCaretPos As Integer = -1
    Private selectAllOnEdit As Boolean = False
    Private moveCaretToEndOnEdit As Boolean = False

    ' --- Gestione colonne visibili ---
    Private colStart As Integer = 0 ' Indice della prima colonna visibile
    Private Const NUM_COLONNE_VISIBILI As Integer = 5  ' Modificato da 4 a 5 per includere la colonna 4

    Private Sub Apply3DStyle(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        ' (RIMOSSO effetto 3D: nessuna modifica colore, nessun padding)
        ' Non aggiungere eventi MouseDown/MouseUp
        AddHandler btn.Paint, AddressOf Button_Paint
    End Sub

    Private Sub Button_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics

        ' Bottone base (nessun margine per lasciare spazio all'ombra)
        g.FillRectangle(New SolidBrush(btn.BackColor), New Rectangle(0, 0, btn.Width, btn.Height))

        ' Bordo chiaro su tutti i lati
        Using borderPen As New Pen(Color.LightGray, 1)
            g.DrawRectangle(borderPen, 0, 0, btn.Width - 1, btn.Height - 1)
        End Using

        ' Ombra scura e più spessa su destro e basso (fino al bordo)
        Using shadowPen As New Pen(Color.FromArgb(180, 60, 60, 60), 6)
            ' Bordo destro
            g.DrawLine(shadowPen, btn.Width - 1, 0, btn.Width - 1, btn.Height - 1)
            ' Bordo inferiore
            g.DrawLine(shadowPen, 0, btn.Height - 1, btn.Width - 1, btn.Height - 1)
        End Using

        ' Testo centrato
        g.DrawString(btn.Text, btn.Font, New SolidBrush(btn.ForeColor),
                    New Rectangle(0, 0, btn.Width, btn.Height),
                    New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
    End Sub

    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        ' (RIMOSSO: nessuna azione)
    End Sub

    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        ' (RIMOSSO: nessuna azione)
    End Sub

    ' Metodo comune per applicare l'ombra ai bordi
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

    Public Sub New()
        InitializeComponent()
        Me.Text = "MENU **"
        Me.Size = New Size(GetWidth(0.8), GetHeight(0.9)) ' 80% larghezza, 90% altezza dello schermo
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(200, 0, 0) ' Sfondo rosso come nella foto
        ' Ripristino il colore del testo della barra in alto al valore di default
        ' (rimuovo o commento Me.ForeColor = Color.White)
        InitializeLayout()
        ' All'apertura non attivare alcuna cella della griglia
        AddHandler Me.Shown, AddressOf Form2_Shown
    End Sub

    Private Sub InitializeLayout()
        ' --- Bottoni laterali ---
        Dim nomiBottoni = {"setta", "tastiera e antipasti", "primi", "pizze", "secondi e contorni", "vini e bevande", "bar", "stampa"}
        Dim yBtn As Integer = GetHeight(0.028) ' 30px convertito in proporzione
        For Each nome In nomiBottoni
            Dim btn As New Button With {
                .Text = nome,
                .Location = New Point(GetWidth(0.010), yBtn), ' 20px convertito in proporzione
                .Size = New Size(GetWidth(0.120), GetHeight(0.065)), ' 170x55 convertito in proporzione corretta
                .BackColor = Color.FromArgb(255, 180, 60),  ' Arancione più chiaro
                .Font = New Font("Arial", GetSpacing(0.006), FontStyle.Bold) ' 11px convertito in proporzione
            }
            Apply3DStyle(btn)
            If nome = "tastiera e antipasti" Then
                AddHandler btn.Click, Sub()
                                          For i = 0 To dgvMenu.Columns.Count - 1
                                              dgvMenu.Columns(i).Visible = (i <= 4)  ' Mostra ID (0) e le 4 colonne successive
                                          Next
                                          AdattaLarghezzaDataGridView()
                                      End Sub
            ElseIf nome = "primi" Then
                AddHandler btn.Click, Sub()
                                          For i = 0 To dgvMenu.Columns.Count - 1
                                              dgvMenu.Columns(i).Visible = (i = 0 OrElse (i >= 5 AndAlso i <= 10))
                                          Next
                                          AdattaLarghezzaDataGridView()
                                      End Sub
            ElseIf nome = "pizze" Then
                AddHandler btn.Click, Sub()
                                          For i = 0 To dgvMenu.Columns.Count - 1
                                              dgvMenu.Columns(i).Visible = (i = 0 OrElse (i >= 11 AndAlso i <= 14))
                                          Next
                                          AdattaLarghezzaDataGridView()
                                      End Sub
            ElseIf nome = "secondi e contorni" Then
                AddHandler btn.Click, Sub()
                                          For i = 0 To dgvMenu.Columns.Count - 1
                                              dgvMenu.Columns(i).Visible = (i = 0 OrElse (i >= 15 AndAlso i <= 18))
                                          Next
                                          AdattaLarghezzaDataGridView()
                                      End Sub
            ElseIf nome = "vini e bevande" Then
                AddHandler btn.Click, Sub()
                                          For i = 0 To dgvMenu.Columns.Count - 1
                                              dgvMenu.Columns(i).Visible = (i = 0 OrElse (i >= 19 AndAlso i <= 22))
                                          Next
                                          AdattaLarghezzaDataGridView()
                                      End Sub
            ElseIf nome = "bar" Then
                AddHandler btn.Click, Sub()
                                          For i = 0 To dgvMenu.Columns.Count - 1
                                              dgvMenu.Columns(i).Visible = (i = 0 OrElse (i >= 23 AndAlso i <= 24))
                                          Next
                                          AdattaLarghezzaDataGridView()
                                      End Sub
            End If
            Me.Controls.Add(btn)
            bottoniLaterali.Add(btn)
            yBtn += GetHeight(0.095) ' 90px convertito in proporzione corretta (aumentato)
        Next

        ' --- DataGridView centrale ---
        ' Calcolo dimensioni e posizione centrata tra bordo destro colonna tasti e bordo destro form
        Dim dgvWidth As Integer = CInt(Me.ClientSize.Width * 0.75)  ' 75% della larghezza della form (aumentato da 65%)
        Dim dgvHeight As Integer = CInt(Me.ClientSize.Height * 0.80) ' 80% dell'altezza della form (aumentato da 75%)
        
        ' Calcolo bordo destro della colonna dei tasti in percentuali
        Dim margineColonna As Integer = CInt(Me.ClientSize.Width * 0.015)  ' 1.5% margine
        Dim larghezzaBottoni As Integer = CInt(Me.ClientSize.Width * 0.13)  ' 13% larghezza bottoni
        Dim bordoDestroColonnaTasti As Integer = margineColonna + larghezzaBottoni
        ' Calcolo spazio disponibile tra bordo destro colonna tasti e bordo destro form
        Dim spazioDisponibile As Integer = Me.ClientSize.Width - bordoDestroColonnaTasti
        ' Calcolo posizione X per centrare la tabella nello spazio disponibile
        Dim dgvX As Integer = bordoDestroColonnaTasti + (spazioDisponibile - dgvWidth) \ 2
        Dim dgvY As Integer = CInt(Me.ClientSize.Height * 0.05)     ' 5% dall'alto
        
        dgvMenu.Location = New Point(dgvX, dgvY)
        dgvMenu.Size = New Size(dgvWidth, dgvHeight)
        dgvMenu.RowHeadersVisible = False
        dgvMenu.AllowUserToAddRows = False
        dgvMenu.AllowUserToDeleteRows = False
        dgvMenu.ReadOnly = True
        dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMenu.MultiSelect = False
        dgvMenu.ScrollBars = ScrollBars.Both
        dgvMenu.BackgroundColor = Color.FromArgb(255, 255, 180) ' Giallino
        dgvMenu.DefaultCellStyle.BackColor = Color.White ' Riga pari bianca
        dgvMenu.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 255, 180) ' Riga dispari giallino
        dgvMenu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(144, 238, 144) ' Intestazione verde chiaro
        dgvMenu.EnableHeadersVisualStyles = False
        dgvMenu.EditMode = DataGridViewEditMode.EditOnEnter
        ' Elimina l'effetto blu di selezione visiva impostando i colori di selezione uguali allo sfondo/testo
        dgvMenu.DefaultCellStyle.SelectionBackColor = dgvMenu.DefaultCellStyle.BackColor
        dgvMenu.DefaultCellStyle.SelectionForeColor = dgvMenu.DefaultCellStyle.ForeColor
        dgvMenu.RowsDefaultCellStyle.SelectionBackColor = dgvMenu.DefaultCellStyle.BackColor
        dgvMenu.RowsDefaultCellStyle.SelectionForeColor = dgvMenu.DefaultCellStyle.ForeColor
        dgvMenu.AlternatingRowsDefaultCellStyle.SelectionBackColor = dgvMenu.AlternatingRowsDefaultCellStyle.BackColor
        dgvMenu.AlternatingRowsDefaultCellStyle.SelectionForeColor = dgvMenu.DefaultCellStyle.ForeColor
        dgvMenu.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvMenu.ColumnHeadersDefaultCellStyle.BackColor
        dgvMenu.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvMenu.ColumnHeadersDefaultCellStyle.ForeColor
        Me.Controls.Add(dgvMenu)
        AddHandler dgvMenu.EditingControlShowing, AddressOf dgvMenu_EditingControlShowing

        ' --- Bottoni per scorrere le colonne ---
        btnColonnaPrecedente.Text = "<"
        btnColonnaPrecedente.Size = New Size(GetWidth(0.030), GetHeight(0.045)) ' 40x40 convertito in proporzione corretta
        btnColonnaPrecedente.Location = New Point(dgvMenu.Left - GetWidth(0.035), dgvMenu.Top + dgvMenu.Height \ 2 - GetHeight(0.015)) ' 50px e 20px convertiti in proporzione (aumentato)
        btnColonnaPrecedente.BackColor = Color.FromArgb(255, 140, 0)  ' Arancione iniziale
        Apply3DStyle(btnColonnaPrecedente)
        AddHandler btnColonnaPrecedente.Click, AddressOf MostraColonnePrecedenti
        Me.Controls.Add(btnColonnaPrecedente)

        btnColonnaSuccessiva.Text = ">"
        btnColonnaSuccessiva.Size = New Size(GetWidth(0.030), GetHeight(0.045)) ' 40x40 convertito in proporzione corretta
        btnColonnaSuccessiva.Location = New Point(dgvMenu.Right + GetWidth(0.010), dgvMenu.Top + dgvMenu.Height \ 2 - GetHeight(0.015)) ' 10px e 20px convertiti in proporzione (aumentato)
        btnColonnaSuccessiva.BackColor = Color.FromArgb(255, 140, 0)  ' Arancione iniziale
        Apply3DStyle(btnColonnaSuccessiva)
        AddHandler btnColonnaSuccessiva.Click, AddressOf MostraColonneSuccessive
        Me.Controls.Add(btnColonnaSuccessiva)

        ' --- Bottone CHIUDI ---
        btnChiudi.Text = "CHIUDI"
        btnChiudi.Size = New Size(GetWidth(0.096), GetHeight(0.066)) ' 120x45 convertito in proporzione corretta (+20%)
        btnChiudi.Location = New Point(Me.ClientSize.Width - GetWidth(0.120), Me.ClientSize.Height - GetHeight(0.085)) ' 150px e 70px convertiti in proporzione (aumentato ulteriormente)
        btnChiudi.BackColor = Color.FromArgb(255, 140, 0)  ' Arancione iniziale
        btnChiudi.Font = New Font("Arial", GetSpacing(0.007), FontStyle.Bold) ' 14px convertito in proporzione
        Apply3DStyle(btnChiudi)
        AddHandler btnChiudi.Click, AddressOf SalvaEChiudi
        Me.Controls.Add(btnChiudi)

        ' --- Carica dati e colonne ---
        CaricaDatiMenu()
        MostraColonne()

        ' Applica l'ombra alla DataGridView
        ApplyShadowToControl(dgvMenu)
        CreaIconaTastieraVirtuale()
    End Sub

    Private Sub Form2_Shown(sender As Object, e As EventArgs)
        ' Apri senza alcuna cella attiva
        dgvMenu.ClearSelection()
        dgvMenu.CurrentCell = Nothing
        ' Sposta il focus fuori dalla griglia (sul pulsante tastiera in alto)
        If Me.Controls.Count > 0 Then
            Me.Controls(0).Focus()
        Else
            Me.Focus()
        End If
    End Sub

    Private Sub CaricaDatiMenu()
        Dim query As String = "SELECT * FROM primi"
        Using conn As OleDbConnection = Form1.GetConnection()
            Dim adapter As New OleDbDataAdapter(query, conn)
            Dim builder As New OleDbCommandBuilder(adapter)
            Dim table As New DataTable()
            adapter.Fill(table)

            ' Recupero il formato originale delle colonne dal database
            Dim schemaTable As DataTable
            Using cmd As New OleDbCommand(query, conn)
                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader(CommandBehavior.SchemaOnly)
                    schemaTable = reader.GetSchemaTable()
                End Using
                conn.Close()
            End Using

            dgvMenu.DataSource = table

            ' Nascondo inizialmente tutte le colonne
            For Each col As DataGridViewColumn In dgvMenu.Columns
                col.Visible = False
            Next

            ' Mostro la colonna ID e le prime 4 colonne (indici da 0 a 4)
            For i = 0 To 4
                If i < dgvMenu.Columns.Count Then
                    dgvMenu.Columns(i).Visible = True
                End If
            Next

            ' Adatta la larghezza di tutte le colonne
            For Each col As DataGridViewColumn In dgvMenu.Columns
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            Next

            ' Trova la larghezza della colonna "prezzo" e applicala alle colonne che iniziano con "prezzo"
            If dgvMenu.Columns.Contains("prezzo") Then
                Dim prezzoWidth As Integer = dgvMenu.Columns("prezzo").Width
                For Each col As DataGridViewColumn In dgvMenu.Columns
                    If col.Name.ToLower().StartsWith("prezzo") Then
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                        col.Width = prezzoWidth
                    End If
                Next
            End If

            ' Applico il formato originale alle colonne numeriche
            For Each row As DataRow In schemaTable.Rows
                Dim colName As String = row("ColumnName").ToString()
                If dgvMenu.Columns.Contains(colName) Then
                    Dim numberFormat As String = TryCast(row("NumericScale"), String)
                    Dim dataType As Type = CType(row("DataType"), Type)
                    If dataType Is GetType(Decimal) OrElse dataType Is GetType(Double) OrElse dataType Is GetType(Single) Then
                        ' Prova a recuperare il formato di visualizzazione da "ProviderType" o "NumericScale"
                        Dim formatString As String = ""
                        If row.Table.Columns.Contains("Format") AndAlso Not IsDBNull(row("Format")) Then
                            formatString = row("Format").ToString()
                        ElseIf row.Table.Columns.Contains("ProviderType") AndAlso Not IsDBNull(row("ProviderType")) Then
                            ' Per valuta, ProviderType = 6 (Currency)
                            If CInt(row("ProviderType")) = 6 Then
                                formatString = "C2" ' Valuta con 2 decimali
                            End If
                        End If
                        If Not String.IsNullOrEmpty(formatString) Then
                            dgvMenu.Columns(colName).DefaultCellStyle.Format = formatString
                            ' Allineamento a destra per i dati numerici
                            dgvMenu.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                        End If
                    End If
                End If
            Next

            ' Forza il formato euro su tutte le colonne che contengono "prezzo" nel nome
            For Each col As DataGridViewColumn In dgvMenu.Columns
                If col.Name.ToLower().Contains("prezzo") Then
                    col.DefaultCellStyle.Format = "C2" ' Formato valuta con 2 decimali
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next

            dgvMenu.ReadOnly = False
            dgvMenu.AllowUserToAddRows = True
            dgvMenu.AllowUserToDeleteRows = True
            dgvMenu.SelectionMode = DataGridViewSelectionMode.CellSelect
            dgvMenu.MultiSelect = False
            dgvMenu.ScrollBars = ScrollBars.Both
        End Using
        ' Dopo il binding, pulisci selezione e rimuovi cella attiva
        dgvMenu.ClearSelection()
        dgvMenu.CurrentCell = Nothing
    End Sub

    Private Sub MostraColonne()
        For i = 0 To dgvMenu.Columns.Count - 1
            dgvMenu.Columns(i).Width = GetWidth(0.080) ' 120px convertito in proporzione corretta
            dgvMenu.Columns(i).Visible = (i >= colStart AndAlso i < colStart + NUM_COLONNE_VISIBILI)
        Next

        For Each row As DataGridViewRow In dgvMenu.Rows
            row.Visible = True
        Next

        btnColonnaPrecedente.Enabled = (colStart > 0)
        btnColonnaSuccessiva.Enabled = (colStart + NUM_COLONNE_VISIBILI < dgvMenu.Columns.Count)
        AdattaLarghezzaDataGridView()
    End Sub

    Private Sub MostraColonnePrecedenti(sender As Object, e As EventArgs)
        If colStart > 0 Then
            colStart = Math.Max(0, colStart - NUM_COLONNE_VISIBILI)
            MostraColonne()
        End If
    End Sub

    Private Sub MostraColonneSuccessive(sender As Object, e As EventArgs)
        If colStart + NUM_COLONNE_VISIBILI < dgvMenu.Columns.Count Then
            colStart = Math.Min(dgvMenu.Columns.Count - NUM_COLONNE_VISIBILI, colStart + NUM_COLONNE_VISIBILI)
            MostraColonne()
        End If
    End Sub

    Private Sub SalvaEChiudi(sender As Object, e As EventArgs)
        Dim table As DataTable = CType(dgvMenu.DataSource, DataTable)
        If table IsNot Nothing AndAlso table.GetChanges() IsNot Nothing Then
            If MessageBox.Show("Ci sono modifiche non salvate. Vuoi salvarle prima di chiudere?", "Conferma", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Try
                    Dim conn As OleDbConnection = Form1.GetConnection()
                    If conn Is Nothing Then
                        MessageBox.Show("Database non trovato! Impossibile salvare.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        Dim adapter As New OleDbDataAdapter("SELECT * FROM primi", conn)
                        Dim builder As New OleDbCommandBuilder(adapter)
                        ' Verifica chiave primaria
                        If table.PrimaryKey.Length = 0 Then
                            Dim pkCol As DataColumn = table.Columns(0) ' supponiamo la prima colonna sia l'ID
                            table.PrimaryKey = New DataColumn() {pkCol}
                        End If
                        adapter.Update(table)
                        table.AcceptChanges()
                        MessageBox.Show("Modifiche salvate con successo!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        MessageBox.Show("Salvato su: " & conn.DataSource, "Percorso database", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Catch ex As Exception
                    MessageBox.Show("Errore nel salvataggio: " & ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try
            End If
        End If
        Me.Close()
    End Sub

    ' Metodo per adattare la larghezza della DataGridView in base alle colonne visibili
    Private Sub AdattaLarghezzaDataGridView()
        Dim larghezzaTotale As Integer = 0
        Dim bordoVerticale As Integer = dgvMenu.AdvancedCellBorderStyle.Right
        Dim primaColonna As Boolean = True
        For Each col As DataGridViewColumn In dgvMenu.Columns
            If col.Visible Then
                larghezzaTotale += col.Width
                If Not primaColonna Then
                    larghezzaTotale += bordoVerticale
                End If
                primaColonna = False
            End If
        Next

        ' Calcola il centro attuale
        Dim centroAttuale As Integer = dgvMenu.Left + dgvMenu.Width \ 2

        ' Imposta la nuova larghezza
        dgvMenu.Width = larghezzaTotale + GetWidth(0.009) ' 18px convertito in proporzione

        ' Riposiziona mantenendo lo stesso centro
        dgvMenu.Left = centroAttuale - dgvMenu.Width \ 2

        ' Aggiorna la posizione dei bottoni laterali
        btnColonnaPrecedente.Location = New Point(dgvMenu.Left - GetWidth(0.035), dgvMenu.Top + dgvMenu.Height \ 2 - GetHeight(0.015)) ' 50px e 20px convertiti in proporzione (aumentato)
        btnColonnaSuccessiva.Location = New Point(dgvMenu.Right + GetWidth(0.010), dgvMenu.Top + dgvMenu.Height \ 2 - GetHeight(0.015)) ' 10px e 20px convertiti in proporzione (aumentato)

        dgvMenu.Refresh()
    End Sub

    Private Sub CreaIconaTastieraVirtuale()
        Dim iconSize As Integer = GetSpacing(0.02) ' Icona più grande
        Dim iconMargin As Integer = GetSpacing(0.015) ' Margine aumentato
        Dim iconX As Integer = Me.ClientSize.Width - iconSize - iconMargin
        Dim iconY As Integer = iconMargin

        ' Pulsante per mostrare/nascondere la tastiera
        Dim btnTastiera As New Button With {
            .Text = "⌨",
            .Size = New Size(iconSize, iconSize),
            .Location = New Point(iconX, iconY),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .ForeColor = Color.Black,
            .Font = New Font("Arial", GetHeight(0.015), FontStyle.Bold),
            .CausesValidation = False
        }
        AddHandler btnTastiera.Click, AddressOf BtnTastiera_Click
        Me.Controls.Add(btnTastiera)
        btnTastiera.BringToFront()
        
        
        ' Inizializza la tastiera (nascosta); verrà mostrata dal pulsante ⌨
        InizializzaTastiera()
    End Sub

    Private Sub BtnTastiera_Click(sender As Object, e As EventArgs)
        If isTastieraVisible Then
            NascondiTastiera()
        Else
            MostraTastiera()
        End If
    End Sub

    ' --- TASTIERA VIRTUALE INTEGRATA ---
    
    Private Sub InizializzaTastiera()
        ' Calcola dimensioni della tastiera
        tastieraWidth = CInt(Me.Width * 0.8)  ' 80% della larghezza del form
        tastieraHeight = CInt(Me.Height * 0.4) ' 40% dell'altezza del form
        
        ' Posiziona la tastiera DENTRO al form, centrata in basso
        tastieraX = (Me.ClientSize.Width - tastieraWidth) \ 2
        ' margine dal bordo inferiore per portabilità
        tastieraY = Me.ClientSize.Height - tastieraHeight - GetHeight(0.02)
        
        ' Crea il pannello della tastiera (sfondo come obiettivo)
        pnlTastiera = New Panel With {
            .Size = New Size(tastieraWidth, tastieraHeight),
            .Location = New Point(tastieraX, tastieraY),
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .BorderStyle = BorderStyle.FixedSingle,
            .Visible = False,
            .CausesValidation = False
        }
        
        ' Aggiungi al form stesso
        Me.Controls.Add(pnlTastiera)
        AddHandler pnlTastiera.MouseDown, AddressOf Tastiera_MouseDown
        AddHandler pnlTastiera.MouseMove, AddressOf Tastiera_MouseMove
        AddHandler pnlTastiera.MouseUp, AddressOf Tastiera_MouseUp
        pnlTastiera.Cursor = Cursors.SizeAll
        
        ' Crea i controlli della tastiera
        CreaControlliTastiera()
    End Sub
    
    Private Sub CreaControlliTastiera()
        ' Crea direttamente i tasti senza riga di header (niente 12 grigio, niente X)
        ' Imposta la modalità di default in alfabetico (QWERTY)
        isNumericMode = False
        CreaTastiTastiera()
    End Sub
    
    Private Sub CreaTastiTastiera()
        ' Rimuovi tutti i tasti esistenti per evitare residui (es. q, w in numerico)
        For i As Integer = pnlTastiera.Controls.Count - 1 To 0 Step -1
            pnlTastiera.Controls.RemoveAt(i)
        Next
        
        ' Avvio righe più in alto per mostrare interamente la quarta riga (margine superiore ridotto)
        Dim startY As Integer = 8
        ' Aumenta dimensioni in proporzione allo schermo per portabilità
        Dim buttonHeight As Integer = Math.Max(28, CInt(GetHeight(0.045)))
        Dim buttonWidth As Integer = CInt(buttonHeight * 1.20)
        Dim spacing As Integer = Math.Max(4, CInt(buttonHeight * 0.15))
        ' Dimensione font: QWERTY più grande, numerico più piccolo (portabilità)
        Dim qwertyFontSize As Integer = Math.Max(11, CInt(buttonHeight * 0.36))
        Dim numericFontSize As Integer = Math.Max(9, CInt(buttonHeight * 0.34))
        
        If isNumericMode Then
            ' --- Tastierino numerico su 4 righe: 1-3, 4-6, 7-9, 0-ABC-DEL ---
            Dim r1 = New String() {"1","2","3"}
            Dim r2 = New String() {"4","5","6"}
            Dim r3 = New String() {"7","8","9"}
            Dim r4 = New String() {"0","ABC","DEL"}

            ' Calcolo larghezze UNIFORMI per tutte le colonne del tastierino (ABC compreso)
            Dim baseNumW As Integer = CInt(buttonWidth * 1.6)
            Dim abcTextWidth As Integer = TextRenderer.MeasureText("ABC", New Font("Arial", numericFontSize, FontStyle.Bold)).Width
            ' Margine più ampio per DPI diversi (evita troncamenti): ~90% dell'altezza come pad complessivo
            Dim abcMinWidth As Integer = abcTextWidth + CInt(buttonHeight * 0.9)
            Dim uniformW As Integer = Math.Max(baseNumW, abcMinWidth)
            Dim w1 = r1.Length * uniformW + (r1.Length - 1) * spacing
            Dim w2 = r2.Length * uniformW + (r2.Length - 1) * spacing
            Dim w3 = r3.Length * uniformW + (r3.Length - 1) * spacing
            Dim w4 = uniformW * 3 + spacing * 2
            Dim maxRowW = Math.Max(Math.Max(w1, w2), Math.Max(w3, w4))

            ' Dimensiona pannello e centra verticalmente il blocco numerico
            pnlTastiera.Size = New Size(20 + maxRowW, 16 + (buttonHeight * 4 + spacing * 3))
            pnlTastiera.Location = New Point((Me.ClientSize.Width - pnlTastiera.Width) \ 2, Me.ClientSize.Height - pnlTastiera.Height - GetHeight(0.02))
            Dim totalKeysH As Integer = buttonHeight * 4 + spacing * 3
            Dim y As Integer = (pnlTastiera.Height - totalKeysH) \ 2

            ' Riga 1
            Dim x As Integer = (pnlTastiera.Width - w1) \ 2
            For Each t In r1
                Dim b As New Button With {
                    .Text = t, .Tag = t,
                    .Size = New Size(uniformW, buttonHeight),
                    .Location = New Point(x, y),
                    .FlatStyle = FlatStyle.Flat,
                    .BackColor = Color.FromArgb(255, 248, 220),
                    .ForeColor = Color.Black,
                    .Font = New Font("Arial", numericFontSize, FontStyle.Regular),
                    .TabStop = False,
                    .CausesValidation = False
                }
                AddHandler b.Click, AddressOf TastoTastiera_Click
                AddHandler b.MouseDown, AddressOf KeyboardButton_MouseDown
                AddHandler b.GotFocus, AddressOf KeyboardButton_GotFocus
                pnlTastiera.Controls.Add(b)
                x += uniformW + spacing
            Next

            ' Riga 2
            y += buttonHeight + spacing
            x = (pnlTastiera.Width - w2) \ 2
            For Each t In r2
                Dim b As New Button With {
                    .Text = t, .Tag = t,
                    .Size = New Size(uniformW, buttonHeight),
                    .Location = New Point(x, y),
                    .FlatStyle = FlatStyle.Flat,
                    .BackColor = Color.FromArgb(255, 248, 220),
                    .ForeColor = Color.Black,
                    .Font = New Font("Arial", numericFontSize, FontStyle.Regular),
                    .TabStop = False,
                    .CausesValidation = False
                }
                AddHandler b.Click, AddressOf TastoTastiera_Click
                AddHandler b.MouseDown, AddressOf KeyboardButton_MouseDown
                AddHandler b.GotFocus, AddressOf KeyboardButton_GotFocus
                pnlTastiera.Controls.Add(b)
                x += uniformW + spacing
            Next

            ' Riga 3
            y += buttonHeight + spacing
            x = (pnlTastiera.Width - w3) \ 2
            For Each t In r3
                Dim b As New Button With {
                    .Text = t, .Tag = t,
                    .Size = New Size(uniformW, buttonHeight),
                .Location = New Point(x, y),
                .FlatStyle = FlatStyle.Flat,
                    .BackColor = Color.FromArgb(255, 248, 220),
                    .ForeColor = Color.Black,
                    .Font = New Font("Arial", numericFontSize, FontStyle.Regular),
                    .TabStop = False,
                    .CausesValidation = False
                }
                AddHandler b.Click, AddressOf TastoTastiera_Click
                AddHandler b.MouseDown, AddressOf KeyboardButton_MouseDown
                AddHandler b.GotFocus, AddressOf KeyboardButton_GotFocus
                pnlTastiera.Controls.Add(b)
                x += uniformW + spacing
            Next

            ' Riga 4: 0, ABC, DEL (centrata)
            y += buttonHeight + spacing
            Dim row4W = w4
            x = (pnlTastiera.Width - row4W) \ 2

            Dim b0 As New Button With {
                .Text = "0", .Tag = "0",
                .Size = New Size(uniformW, buttonHeight),
                .Location = New Point(x, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .Font = New Font("Arial", numericFontSize, FontStyle.Regular),
                .TabStop = False,
                .CausesValidation = False
            }
            AddHandler b0.Click, AddressOf TastoTastiera_Click
            AddHandler b0.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler b0.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(b0)
            x += b0.Width + spacing

            Dim bABC As New Button With {
                .Text = "ABC",
                .Size = New Size(uniformW, buttonHeight),
                .Location = New Point(x, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .Font = New Font("Arial", Math.Max(8, numericFontSize - 2), FontStyle.Regular),
                .TabStop = False,
                .CausesValidation = False
            }
            AddHandler bABC.Click, Sub()
                                       isNumericMode = False
                                       CreaTastiTastiera()
                                   End Sub
            AddHandler bABC.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler bABC.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(bABC)
            x += bABC.Width + spacing

            Dim bDel As New Button With {
                .Text = "",
                .Tag = "DEL",
                .Size = New Size(uniformW, buttonHeight),
                .Location = New Point(x, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .TabStop = False,
                .CausesValidation = False
            }
            Try
                Dim delImg2 = Image.FromFile("C:\\rist_22\\canc.gif")
                bDel.Image = New Bitmap(delImg2, CInt(bDel.Width * 0.65), CInt(bDel.Height * 0.65))
                bDel.ImageAlign = ContentAlignment.MiddleCenter
            Catch
            End Try
            AddHandler bDel.Click, AddressOf TastoTastiera_Click
            AddHandler bDel.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler bDel.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(bDel)
            
        Else
            ' Layout QWERTY con SHIFT e DEL
            Dim riga1 As String() = {"q","w","e","r","t","y","u","i","o","p"}
            Dim riga2 As String() = {"a","s","d","f","g","h","j","k","l"}
            Dim riga3 As String() = {"SHIFT","z","x","c","v","b","n","m","DEL"}

            ' Calcola larghezze righe per centratura e adatta pannello
            Dim specialW As Integer = CInt(buttonWidth * 1.8)
            Dim w1 = riga1.Length * buttonWidth + (riga1.Length - 1) * spacing
            Dim w2 = riga2.Length * buttonWidth + (riga2.Length - 1) * spacing
            Dim w3 = specialW + spacing + (7 * buttonWidth + 6 * spacing) + spacing + specialW
            Dim maxRowW = Math.Max(Math.Max(w1, w2), w3)
            ' Centra verticalmente il blocco dei tasti nel pannello
            pnlTastiera.Size = New Size(20 + maxRowW, 16 + (buttonHeight * 4 + spacing * 3))
            pnlTastiera.Location = New Point((Me.ClientSize.Width - pnlTastiera.Width) \ 2, Me.ClientSize.Height - pnlTastiera.Height - GetHeight(0.02))

            Dim totalKeysH As Integer = buttonHeight * 4 + spacing * 3
            Dim y As Integer = (pnlTastiera.Height - totalKeysH) \ 2
            ' Riga 1
            Dim x As Integer = (pnlTastiera.Width - w1) \ 2
            For Each ch In riga1
                    Dim btn As New Button With {
                    .Text = If(isShiftMode, ch.ToUpper(), ch),
                        .Size = New Size(buttonWidth, buttonHeight),
                        .Location = New Point(x, y),
                        .FlatStyle = FlatStyle.Flat,
                    .BackColor = Color.FromArgb(255, 248, 220),
                        .ForeColor = Color.Black,
                    .Font = New Font("Arial", qwertyFontSize, FontStyle.Regular),
                    .Tag = If(isShiftMode, ch.ToUpper(), ch),
                    .TabStop = False,
                    .CausesValidation = False
                    }
                    AddHandler btn.Click, AddressOf TastoTastiera_Click
                AddHandler btn.MouseDown, AddressOf KeyboardButton_MouseDown
                AddHandler btn.GotFocus, AddressOf KeyboardButton_GotFocus
                    pnlTastiera.Controls.Add(btn)
                x += buttonWidth + spacing
            Next
            
            ' Riga 2
            y += buttonHeight + spacing
            x = (pnlTastiera.Width - w2) \ 2
            For Each ch In riga2
                    Dim btn As New Button With {
                    .Text = If(isShiftMode, ch.ToUpper(), ch),
                        .Size = New Size(buttonWidth, buttonHeight),
                        .Location = New Point(x, y),
                        .FlatStyle = FlatStyle.Flat,
                    .BackColor = Color.FromArgb(255, 248, 220),
                        .ForeColor = Color.Black,
                    .Font = New Font("Arial", qwertyFontSize, FontStyle.Regular),
                    .Tag = If(isShiftMode, ch.ToUpper(), ch),
                    .TabStop = False,
                    .CausesValidation = False
                    }
                    AddHandler btn.Click, AddressOf TastoTastiera_Click
                    AddHandler btn.MouseDown, AddressOf KeyboardButton_MouseDown
                    AddHandler btn.GotFocus, AddressOf KeyboardButton_GotFocus
                    pnlTastiera.Controls.Add(btn)
                    x += buttonWidth + spacing
                Next

            ' Riga 3 con SHIFT/DEL
                y += buttonHeight + spacing
            x = (pnlTastiera.Width - w3) \ 2
            For Each ch In riga3
                Dim btn As New Button
                btn.CausesValidation = False
                If ch = "SHIFT" Then
                    btn.Tag = "SHIFT"
                    btn.Size = New Size(specialW, buttonHeight)
                    Try
                        Dim shiftImg = Image.FromFile("C:\\rist_22\\maius.gif")
                        ' Ridimensionamento proporzionale come in FormDettaglioPrenotazione
                        Dim aspect As Double = shiftImg.Width / shiftImg.Height
                        Dim maxW As Integer = CInt(btn.Width * 0.8)
                        Dim maxH As Integer = CInt(btn.Height * 0.8)
                        Dim finalW As Integer
                        Dim finalH As Integer
                        If (maxW / maxH) > aspect Then
                            finalH = maxH
                            finalW = CInt(maxH * aspect)
                        Else
                            finalW = maxW
                            finalH = CInt(maxW / aspect)
                        End If
                        btn.Image = New Bitmap(shiftImg, finalW, finalH)
                        btn.ImageAlign = ContentAlignment.MiddleCenter
                    Catch
                        btn.Text = "⇧"
                    End Try
                ElseIf ch = "DEL" Then
                    btn.Tag = "DEL"
                    btn.Size = New Size(specialW, buttonHeight)
                    Try
                        Dim delImg = Image.FromFile("C:\\rist_22\\canc.gif")
                        btn.Image = New Bitmap(delImg, CInt(btn.Width * 0.65), CInt(btn.Height * 0.65))
                        btn.ImageAlign = ContentAlignment.MiddleCenter
                    Catch
                        btn.Text = "DEL"
                    End Try
                Else
                    btn.Text = If(isShiftMode, ch.ToUpper(), ch)
                    btn.Tag = If(isShiftMode, ch.ToUpper(), ch)
                    btn.Size = New Size(buttonWidth, buttonHeight)
                    btn.Font = New Font("Arial", qwertyFontSize, FontStyle.Regular)
                End If
                btn.TabStop = False
                btn.Location = New Point(x, y)
                btn.FlatStyle = FlatStyle.Flat
                btn.BackColor = Color.FromArgb(255, 248, 220)
                btn.ForeColor = Color.Black
                AddHandler btn.Click, AddressOf TastoTastiera_Click
                AddHandler btn.MouseDown, AddressOf KeyboardButton_MouseDown
                AddHandler btn.GotFocus, AddressOf KeyboardButton_GotFocus
                pnlTastiera.Controls.Add(btn)
                x += btn.Width + spacing
            Next

            ' Riga 4: TAB (icona), 123, spazio ridotto, enter - mantenendo centratura
            y += buttonHeight + spacing
            Dim tabW As Integer = CInt(buttonWidth * 1.4)
            Dim w123 As Integer = CInt(buttonWidth * 1.4)
            Dim oldSpaceW As Integer = buttonWidth * 5 + spacing * 4
            Dim newSpaceW As Integer = Math.Max(buttonWidth * 3, oldSpaceW - (tabW + spacing))
            Dim totalRow4 = tabW + spacing + w123 + spacing + newSpaceW + spacing + (buttonWidth * 2)
            Dim leftRow4 = (pnlTastiera.Width - totalRow4) \ 2

            ' TAB con icona
            Dim btnTab As New Button With {
                .Text = "",
                .Size = New Size(tabW, buttonHeight),
                .Location = New Point(leftRow4, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .Tag = "TAB",
                .TabStop = False,
                .CausesValidation = False
            }
            Try
                Dim tabImg = Image.FromFile("C:\rist_22\tab.gif")
                btnTab.Image = New Bitmap(tabImg, CInt(btnTab.Width * 0.9), CInt(btnTab.Height * 0.8))
                btnTab.ImageAlign = ContentAlignment.MiddleCenter
            Catch
                btnTab.Text = "TAB"
            End Try
            AddHandler btnTab.Click, AddressOf TastoTastiera_Click
            AddHandler btnTab.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler btnTab.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(btnTab)

            Dim btn123 As New Button With {
                .Text = "123",
                .Size = New Size(w123, buttonHeight),
                .Location = New Point(btnTab.Right + spacing, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .Font = New Font("Arial", qwertyFontSize, FontStyle.Regular),
                .Tag = "123",
                .TabStop = False,
                .CausesValidation = False
            }
            AddHandler btn123.Click, Sub()
                                        isNumericMode = Not isNumericMode
                                        CreaTastiTastiera()
                                    End Sub
            AddHandler btn123.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler btn123.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(btn123)

            Dim btnSpace As New Button With {
                .Text = "spazio",
                .Size = New Size(newSpaceW, buttonHeight),
                .Location = New Point(btn123.Right + spacing, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .Font = New Font("Arial", qwertyFontSize, FontStyle.Regular),
                .Tag = " ",
                .TabStop = False,
                .CausesValidation = False
            }
            AddHandler btnSpace.Click, AddressOf TastoTastiera_Click
            AddHandler btnSpace.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler btnSpace.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(btnSpace)
            
            Dim btnEnter As New Button With {
                .Text = "",
                .Size = New Size(buttonWidth * 2, buttonHeight),
                .Location = New Point(btnSpace.Right + spacing, y),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(255, 248, 220),
                .ForeColor = Color.Black,
                .Tag = "ENTER",
                .TabStop = False,
                .CausesValidation = False
            }
            Try
                Dim enterImg = Image.FromFile("C:\rist_22\enter.gif")
                btnEnter.Image = New Bitmap(enterImg, CInt(btnEnter.Width * 0.9), CInt(btnEnter.Height * 0.8))
                btnEnter.ImageAlign = ContentAlignment.MiddleCenter
            Catch
                btnEnter.Text = "vai"
            End Try
            AddHandler btnEnter.Click, AddressOf TastoTastiera_Click
            AddHandler btnEnter.MouseDown, AddressOf KeyboardButton_MouseDown
            AddHandler btnEnter.GotFocus, AddressOf KeyboardButton_GotFocus
            pnlTastiera.Controls.Add(btnEnter)
        End If
    End Sub
    
    Private Sub ToggleModalitaTastiera()
        isNumericMode = Not isNumericMode
        CreaTastiTastiera()
    End Sub
    
    Private Sub TastoTastiera_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim carattere As String = btn.Tag.ToString()
        
        Select Case carattere
            Case "SHIFT"
                isShiftMode = Not isShiftMode
                CreaTastiTastiera()
                Return
            Case "DEL"
                Dim txDel As TextBox = TryCast(dgvMenu.EditingControl, TextBox)
                If txDel Is Nothing AndAlso dgvMenu.CurrentCell IsNot Nothing Then
                    dgvMenu.BeginEdit(True)
                    txDel = TryCast(dgvMenu.EditingControl, TextBox)
                End If
                ' Fallback: se non esiste un TextBox editor, modifica direttamente il valore della cella
                If txDel Is Nothing Then
                    If dgvMenu.CurrentCell IsNot Nothing Then
                        Dim curVal As String = If(dgvMenu.CurrentCell.Value, "").ToString()
                        If curVal.Length > 0 Then
                            Dim newVal As String = curVal.Substring(0, curVal.Length - 1)
                            dgvMenu.CurrentCell.Value = newVal
                            lastCaretPos = newVal.Length
                        End If
                    End If
                    Return
                End If

                ' Cancella selezione se presente, altrimenti un carattere prima del cursore
                Dim pos As Integer = txDel.SelectionStart
                If txDel.SelectionLength > 0 Then
                    txDel.Text = txDel.Text.Remove(pos, txDel.SelectionLength)
                    txDel.SelectionStart = pos
                ElseIf pos > 0 Then
                    txDel.Text = txDel.Text.Remove(pos - 1, 1)
                    txDel.SelectionStart = pos - 1
                Else
                    txDel.SelectionStart = 0
                End If
                txDel.SelectionLength = 0
                lastCaretPos = txDel.SelectionStart
                txDel.Focus()
                txDel.BeginInvoke(Sub()
                                      txDel.SelectionStart = lastCaretPos
                                      txDel.SelectionLength = 0
                                  End Sub)
                Return
            Case "TAB"
                ' Sposta alla cella visibile successiva (senza SendKeys)
                If dgvMenu Is Nothing Then Return
                dgvMenu.Focus()
                ' Se non c'è cella corrente, vai alla prima cella visibile della prima riga
                If dgvMenu.CurrentCell Is Nothing Then
                    If dgvMenu.Rows.Count > 0 Then
                        Dim firstVisibleCol As Integer = -1
                        For i As Integer = 0 To dgvMenu.Columns.Count - 1
                            If dgvMenu.Columns(i).Visible Then
                                firstVisibleCol = i : Exit For
                            End If
                        Next
                        If firstVisibleCol <> -1 Then
                            dgvMenu.CurrentCell = dgvMenu.Rows(0).Cells(firstVisibleCol)
                            moveCaretToEndOnEdit = True
                            dgvMenu.BeginEdit(True)
                        End If
                    End If
                    Return
                End If

                ' Se in edit, conferma prima di cambiare cella
                If dgvMenu.IsCurrentCellInEditMode Then dgvMenu.EndEdit()

                Dim cur As DataGridViewCell = dgvMenu.CurrentCell
                Dim rowIdx As Integer = cur.RowIndex
                Dim nextCol As Integer = -1
                For i As Integer = cur.ColumnIndex + 1 To dgvMenu.Columns.Count - 1
                    If dgvMenu.Columns(i).Visible Then
                        nextCol = i : Exit For
                    End If
                Next

                If nextCol <> -1 Then
                    dgvMenu.CurrentCell = dgvMenu.Rows(rowIdx).Cells(nextCol)
                    moveCaretToEndOnEdit = True
                    dgvMenu.BeginEdit(True)
                    Return
                End If

                ' Passa alla prima colonna visibile della riga successiva
                Dim nextRow As Integer = rowIdx + 1
                If nextRow < dgvMenu.Rows.Count Then
                    Dim firstVisibleCol2 As Integer = -1
                    For i As Integer = 0 To dgvMenu.Columns.Count - 1
                        If dgvMenu.Columns(i).Visible Then
                            firstVisibleCol2 = i : Exit For
                        End If
                    Next
                    If firstVisibleCol2 <> -1 Then
                        dgvMenu.CurrentCell = dgvMenu.Rows(nextRow).Cells(firstVisibleCol2)
                        moveCaretToEndOnEdit = True
                        dgvMenu.BeginEdit(True)
                        Return
                    End If
                End If
                Return
        End Select

        ' --- SCRITTURA ALLA POSIZIONE DEL CURSORE ---
        Dim tx As TextBox = TryCast(dgvMenu.EditingControl, TextBox)
        If tx IsNot Nothing Then
            ' Gestione dedicata per celle valuta (colonne "prezzo" o formato C*)
            Dim isCurrency As Boolean = False
            If dgvMenu.CurrentCell IsNot Nothing AndAlso dgvMenu.CurrentCell.OwningColumn IsNot Nothing Then
                Dim fmt As String = dgvMenu.CurrentCell.OwningColumn.DefaultCellStyle.Format
                If Not String.IsNullOrEmpty(fmt) AndAlso fmt.StartsWith("C", StringComparison.OrdinalIgnoreCase) Then isCurrency = True
                If Not isCurrency AndAlso dgvMenu.CurrentCell.OwningColumn.Name.ToLower().Contains("prezzo") Then isCurrency = True
            End If

            If isCurrency Then
                If carattere = "ENTER" Then
                    SendKeys.Send("{ENTER}")
                    Return
                ElseIf carattere = "DEL" Then
                    Dim digitsOnly As String = New String(tx.Text.Where(Function(ch) Char.IsDigit(ch)).ToArray())
                    If digitsOnly.Length > 0 Then digitsOnly = digitsOnly.Substring(0, digitsOnly.Length - 1)
                    Dim value As Decimal = 0D
                    If digitsOnly.Length > 0 Then Decimal.TryParse(digitsOnly, value)
                    tx.Text = value.ToString("C2", CultureInfo.CurrentCulture)
                    tx.SelectionStart = tx.TextLength
                    tx.SelectionLength = 0
                    lastCaretPos = tx.SelectionStart
                    Return
                ElseIf carattere.Length = 1 AndAlso Char.IsDigit(carattere, 0) Then
                    Dim digitsOnly As String = New String(tx.Text.Where(Function(ch) Char.IsDigit(ch)).ToArray())
                    digitsOnly &= carattere
                    Dim value As Decimal = 0D
                    If digitsOnly.Length > 0 Then Decimal.TryParse(digitsOnly, value)
                    tx.Text = value.ToString("C2", CultureInfo.CurrentCulture)
                    tx.SelectionStart = tx.TextLength
                    tx.SelectionLength = 0
                    lastCaretPos = tx.SelectionStart
                    Return
                Else
                    ' Altri caratteri ignorati sulle celle valuta
                    Return
                End If
            End If

            If carattere = "ENTER" Then
                SendKeys.Send("{ENTER}")
            Else
                ' Ripristina posizione cursore solo nei casi di auto-select-all; preserva selezioni parziali (per sostituzione)
                If tx.SelectionLength = tx.TextLength Then
                    Dim target As Integer = If(lastCaretPos >= 0 AndAlso lastCaretPos <= tx.TextLength, lastCaretPos, tx.TextLength)
                    tx.SelectionStart = target : tx.SelectionLength = 0
                ElseIf tx.SelectionLength = 0 AndAlso lastCaretPos >= 0 AndAlso lastCaretPos <= tx.TextLength Then
                    tx.SelectionStart = lastCaretPos
                End If
                Dim pos As Integer = tx.SelectionStart
                If tx.SelectionLength > 0 Then tx.Text = tx.Text.Remove(pos, tx.SelectionLength)
                tx.Text = tx.Text.Insert(pos, carattere)
                tx.SelectionStart = pos + carattere.Length
                tx.SelectionLength = 0
                lastCaretPos = tx.SelectionStart
                tx.Focus()
                ' Evita flash di selezione dopo l'inserimento
                tx.BeginInvoke(Sub()
                                   tx.SelectionStart = lastCaretPos
                                   tx.SelectionLength = 0
                               End Sub)
            End If
            Return
        End If

        If dgvMenu.CurrentCell IsNot Nothing Then
            dgvMenu.BeginEdit(True)
            Dim tx2 As TextBox = TryCast(dgvMenu.EditingControl, TextBox)
            If tx2 Is Not Nothing Then
                ' Gestione dedicata per celle valuta anche nel fallback
                Dim isCurrency2 As Boolean = False
                If dgvMenu.CurrentCell IsNot Nothing AndAlso dgvMenu.CurrentCell.OwningColumn IsNot Nothing Then
                    Dim fmt2 As String = dgvMenu.CurrentCell.OwningColumn.DefaultCellStyle.Format
                    If Not String.IsNullOrEmpty(fmt2) AndAlso fmt2.StartsWith("C", StringComparison.OrdinalIgnoreCase) Then isCurrency2 = True
                    If Not isCurrency2 AndAlso dgvMenu.CurrentCell.OwningColumn.Name.ToLower().Contains("prezzo") Then isCurrency2 = True
                End If

                If isCurrency2 Then
                    If carattere = "ENTER" Then
                        SendKeys.Send("{ENTER}")
                    ElseIf carattere = "DEL" Then
                        Dim digitsOnly As String = New String(tx2.Text.Where(Function(ch) Char.IsDigit(ch)).ToArray())
                        If digitsOnly.Length > 0 Then digitsOnly = digitsOnly.Substring(0, digitsOnly.Length - 1)
                        Dim value As Decimal = 0D
                        If digitsOnly.Length > 0 Then Decimal.TryParse(digitsOnly, value)
                        tx2.Text = value.ToString("C2", CultureInfo.CurrentCulture)
                        tx2.SelectionStart = tx2.TextLength
                        tx2.SelectionLength = 0
                        lastCaretPos = tx2.SelectionStart
                    ElseIf carattere.Length = 1 AndAlso Char.IsDigit(carattere, 0) Then
                        Dim digitsOnly As String = New String(tx2.Text.Where(Function(ch) Char.IsDigit(ch)).ToArray())
                        digitsOnly &= carattere
                        Dim value As Decimal = 0D
                        If digitsOnly.Length > 0 Then Decimal.TryParse(digitsOnly, value)
                        tx2.Text = value.ToString("C2", CultureInfo.CurrentCulture)
                        tx2.SelectionStart = tx2.TextLength
                        tx2.SelectionLength = 0
                        lastCaretPos = tx2.SelectionStart
                    End If
                    Return
                End If

                If carattere = "ENTER" Then
                    SendKeys.Send("{ENTER}")
                Else
                    If tx2.SelectionLength = tx2.TextLength Then
                        Dim target As Integer = If(lastCaretPos >= 0 AndAlso lastCaretPos <= tx2.TextLength, lastCaretPos, tx2.TextLength)
                        tx2.SelectionStart = target : tx2.SelectionLength = 0
                    ElseIf tx2.SelectionLength = 0 AndAlso lastCaretPos >= 0 AndAlso lastCaretPos <= tx2.TextLength Then
                        tx2.SelectionStart = lastCaretPos
                    End If
                    Dim pos As Integer = tx2.SelectionStart
                    If tx2.SelectionLength > 0 Then tx2.Text = tx2.Text.Remove(pos, tx2.SelectionLength)
                    tx2.Text = tx2.Text.Insert(pos, carattere)
                    tx2.SelectionStart = pos + carattere.Length
                    tx2.SelectionLength = 0
                    lastCaretPos = tx2.SelectionStart
                    tx2.Focus()
                    ' Evita flash di selezione dopo l'inserimento
                    tx2.BeginInvoke(Sub()
                                        tx2.SelectionStart = lastCaretPos
                                        tx2.SelectionLength = 0
                                    End Sub)
                End If
            End If
            Return
        End If
    End Sub
    
    Private Sub MostraTastiera()
        isTastieraVisible = True
        pnlTastiera.Visible = True
        pnlTastiera.BringToFront()
    End Sub

    Private Sub NascondiTastiera()
        isTastieraVisible = False
        pnlTastiera.Visible = False
    End Sub



    ' Metodo per aggiornare la posizione della tastiera quando il form viene ridimensionato
    Public Sub AggiornaPosizioneTastiera()
        ' Aggiorna la posizione della tastiera se è visibile
        If pnlTastiera Is Nothing Then Return
        If Not isTastieraVisible Then Return

            tastieraWidth = CInt(Me.Width * 0.8)
            tastieraHeight = CInt(Me.Height * 0.4)
        tastieraX = (Me.ClientSize.Width - tastieraWidth) \ 2
        tastieraY = Me.ClientSize.Height - tastieraHeight - GetHeight(0.02)
            pnlTastiera.Size = New Size(tastieraWidth, tastieraHeight)
            pnlTastiera.Location = New Point(tastieraX, tastieraY)
    End Sub

    Private Sub Tastiera_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            isDraggingKeyboard = True
            dragOffset = New Point(e.X, e.Y)
        End If
    End Sub

    Private Sub Tastiera_MouseMove(sender As Object, e As MouseEventArgs)
        If isDraggingKeyboard Then
            Dim newX As Integer = pnlTastiera.Left + e.X - dragOffset.X
            Dim newY As Integer = pnlTastiera.Top + e.Y - dragOffset.Y
            newX = Math.Max(0, Math.Min(Me.ClientSize.Width - pnlTastiera.Width, newX))
            newY = Math.Max(0, Math.Min(Me.ClientSize.Height - pnlTastiera.Height, newY))
            pnlTastiera.Location = New Point(newX, newY)
        End If
    End Sub

    Private Sub Tastiera_MouseUp(sender As Object, e As MouseEventArgs)
        isDraggingKeyboard = False
    End Sub

    Private Sub dgvMenu_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs)
        Dim tb = TryCast(e.Control, TextBox)
        If tb Is Nothing Then Return
        RemoveHandler tb.Enter, AddressOf EditingTextBox_Enter
        AddHandler tb.Enter, AddressOf EditingTextBox_Enter
        ' Aggiorna posizione cursore quando l'utente clicca o scrive
        RemoveHandler tb.MouseUp, AddressOf EditingTextBox_MouseUp
        AddHandler tb.MouseUp, AddressOf EditingTextBox_MouseUp
        RemoveHandler tb.KeyUp, AddressOf EditingTextBox_KeyUp
        AddHandler tb.KeyUp, AddressOf EditingTextBox_KeyUp
        RemoveHandler tb.TextChanged, AddressOf EditingTextBox_TextChanged
        AddHandler tb.TextChanged, AddressOf EditingTextBox_TextChanged
        ' Riduce effetti visuali e scorciatoie che possono introdurre selezione
        tb.ShortcutsEnabled = False
        tb.HideSelection = True
        tb.SelectionLength = 0
        If moveCaretToEndOnEdit Then
            tb.SelectionStart = tb.TextLength
            lastCaretPos = tb.SelectionStart
            moveCaretToEndOnEdit = False
        End If
    End Sub

    Private Sub EditingTextBox_Enter(sender As Object, e As EventArgs)
        Dim tb = DirectCast(sender, TextBox)
        ' Se il DGV seleziona automaticamente tutto, azzera la selezione e posiziona il cursore (posticipato per evitare flash)
        If tb.SelectionLength = tb.TextLength Then
            Dim target As Integer = If(lastCaretPos >= 0 AndAlso lastCaretPos <= tb.TextLength, lastCaretPos, tb.TextLength)
            tb.BeginInvoke(Sub()
                               tb.SelectionStart = target
                               tb.SelectionLength = 0
                           End Sub)
        End If
    End Sub

    Private Sub EditingTextBox_MouseUp(sender As Object, e As MouseEventArgs)
        Dim tb = DirectCast(sender, TextBox)
        lastCaretPos = tb.SelectionStart
    End Sub

    Private Sub EditingTextBox_KeyUp(sender As Object, e As KeyEventArgs)
        Dim tb = DirectCast(sender, TextBox)
        lastCaretPos = tb.SelectionStart
    End Sub

    Private Sub EditingTextBox_TextChanged(sender As Object, e As EventArgs)
        Dim tb = DirectCast(sender, TextBox)
        ' Se il DGV ha selezionato tutto (auto-select), non aggiornare lastCaretPos per evitare salto cursore
        If tb.SelectionLength = tb.TextLength Then Return
        lastCaretPos = tb.SelectionStart
    End Sub

    ' Evita che i bottoni della tastiera causino selezioni/flash spostando il focus subito all'editor
    Private Sub KeyboardButton_MouseDown(sender As Object, e As MouseEventArgs)
        Dim tb As TextBox = TryCast(dgvMenu.EditingControl, TextBox)
        If tb IsNot Nothing Then
            tb.Focus()
            If tb.SelectionLength = tb.TextLength Then
                Dim target As Integer = If(lastCaretPos >= 0 AndAlso lastCaretPos <= tb.TextLength, lastCaretPos, tb.TextLength)
                tb.SelectionStart = target
                tb.SelectionLength = 0
            End If
        End If
    End Sub

    Private Sub KeyboardButton_GotFocus(sender As Object, e As EventArgs)
        Dim tb As TextBox = TryCast(dgvMenu.EditingControl, TextBox)
        If tb IsNot Nothing Then
            tb.Focus()
            If tb.SelectionLength = tb.TextLength Then
                Dim target As Integer = If(lastCaretPos >= 0 AndAlso lastCaretPos <= tb.TextLength, lastCaretPos, tb.TextLength)
                tb.SelectionStart = target
                tb.SelectionLength = 0
            End If
        End If
    End Sub
End Class