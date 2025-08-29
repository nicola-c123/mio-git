Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.OleDb

Public Class FormPizza
    Inherits Form

    Private Shadows parentForm As Form1
    Private checkPomodoro, checkMozzarella As CheckBox
    Private lblPizzaBase, lblPrezzoBase As Label
    Private checkButtons As New List(Of CheckBox)
    Private btnConferma, btnAnnulla As Button
    Private pnlIngredienti As Panel
    Private lblSelezione As Label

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

    Private Shared ReadOnly SFONDO_VERDE As Color = Color.FromArgb(255, 228, 196)

    Public Sub New(parent As Form1)
        Me.parentForm = parent
        InitializeForm()
        CreaControlli()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Scelta Libera Pizza"
        Me.BackColor = SFONDO_VERDE
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
    End Sub

    Private Sub CreaControlli()
        Dim ingredienti As New List(Of String)
        Dim prezzi As New Dictionary(Of String, Decimal)
        Dim pizzaBase As String = ""
        Dim prezzoBase As Decimal = 0

        ' Carica ingredienti e prezzi dal database
        Using conn As OleDbConnection = GetConnection()
            If conn IsNot Nothing Then
                Dim query As String = "SELECT DISTINCT ingredienti_pizza, prezzo_ingredienti_pizza FROM primi WHERE ingredienti_pizza IS NOT NULL AND ingredienti_pizza <> '' ORDER BY ingredienti_pizza"
                Using cmd As New OleDbCommand(query, conn)
                    conn.Open()
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim ingr As String = reader("ingredienti_pizza").ToString()
                            Dim prezzo As Decimal = 0
                            Decimal.TryParse(reader("prezzo_ingredienti_pizza").ToString(), prezzo)
                            If ingr.ToLower().Contains("pizza base") Then
                                pizzaBase = ingr
                                prezzoBase = prezzo
                            Else
                                ingredienti.Add(ingr)
                                prezzi(ingr) = prezzo
                            End If
                        End While
                    End Using
                End Using
            End If
        End Using

        ' Rimuovi pomodoro e mozzarella dalla lista ingredienti
        ingredienti.RemoveAll(Function(x) x.Trim().ToLower() = "pomodoro" Or x.Trim().ToLower() = "mozzarella")

        ' Calcola dimensioni adattive
        Dim marginTop As Integer = GetHeight(0.03)      ' 3% dell'altezza schermo
        Dim marginLeft As Integer = GetWidth(0.03)      ' 3% della larghezza schermo
        Dim panelWidth As Integer = CInt(GetWidth(0.8) * 0.9) ' 80% * 0.9 = 72% della larghezza schermo
        
        ' Calcola larghezza form con margini più ampi
        Dim formW As Integer = panelWidth + GetWidth(0.08) ' 8% di margine extra
        Dim panelX As Integer = (formW - panelWidth) \ 2 ' Centrato nella form

        ' Determina numero colonne in base alla dimensione schermo
        Dim colMax As Integer
        If GetWidth(1.0) >= 1200 Then
            colMax = 6
        ElseIf GetWidth(1.0) >= 800 Then
            colMax = 4
        Else
            colMax = 3
        End If

        ' Calcola dimensioni celle adattive
        Dim cellW As Integer = CInt(((panelWidth - (colMax + 1) * GetSpacing(0.01)) \ colMax) * 0.95) ' Ridotta larghezza al 95% per rientrare ordinatamente
        Dim cellH As Integer = GetHeight(0.05) ' 5% dell'altezza schermo
        Dim colSpacing As Integer = GetSpacing(0.01)

        Dim lblBaseW As Integer = GetWidth(0.12)  ' 12% della larghezza schermo
        Dim lblPrezzoW As Integer = GetWidth(0.08) ' 8% della larghezza schermo
        Dim baseY As Integer = marginTop

        ' --- Check Pomodoro e Mozzarella in alto ---
        Dim checkWidth As Integer = GetWidth(0.12)  ' 12% della larghezza schermo
        Dim checkHeight As Integer = GetHeight(0.04) ' 4% dell'altezza schermo
        Dim checkSpacing As Integer = GetWidth(0.02) ' Spaziatura tra check

        checkPomodoro = New CheckBox With {
            .Text = "pomodoro",
            .Location = New Point(panelX, baseY),
            .Size = New Size(checkWidth, checkHeight),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold),
            .BackColor = SFONDO_VERDE
        }
        checkMozzarella = New CheckBox With {
            .Text = "mozzarella",
            .Location = New Point(panelX + checkWidth + checkSpacing, baseY),
            .Size = New Size(checkWidth, checkHeight),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold),
            .BackColor = SFONDO_VERDE
        }

        Dim xLabelPrezzo As Integer = panelX + panelWidth - lblPrezzoW
        Dim xLabelBase As Integer = xLabelPrezzo - lblBaseW - GetWidth(0.01)
        Dim labelBackColor As Color = Color.FromArgb(255, 240, 210)

        lblPizzaBase = New Label With {
            .Text = pizzaBase,
            .Location = New Point(xLabelBase, baseY),
            .Size = New Size(lblBaseW, checkHeight),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold),
            .BackColor = labelBackColor,
            .TextAlign = ContentAlignment.MiddleCenter,
            .BorderStyle = BorderStyle.Fixed3D
        }
        lblPrezzoBase = New Label With {
            .Text = prezzoBase.ToString("F2") & " €",
            .Location = New Point(xLabelPrezzo, baseY),
            .Size = New Size(lblPrezzoW, checkHeight),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold),
            .BackColor = labelBackColor,
            .TextAlign = ContentAlignment.MiddleRight,
            .BorderStyle = BorderStyle.Fixed3D
        }
        Me.Controls.AddRange({checkPomodoro, checkMozzarella, lblPizzaBase, lblPrezzoBase})

        ' --- Panel per ingredienti ---
        Dim panelY As Integer = baseY + checkHeight + GetHeight(0.04) ' Aumentato da 0.02 a 0.04 per allontanare leggermente
        pnlIngredienti = New Panel With {
            .Location = New Point(panelX, panelY),
            .Size = New Size(panelWidth, GetHeight(0.44)), ' 44% dell'altezza schermo (aumentato del 10%)
            .BackColor = Color.FromArgb(255, 220, 170),
            .BorderStyle = BorderStyle.Fixed3D,
            .AutoScroll = True
        }

        ' Titolo del panel
        Dim lblTitolo As New Label With {
            .Text = "INGREDIENTI DISPONIBILI",
            .Location = New Point(GetWidth(0.01), GetHeight(0.01)),
            .Size = New Size(pnlIngredienti.Width - GetWidth(0.02), GetHeight(0.025)),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold),
            .ForeColor = Color.DarkGreen,
            .TextAlign = ContentAlignment.MiddleCenter,
            .BackColor = Color.Transparent
        }
        pnlIngredienti.Controls.Add(lblTitolo)

        ' --- Ingredienti dinamici a griglia ---
        Dim n = ingredienti.Count
        Dim righe = CInt(Math.Ceiling(n / colMax))
        Dim startY = GetHeight(0.06) ' Ridotto da 0.08 a 0.06 per diminuire leggermente la distanza dal titolo
        Dim rowSpacing As Integer = GetHeight(0.01)
        Dim panelPadding As Integer = GetWidth(0.01)

        For i As Integer = 0 To n - 1
            Dim r = i \ colMax
            Dim c = i Mod colMax
            Dim cb As New CheckBox3D With {
                .Text = ingredienti(i),
                .Location = New Point(panelPadding + c * (cellW + colSpacing), startY + r * (cellH + rowSpacing)),
                .Size = New Size(cellW, cellH),
                .Font = New Font("Arial", GetSpacing(0.011), FontStyle.Bold),
                .BackColor = pnlIngredienti.BackColor,
                .FlatStyle = FlatStyle.Standard,
                .TabStop = False,
                .RightToLeft = RightToLeft.Yes,
                .TextAlign = ContentAlignment.MiddleLeft
            }
            cb.Padding = New Padding(0, 0, GetWidth(0.005), 0)
            checkButtons.Add(cb)
            pnlIngredienti.Controls.Add(cb)
        Next

        ' Calcola altezza panel
        Dim contenutoH As Integer = startY + righe * (cellH + rowSpacing) + GetHeight(0.02)
        pnlIngredienti.Height = Math.Min(contenutoH, GetHeight(0.44)) ' Aumentato del 10% da 0.4 a 0.44

        Me.Controls.Add(pnlIngredienti)

        ' --- Bottoni in basso ---
        Dim btnWidth As Integer = GetWidth(0.1)   ' 10% della larghezza schermo
        Dim btnHeight As Integer = GetHeight(0.06) ' 6% dell'altezza schermo (aumentato da 4% a 6%)
        Dim btnSpacing As Integer = GetWidth(0.02) ' Spaziatura tra bottoni

        btnConferma = New Button With {
            .Text = "CONFERMA",
            .Size = New Size(btnWidth, btnHeight),
            .BackColor = Color.FromArgb(0, 200, 0),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        }
        btnAnnulla = New Button With {
            .Text = "ANNULLA",
            .Size = New Size(btnWidth, btnHeight),
            .BackColor = Color.FromArgb(255, 140, 0),
            .Font = New Font("Arial", GetSpacing(0.012), FontStyle.Bold)
        }
        AddHandler btnConferma.Click, AddressOf Conferma_Click
        AddHandler btnAnnulla.Click, Sub() Me.Close()

        ' Calcola altezza form con spazio extra per i bottoni
        Dim formH As Integer = CInt((panelY + pnlIngredienti.Height + GetHeight(0.08) + btnHeight + GetHeight(0.02)) * 1.1) ' Ridotto spazio per portare bottoni più in alto
        Me.MinimumSize = New Size(formW, formH)
        Me.Size = New Size(formW, formH)

        ' Posiziona bottoni allineati a destra con il frame
        Dim btnY As Integer = formH - btnHeight - GetHeight(0.1) ' Portati più in alto del 10% dell'altezza schermo
        Dim btnXRight As Integer = panelX + panelWidth - btnWidth ' Allineato al bordo destro del frame
        Dim btnXLeft As Integer = btnXRight - btnWidth - btnSpacing
        btnConferma.Location = New Point(btnXRight, btnY)
        btnAnnulla.Location = New Point(btnXLeft, btnY)
        Me.Controls.AddRange({btnConferma, btnAnnulla})

        ' --- Label trasparente per selezione ingredienti ---
        lblSelezione = New Label With {
            .AutoSize = False,
            .Size = New Size(panelWidth - GetWidth(0.04), GetHeight(0.04)),
            .Location = New Point(panelX, panelY + pnlIngredienti.Height + GetHeight(0.037)), ' 40px sotto il bordo del frame
            .Font = New Font("Arial", GetSpacing(0.011), FontStyle.Bold),
            .ForeColor = Color.Brown,
            .BackColor = Color.Transparent,
            .Text = ""
        }
        Me.Controls.Add(lblSelezione)

        ' Aggiorna la label ogni volta che cambia una checkbox
        Dim aggiornaLabel As EventHandler = Sub(sender2, e2)
            Dim selezionati As New List(Of String)
            If checkPomodoro.Checked Then selezionati.Add("pomodoro")
            If checkMozzarella.Checked Then selezionati.Add("mozzarella")
            For Each cb In checkButtons
                If cb.Checked Then selezionati.Add(cb.Text)
            Next
                                                lblSelezione.Text = If(selezionati.Count > 0, "pizza con " & String.Join(", ", selezionati), "")
        End Sub
        AddHandler checkPomodoro.CheckedChanged, aggiornaLabel
        AddHandler checkMozzarella.CheckedChanged, aggiornaLabel
        For Each cb In checkButtons
            AddHandler cb.CheckedChanged, aggiornaLabel
        Next
        aggiornaLabel(Nothing, Nothing)
    End Sub

    Private Sub Conferma_Click(sender As Object, e As EventArgs)
        ' Crea la descrizione pizza
        Dim ingredientiScelti As New List(Of String)
        If checkPomodoro.Checked Then ingredientiScelti.Add("pomodoro")
        If checkMozzarella.Checked Then ingredientiScelti.Add("mozzarella")
        For Each cb In checkButtons
            If cb.Checked Then ingredientiScelti.Add(cb.Text)
        Next

        Dim descrizione As String = "pizza"
        If ingredientiScelti.Count > 0 Then
            descrizione &= " con " & String.Join(", ", ingredientiScelti)
        End If

        ' Calcola il prezzo totale
        Dim prezzoTotale As Decimal = 0
        Decimal.TryParse(lblPrezzoBase.Text.Replace("€", "").Trim(), prezzoTotale)

        ' Recupera i prezzi degli ingredienti selezionati dal database
        If ingredientiScelti.Count > 0 Then
            Using conn As OleDbConnection = GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    For Each ingr In ingredientiScelti
                        Dim cmd As New OleDbCommand("SELECT prezzo_ingredienti_pizza FROM primi WHERE ingredienti_pizza = ?", conn)
                        cmd.Parameters.AddWithValue("@ingr", ingr)
                        Dim prezzoObj = cmd.ExecuteScalar()
                        If prezzoObj IsNot Nothing AndAlso Not IsDBNull(prezzoObj) Then
                            Dim prezzoIng As Decimal = 0
                            Decimal.TryParse(prezzoObj.ToString(), prezzoIng)
                            prezzoTotale += prezzoIng
                        End If
                    Next
                End If
            End Using
        End If

        ' Applica alla riga attiva in Form1
        If parentForm.dgvOrdini.CurrentCell IsNot Nothing Then
            Dim riga As Integer = parentForm.dgvOrdini.CurrentCell.RowIndex
            parentForm.dgvOrdini.Rows(riga).Cells(1).Value = descrizione
            parentForm.dgvOrdini.Rows(riga).Cells(2).Value = prezzoTotale.ToString("F2") & " €"

            ' Aggiorna la cella totale se esiste
            Dim colTotale As Integer = parentForm.dgvOrdini.Columns.Count - 1
            If colTotale > 2 Then
                parentForm.dgvOrdini.Rows(riga).Cells(colTotale).Value = prezzoTotale.ToString("F2") & " €"
            End If
            parentForm.SpostaCellaAttiva()
        End If
        Me.Close()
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

    ' Classe custom per checkbox con bordo 3D
    Private Class CheckBox3D
        Inherits CheckBox
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim rc As Rectangle = Me.ClientRectangle
            ' Bordo rilievo 3D: chiaro sopra/sinistra, scuro sotto/destra
            e.Graphics.DrawLine(Pens.White, rc.Left, rc.Top, rc.Right - 1, rc.Top)
            e.Graphics.DrawLine(Pens.White, rc.Left, rc.Top, rc.Left, rc.Bottom - 1)
            e.Graphics.DrawLine(Pens.Gray, rc.Left, rc.Bottom - 1, rc.Right - 1, rc.Bottom - 1)
            e.Graphics.DrawLine(Pens.Gray, rc.Right - 1, rc.Top, rc.Right - 1, rc.Bottom - 1)
        End Sub
    End Class
End Class