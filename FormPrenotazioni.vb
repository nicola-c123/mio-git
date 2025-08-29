Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data.OleDb

Public Class FormPrenotazioni
    Inherits Form
    Private dgvPrenotazioni As DataGridView
    Private dtpData As DateTimePicker
    Private btnNuova As Button
    Private btnModifica As Button
    Private btnCancella As Button
    Private btnConferma As Button
    Private btnChiudi As Button

    Public Sub New()
        Me.Text = "Gestione Prenotazioni"
        Me.Size = New Size(GetWidth(0.7), GetHeight(0.8))
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(255, 210, 140)
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New Size(800, 600)

        CreaControlli()
        CaricaPrenotazioni()
    End Sub

    ' Funzioni di portabilità
    Private Shared Function GetFormMaximizedSize() As Size
        Return Screen.PrimaryScreen.WorkingArea.Size
    End Function

    Private Shared Function GetWidth(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Width * percentage)
    End Function

    Private Shared Function GetHeight(percentage As Double) As Integer
        Return CInt(GetFormMaximizedSize().Height * percentage)
    End Function

    Private Shared Function GetSpacing(percentage As Double) As Integer
        Dim maxSize = GetFormMaximizedSize()
        Return CInt(Math.Min(maxSize.Width, maxSize.Height) * percentage)
    End Function

    ' Funzione per calcolare font uniforme per tutti i bottoni
    Private Function GetUniformButtonFont() As Font
        Return New Font("Arial", GetHeight(0.015), FontStyle.Regular)
    End Function

    ' Funzione per calcolare larghezza adattabile del bottone basata sulla caption
    Private Function GetAdaptiveButtonWidth(text As String) As Integer
        Dim uniformFont As Font = GetUniformButtonFont()
        Dim textSize As Size = TextRenderer.MeasureText(text, uniformFont)
        
        ' Larghezza minima del bottone (10% del form)
        Dim minWidth As Integer = GetWidth(0.10)
        
        ' Larghezza necessaria per il testo + padding (20% extra)
        Dim requiredWidth As Integer = CInt(textSize.Width * 1.2) + GetSpacing(0.02)
        
        ' Ritorna la larghezza maggiore tra minima e richiesta
        Return Math.Max(minWidth, requiredWidth)
    End Function

    Private Sub CreaControlli()
        ' DataPicker per filtrare per data
        Dim lblData As New Label With {
            .Text = "Data:",
            .Location = New Point(GetSpacing(0.02), GetHeight(0.028)),
            .Size = New Size(GetWidth(0.05), GetHeight(0.035)),
            .Font = New Font("Arial", GetHeight(0.015), FontStyle.Regular)
        }
        Me.Controls.Add(lblData)

        dtpData = New DateTimePicker With {
            .Location = New Point(GetWidth(0.07), GetHeight(0.028)),
            .Size = New Size(GetWidth(0.12), GetHeight(0.025)),
            .Format = DateTimePickerFormat.Short,
            .Value = Today
        }
        AddHandler dtpData.ValueChanged, AddressOf Data_Changed
        Me.Controls.Add(dtpData)

        ' DataGridView per le prenotazioni
        dgvPrenotazioni = New DataGridView With {
            .Location = New Point(GetSpacing(0.02), GetHeight(0.08)),
            .Size = New Size(GetWidth(0.66), GetHeight(0.52)),
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .BackgroundColor = Color.White
        }
        dgvPrenotazioni.Columns.Add("ID", "ID")
        dgvPrenotazioni.Columns.Add("Nome", "Nome Cliente")
        dgvPrenotazioni.Columns.Add("Telefono", "Telefono")
        dgvPrenotazioni.Columns.Add("Ora", "Ora")
        dgvPrenotazioni.Columns.Add("Persone", "Persone")
        dgvPrenotazioni.Columns.Add("Tavolo", "Tavolo")
        dgvPrenotazioni.Columns.Add("Stato", "Stato")
        dgvPrenotazioni.Columns.Add("Note", "Note")
        dgvPrenotazioni.Columns("ID").Visible = False
        Me.Controls.Add(dgvPrenotazioni)

        ' Bottoni
        Dim btnY As Integer = GetHeight(0.66)
        Dim btnHeight As Integer = GetHeight(0.05)
        Dim btnSpacing As Integer = GetSpacing(0.015)

        btnNuova = New Button With {
            .Text = "NUOVA",
            .Location = New Point(GetSpacing(0.02), btnY),
            .Size = New Size(GetAdaptiveButtonWidth("NUOVA"), btnHeight),
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat
        }
        btnNuova.Font = GetUniformButtonFont()
        AddHandler btnNuova.Click, AddressOf Nuova_Click
        Me.Controls.Add(btnNuova)

        btnModifica = New Button With {
            .Text = "MODIFICA",
            .Location = New Point(GetSpacing(0.02) + GetAdaptiveButtonWidth("NUOVA") + btnSpacing, btnY),
            .Size = New Size(GetAdaptiveButtonWidth("MODIFICA"), btnHeight),
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat
        }
        btnModifica.Font = GetUniformButtonFont()
        AddHandler btnModifica.Click, AddressOf Modifica_Click
        Me.Controls.Add(btnModifica)

        btnConferma = New Button With {
            .Text = "CONFERMA",
            .Location = New Point(GetSpacing(0.02) + GetAdaptiveButtonWidth("NUOVA") + btnSpacing + GetAdaptiveButtonWidth("MODIFICA") + btnSpacing, btnY),
            .Size = New Size(GetAdaptiveButtonWidth("CONFERMA"), btnHeight),
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat
        }
        btnConferma.Font = GetUniformButtonFont()
        AddHandler btnConferma.Click, AddressOf Conferma_Click
        Me.Controls.Add(btnConferma)

        btnCancella = New Button With {
            .Text = "CANCELLA",
            .Location = New Point(GetSpacing(0.02) + GetAdaptiveButtonWidth("NUOVA") + btnSpacing + GetAdaptiveButtonWidth("MODIFICA") + btnSpacing + GetAdaptiveButtonWidth("CONFERMA") + btnSpacing, btnY),
            .Size = New Size(GetAdaptiveButtonWidth("CANCELLA"), btnHeight),
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat
        }
        btnCancella.Font = GetUniformButtonFont()
        AddHandler btnCancella.Click, AddressOf Cancella_Click
        Me.Controls.Add(btnCancella)

        btnChiudi = New Button With {
            .Text = "CHIUDI",
            .Location = New Point(GetSpacing(0.02) + GetWidth(0.66) - GetAdaptiveButtonWidth("CHIUDI"), btnY),
            .Size = New Size(GetAdaptiveButtonWidth("CHIUDI"), btnHeight),
            .BackColor = Color.FromArgb(255, 255, 230, 140),
            .FlatStyle = FlatStyle.Flat
        }
        btnChiudi.Font = GetUniformButtonFont()
        AddHandler btnChiudi.Click, AddressOf Chiudi_Click
        Me.Controls.Add(btnChiudi)
    End Sub

    ' Evento per aggiornare i controlli quando il form viene ridimensionato
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        AggiornaControlliPortabili()
    End Sub

    Private Sub AggiornaControlliPortabili()
        If Me.ClientSize.Width <= 0 OrElse Me.ClientSize.Height <= 0 Then Return

        ' Verifica che i controlli siano stati inizializzati
        If dgvPrenotazioni Is Nothing Then Return

        ' Aggiorna DataGridView
        dgvPrenotazioni.Location = New Point(GetSpacing(0.02), GetHeight(0.08))
        dgvPrenotazioni.Size = New Size(GetWidth(0.66), GetHeight(0.52))

        ' Aggiorna DateTimePicker
        dtpData.Location = New Point(GetWidth(0.07), GetHeight(0.028))
        dtpData.Size = New Size(GetWidth(0.12), GetHeight(0.025))

        ' Aggiorna Label Data
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label AndAlso ctrl.Text = "Data:" Then
                ctrl.Location = New Point(GetSpacing(0.02), GetHeight(0.028))
                ctrl.Size = New Size(GetWidth(0.05), GetHeight(0.035))
                ctrl.Font = New Font("Arial", GetHeight(0.015), FontStyle.Regular)
                Exit For
            End If
        Next

        ' Verifica che i bottoni siano stati inizializzati
        If btnNuova Is Nothing OrElse btnModifica Is Nothing OrElse btnConferma Is Nothing OrElse btnCancella Is Nothing OrElse btnChiudi Is Nothing Then Return

        ' Aggiorna bottoni
        Dim btnY As Integer = GetHeight(0.66)
        Dim btnHeight As Integer = GetHeight(0.05)
        Dim btnSpacing As Integer = GetSpacing(0.015)

        btnNuova.Location = New Point(GetSpacing(0.02), btnY)
        btnNuova.Size = New Size(GetAdaptiveButtonWidth("NUOVA"), btnHeight)
        btnNuova.Font = GetUniformButtonFont()

        btnModifica.Location = New Point(GetSpacing(0.02) + GetAdaptiveButtonWidth("NUOVA") + btnSpacing, btnY)
        btnModifica.Size = New Size(GetAdaptiveButtonWidth("MODIFICA"), btnHeight)
        btnModifica.Font = GetUniformButtonFont()

        btnConferma.Location = New Point(GetSpacing(0.02) + GetAdaptiveButtonWidth("NUOVA") + btnSpacing + GetAdaptiveButtonWidth("MODIFICA") + btnSpacing, btnY)
        btnConferma.Size = New Size(GetAdaptiveButtonWidth("CONFERMA"), btnHeight)
        btnConferma.Font = GetUniformButtonFont()

        btnCancella.Location = New Point(GetSpacing(0.02) + GetAdaptiveButtonWidth("NUOVA") + btnSpacing + GetAdaptiveButtonWidth("MODIFICA") + btnSpacing + GetAdaptiveButtonWidth("CONFERMA") + btnSpacing, btnY)
        btnCancella.Size = New Size(GetAdaptiveButtonWidth("CANCELLA"), btnHeight)
        btnCancella.Font = GetUniformButtonFont()

        btnChiudi.Location = New Point(GetSpacing(0.02) + GetWidth(0.66) - GetAdaptiveButtonWidth("CHIUDI"), btnY)
        btnChiudi.Size = New Size(GetAdaptiveButtonWidth("CHIUDI"), btnHeight)
        btnChiudi.Font = GetUniformButtonFont()
    End Sub

    Private Sub CaricaPrenotazioni()
        Try
            dgvPrenotazioni.Rows.Clear()
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim query As String = "SELECT * FROM prenotazioni WHERE data_prenotazione = ? ORDER BY ora_prenotazione"
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@data", dtpData.Value.Date)
                    conn.Open()
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim row As String() = {
                                reader("id").ToString(),
                                reader("nome_cliente").ToString(),
                                reader("telefono").ToString(),
                                reader("ora_prenotazione").ToString(),
                                reader("numero_persone").ToString(),
                                reader("numero_tavolo").ToString(),
                                reader("stato").ToString(),
                                reader("note").ToString()
                            }
                            dgvPrenotazioni.Rows.Add(row)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Se la tabella non esiste, la crea
            CreaTabellaPrenotazioni()
        End Try
    End Sub

    Private Sub CreaTabellaPrenotazioni()
        Try
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                conn.Open()
                Dim createTable As String = "CREATE TABLE prenotazioni (" &
                    "id COUNTER PRIMARY KEY, " &
                    "nome_cliente TEXT(50), " &
                    "telefono TEXT(20), " &
                    "data_prenotazione DATE, " &
                    "ora_prenotazione TEXT(10), " &
                    "numero_persone INTEGER, " &
                    "numero_tavolo TEXT(10), " &
                    "note MEMO, " &
                    "stato TEXT(20) DEFAULT 'In attesa')"
                Using cmd As New OleDbCommand(createTable, conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Errore nella creazione della tabella: " & ex.Message)
        End Try
    End Sub

    Private Sub Nuova_Click(sender As Object, e As EventArgs)
        Dim frmDettaglio As New FormDettaglioPrenotazione()
        If frmDettaglio.ShowDialog() = DialogResult.OK Then
            CaricaPrenotazioni()
        End If
    End Sub

    Private Sub Modifica_Click(sender As Object, e As EventArgs)
        If dgvPrenotazioni.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona una prenotazione da modificare")
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvPrenotazioni.CurrentRow.Cells("ID").Value)
        Dim frmDettaglio As New FormDettaglioPrenotazione(id)
        If frmDettaglio.ShowDialog() = DialogResult.OK Then
            CaricaPrenotazioni()
        End If
    End Sub

    Private Sub Conferma_Click(sender As Object, e As EventArgs)
        If dgvPrenotazioni.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona una prenotazione da confermare")
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvPrenotazioni.CurrentRow.Cells("ID").Value)
        Try
            Using conn As OleDbConnection = GetConnection()
                If conn Is Nothing Then Return
                Dim query As String = "UPDATE prenotazioni SET stato = 'Confermata' WHERE id = ?"
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            CaricaPrenotazioni()
            MessageBox.Show("Prenotazione confermata!")
        Catch ex As Exception
            MessageBox.Show("Errore: " & ex.Message)
        End Try
    End Sub

    Private Sub Cancella_Click(sender As Object, e As EventArgs)
        If dgvPrenotazioni.CurrentRow Is Nothing Then
            MessageBox.Show("Seleziona una prenotazione da cancellare")
            Return
        End If
        If MessageBox.Show("Sei sicuro di voler cancellare questa prenotazione?", "Conferma", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim id As Integer = Convert.ToInt32(dgvPrenotazioni.CurrentRow.Cells("ID").Value)
            Try
                Using conn As OleDbConnection = GetConnection()
                    If conn Is Nothing Then Return
                    Dim query As String = "DELETE FROM prenotazioni WHERE id = ?"
                    Using cmd As New OleDbCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        conn.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                CaricaPrenotazioni()
                MessageBox.Show("Prenotazione cancellata!")
            Catch ex As Exception
                MessageBox.Show("Errore: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub Chiudi_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub Data_Changed(sender As Object, e As EventArgs)
        CaricaPrenotazioni()
    End Sub

    Private Shared Function GetConnection() As OleDbConnection
        Try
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