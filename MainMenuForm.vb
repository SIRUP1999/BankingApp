Imports Microsoft.VisualBasic
Imports System.Drawing
Imports System.IO

Public Class MainMenuForm

    Public Sub New()
        InitializeComponent()
    End Sub

    Private ReadOnly Property CustomerAccount As Account
        Get
            Return Bank.CurrentAccount
        End Get
    End Property

    Private Sub MainMenuForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If CustomerAccount Is Nothing Then
            Close()
            Return
        End If

        WelcomeLabel.Text = CustomerAccount.AccountNameString
        AccountNumberLabel.Text = "Account number  " & CustomerAccount.AccountNumberString
        InitialsLabel.Text = GetInitials(CustomerAccount.AccountNameString)
        LoadProfilePortrait()
        SetDashboardActive()
        RefreshDashboard()
    End Sub

    Private Sub LoadProfilePortrait()
        Dim photoPath As String = CustomerAccount.PortraitPathString
        If String.IsNullOrWhiteSpace(photoPath) OrElse Not File.Exists(photoPath) Then Return

        Try
            Using savedImage As Image = Image.FromFile(photoPath)
                ProfilePictureBox.Image = New Bitmap(savedImage)
            End Using
            ProfilePictureBox.Visible = True
            InitialsLabel.Visible = False
        Catch ex As Exception
            MessageBox.Show("The saved profile photo could not be loaded. The initials avatar will be shown instead.",
                            "Profile photo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Function GetInitials(fullName As String) As String
        Dim words() As String = fullName.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        If words.Length = 0 Then Return "?"
        If words.Length = 1 Then Return words(0).Substring(0, 1).ToUpperInvariant()
        Return (words(0).Substring(0, 1) & words(words.Length - 1).Substring(0, 1)).ToUpperInvariant()
    End Function

    Private Sub DashboardButton_Click(sender As Object, e As EventArgs) Handles DashboardButton.Click
        SetDashboardActive()
        RefreshDashboard()
        StatusLabel.Text = "Your account overview is up to date."
    End Sub

    Private Sub BalanceButton_Click(sender As Object, e As EventArgs) Handles BalanceButton.Click
        SetDashboardActive()
        RefreshDashboard()
        MessageBox.Show("Current demo balance: " & CustomerAccount.BalanceDecimal.ToString("C"),
                        "Balance", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub DepositButton_Click(sender As Object, e As EventArgs) Handles DepositButton.Click
        SetActiveNavigation(DepositButton, "DEPOSIT")
        Dim amount As Decimal
        If AskForAmount("Deposit amount", amount) Then
            Try
                CustomerAccount.Deposit(amount)
                SaveAndShow("Deposit complete.")
            Catch ex As Exception
                ShowError(ex.Message)
            End Try
        End If
        SetDashboardActive()
    End Sub

    Private Sub WithdrawButton_Click(sender As Object, e As EventArgs) Handles WithdrawButton.Click
        SetActiveNavigation(WithdrawButton, "WITHDRAW")
        Dim amount As Decimal
        If AskForAmount("Withdrawal amount", amount) Then
            Try
                CustomerAccount.Withdraw(amount)
                SaveAndShow("Withdrawal complete.")
            Catch ex As Exception
                ShowError(ex.Message)
            End Try
        End If
        SetDashboardActive()
    End Sub

    Private Sub TransferButton_Click(sender As Object, e As EventArgs) Handles TransferButton.Click
        SetActiveNavigation(TransferButton, "TRANSFER")
        Dim destination As String = Interaction.InputBox("Destination account number:", "Transfer")
        If destination.Trim() <> "" Then
            Dim amount As Decimal
            If AskForAmount("Transfer amount", amount) Then
                Try
                    Bank.Transfer(CustomerAccount, destination.Trim(), amount)
                    SaveAndShow("Transfer complete.")
                Catch ex As Exception
                    ShowError(ex.Message)
                End Try
            End If
        End If
        SetDashboardActive()
    End Sub

    Private Sub HistoryButton_Click(sender As Object, e As EventArgs) _
        Handles HistoryButton.Click, ViewHistoryButton.Click
        SetActiveNavigation(HistoryButton, "TRANSACTION HISTORY")
        ShowFullTransactionHistory()
        SetDashboardActive()
    End Sub

    Private Sub ShowFullTransactionHistory()
        Using historyWindow As New Form()
            historyWindow.Text = "Transaction history"
            historyWindow.StartPosition = FormStartPosition.CenterParent
            historyWindow.ClientSize = New Size(680, 460)
            historyWindow.MinimumSize = New Size(520, 360)
            historyWindow.BackColor = Color.FromArgb(243, 247, 251)
            historyWindow.AutoScaleMode = AutoScaleMode.Dpi

            Dim historyLayout As New TableLayoutPanel()
            historyLayout.Dock = DockStyle.Fill
            historyLayout.Padding = New Padding(18)
            historyLayout.ColumnCount = 1
            historyLayout.RowCount = 3
            historyLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
            historyLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0!))
            historyLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            historyLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0!))

            Dim heading As New Label()
            heading.Text = "All recorded account activity"
            heading.Dock = DockStyle.Fill
            heading.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold)
            heading.ForeColor = Color.FromArgb(25, 43, 67)
            historyLayout.Controls.Add(heading, 0, 0)

            Dim historyList As New ListBox()
            historyList.Dock = DockStyle.Fill
            historyList.Font = New Font("Segoe UI", 10.0!)
            historyList.HorizontalScrollbar = True
            historyList.IntegralHeight = False
            historyList.BorderStyle = BorderStyle.None
            historyList.BackColor = Color.White
            If CustomerAccount.TransactionsList.Count = 0 Then
                historyList.Items.Add("No transactions have been recorded yet.")
            Else
                For index As Integer = CustomerAccount.TransactionsList.Count - 1 To 0 Step -1
                    historyList.Items.Add(CustomerAccount.TransactionsList(index))
                Next
            End If
            historyLayout.Controls.Add(historyList, 0, 1)

            Dim closeButton As New Button()
            closeButton.Text = "Close"
            closeButton.AutoSize = True
            closeButton.Anchor = AnchorStyles.Right
            closeButton.DialogResult = DialogResult.OK
            closeButton.BackColor = Color.FromArgb(22, 149, 135)
            closeButton.ForeColor = Color.White
            closeButton.FlatStyle = FlatStyle.Flat
            closeButton.FlatAppearance.BorderSize = 0
            historyLayout.Controls.Add(closeButton, 0, 2)

            historyWindow.AcceptButton = closeButton
            historyWindow.Controls.Add(historyLayout)
            historyWindow.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ChangePinButton_Click(sender As Object, e As EventArgs) Handles ChangePinButton.Click
        SetActiveNavigation(ChangePinButton, "CHANGE PIN")
        Dim oldPin As String = Interaction.InputBox("Enter your current 4-digit demo PIN:", "Change PIN")
        If Not CustomerAccount.CheckPin(oldPin) Then
            Bank.SaveAccounts()
            ShowError("The current PIN was incorrect.")
            SetDashboardActive()
            Return
        End If

        Dim newPin As String = Interaction.InputBox("Enter a new 4-digit demo PIN:", "Change PIN")
        If Not Bank.IsValidPin(newPin) Then
            ShowError("The new PIN must be exactly 4 digits.")
            SetDashboardActive()
            Return
        End If

        CustomerAccount.PinString = newPin
        Bank.SaveAccounts()
        StatusLabel.Text = "Your demo PIN was changed."
        MessageBox.Show("Demo PIN changed.", "Change PIN", MessageBoxButtons.OK, MessageBoxIcon.Information)
        SetDashboardActive()
    End Sub

    Private Sub LogoutButton_Click(sender As Object, e As EventArgs) Handles LogoutButton.Click
        Bank.SaveAccounts()
        Bank.CurrentAccount = Nothing
        Close()
    End Sub

    Private Function AskForAmount(prompt As String, ByRef amount As Decimal) As Boolean
        Dim text As String = Interaction.InputBox(prompt & " (must be greater than zero):", "Banking App")
        If text.Trim() = "" Then Return False
        If Not Decimal.TryParse(text, amount) OrElse amount <= 0D Then
            ShowError("Enter a valid amount greater than zero.")
            Return False
        End If
        Return True
    End Function

    Private Sub SaveAndShow(message As String)
        Bank.SaveAccounts()
        RefreshDashboard()
        StatusLabel.Text = message
        MessageBox.Show(message, "Banking App", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub RefreshDashboard()
        BalanceLabel.Text = CustomerAccount.BalanceDecimal.ToString("C")
        RecentTransactionsListBox.Items.Clear()

        If CustomerAccount.TransactionsList.Count = 0 Then
            RecentTransactionsListBox.Items.Add("No account activity recorded yet.")
            Return
        End If

        Dim firstIndex As Integer = Math.Max(0, CustomerAccount.TransactionsList.Count - 6)
        For index As Integer = CustomerAccount.TransactionsList.Count - 1 To firstIndex Step -1
            RecentTransactionsListBox.Items.Add(CustomerAccount.TransactionsList(index))
        Next
    End Sub

    Private Sub SetDashboardActive()
        SetActiveNavigation(DashboardButton, "YOUR DASHBOARD")
    End Sub

    Private Sub SetActiveNavigation(activeButton As Button, pageTitle As String)
        Dim navigationButtons() As Button = {
            DashboardButton, DepositButton, WithdrawButton, TransferButton,
            HistoryButton, ChangePinButton, LogoutButton
        }

        For Each navigationButton As Button In navigationButtons
            navigationButton.BackColor = Color.FromArgb(25, 43, 67)
            navigationButton.ForeColor = Color.FromArgb(226, 235, 244)
            navigationButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Next

        activeButton.BackColor = Color.FromArgb(22, 149, 135)
        activeButton.ForeColor = Color.White
        activeButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        PageTitleLabel.Text = pageTitle
    End Sub

    Private Sub MainMenuForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If ProfilePictureBox.Image IsNot Nothing Then
            ProfilePictureBox.Image.Dispose()
            ProfilePictureBox.Image = Nothing
        End If
    End Sub

    Private Sub ShowError(message As String)
        StatusLabel.Text = message
        StatusLabel.ForeColor = Color.FromArgb(180, 62, 62)
        MessageBox.Show(message, "Banking App", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        StatusLabel.ForeColor = Color.FromArgb(22, 149, 135)
    End Sub

End Class
