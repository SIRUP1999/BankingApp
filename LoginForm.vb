Imports System.Drawing

Public Class LoginForm

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Bank.LoadAccounts()
        If Bank.AccountsList.Count = 0 Then
            StatusLabel.Text = "No demo accounts yet. Create one to begin."
        Else
            StatusLabel.Text = "Enter your account number and 4-digit demo PIN."
        End If
    End Sub

    Private Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        Dim accountNumber As String = AccountNumberTextBox.Text.Trim()
        If accountNumber = "" Then
            ShowError("Enter your account number.")
            AccountNumberTextBox.Focus()
            Return
        End If
        If Not Bank.IsValidPin(PinTextBox.Text) Then
            ShowError("Enter a 4-digit PIN.")
            PinTextBox.Focus()
            Return
        End If

        Dim account As Account = Bank.FindAccount(accountNumber)
        If account Is Nothing Then
            ShowError("That account number was not found.")
            Return
        End If

        If account.IsLockedBoolean Then
            ShowError("This demo account is locked after three incorrect PIN attempts.")
            Return
        End If

        If Not account.CheckPin(PinTextBox.Text) Then
            Bank.SaveAccounts()
            ShowError("Incorrect PIN. Remaining attempts: " &
                      (Account.MAX_PIN_ATTEMPTS_INTEGER - account.FailedAttemptsInteger).ToString())
            Return
        End If

        Bank.CurrentAccount = account
        Bank.SaveAccounts()
        PinTextBox.Clear()
        Using menu As New MainMenuForm()
            Hide()
            menu.ShowDialog(Me)
            Show()
        End Using
    End Sub

    Private Sub CreateAccountButton_Click(sender As Object, e As EventArgs) Handles CreateAccountButton.Click
        Using createForm As New CreateAccountForm()
            If createForm.ShowDialog(Me) = DialogResult.OK Then
                AccountNumberTextBox.Text = createForm.CreatedAccountNumber
                StatusLabel.Text = "Account created. Use the PIN you chose to log in."
                StatusLabel.ForeColor = Color.DarkGreen
            End If
        End Using
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

    Private Sub ShowError(message As String)
        StatusLabel.Text = message
        StatusLabel.ForeColor = Color.Maroon
        MessageBox.Show(message, "Banking App", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

End Class
