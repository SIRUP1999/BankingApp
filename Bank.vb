'BankingApp
'Group one project
'26 November 2026
'Bank module: stores all accounts, finds them, creates them, transfers money, saves and loads them
Option Strict On
Imports System.IO

Module Bank

    'Every account in the bank lives in this list
    Public AccountsList As New List(Of Account)

    'The account of the customer who is currently logged in
    Public CurrentAccount As Account

    'Where the data is saved (next to the program file)
    Private ReadOnly AccountsFilePathString As String = Path.Combine(Application.StartupPath, "accounts.txt")
    Private ReadOnly TransactionsFilePathString As String = Path.Combine(Application.StartupPath, "transactions.txt")

    '---------- FINDING AND CREATING ACCOUNTS ----------

    Public Function FindAccount(AccountNumberString As String) As Account
        'Look through the list; return the match, or Nothing if there is none
        For Each Item As Account In AccountsList
            If Item.AccountNumberString = AccountNumberString Then
                Return Item
            End If
        Next
        Return Nothing
    End Function

    Public Function IsValidPin(PinString As String) As Boolean
        'A PIN must be exactly 4 digits
        If PinString.Length <> 4 Then
            Return False
        End If
        For Each Character As Char In PinString
            If Not Char.IsDigit(Character) Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Function CreateAccount(NameString As String, PinString As String, OpeningDepositDecimal As Decimal) As Account
        'Validate first, then build and store a new account
        If NameString.Trim() = "" Then
            Throw New ArgumentException("Please enter the account holder's name.")
        End If
        If NameString.Contains("|") Then
            Throw New ArgumentException("The name cannot contain the | symbol.")
        End If
        If Not IsValidPin(PinString) Then
            Throw New ArgumentException("The PIN must be exactly 4 digits.")
        End If
        If OpeningDepositDecimal < Account.MINIMUM_BALANCE_DECIMAL Then
            Throw New ArgumentException("The opening deposit must be at least " &
                                        Account.MINIMUM_BALANCE_DECIMAL.ToString("C") & ".")
        End If

        'The new account number is the highest existing number plus 1 (the first one is 1001)
        Dim HighestInteger As Integer = 1000
        For Each Item As Account In AccountsList
            Dim NumberInteger As Integer = Integer.Parse(Item.AccountNumberString)
            If NumberInteger > HighestInteger Then
                HighestInteger = NumberInteger
            End If
        Next

        Dim NewAccount As New Account((HighestInteger + 1).ToString(), NameString.Trim(), PinString, 0D, 0)
        NewAccount.Deposit(OpeningDepositDecimal)
        AccountsList.Add(NewAccount)
        Return NewAccount
    End Function

    'Copy the optional profile photo into this user's local application data folder.
    Public Sub SaveProfilePortrait(AccountItem As Account, SourcePathString As String)
        If Not File.Exists(SourcePathString) Then
            Throw New FileNotFoundException("The selected profile photo could not be found.")
        End If

        Dim PortraitFolderPath As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BankingApp", "Portraits")
        Directory.CreateDirectory(PortraitFolderPath)

        Dim ExtensionString As String = Path.GetExtension(SourcePathString).ToLowerInvariant()
        Dim DestinationPathString As String = Path.Combine(
            PortraitFolderPath, AccountItem.AccountNumberString & ExtensionString)
        If Not String.Equals(Path.GetFullPath(SourcePathString), DestinationPathString,
                             StringComparison.OrdinalIgnoreCase) Then
            File.Copy(SourcePathString, DestinationPathString, True)
        End If

        AccountItem.PortraitPathString = DestinationPathString
    End Sub

    '---------- MOVING MONEY ----------

    Public Sub Transfer(FromAccount As Account, ToAccountNumberString As String, AmountDecimal As Decimal)
        Dim ToAccount As Account = FindAccount(ToAccountNumberString)

        If ToAccount Is Nothing Then
            Throw New ArgumentException("The destination account does not exist.")
        End If
        If ToAccount Is FromAccount Then
            Throw New ArgumentException("You cannot transfer money to your own account.")
        End If

        FromAccount.Withdraw(AmountDecimal)   'stops here with an error if the rules are broken
        ToAccount.Deposit(AmountDecimal)      'only runs if the withdrawal succeeded
        FromAccount.AddTransaction("Transfer to " & ToAccount.AccountNumberString, -AmountDecimal)
        ToAccount.AddTransaction("Transfer from " & FromAccount.AccountNumberString, AmountDecimal)
    End Sub

    '---------- SAVING AND LOADING ----------

    Public Sub SaveAccounts()
        Dim AccountLines As New List(Of String)
        Dim TransactionLines As New List(Of String)

        For Each Item As Account In AccountsList
            AccountLines.Add(Item.AccountNumberString & "|" & Item.AccountNameString & "|" & Item.PinString & "|" &
                             Item.BalanceDecimal.ToString(Globalization.CultureInfo.InvariantCulture) & "|" &
                             Item.FailedAttemptsInteger & "|" &
                             Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(Item.PortraitPathString)))

            For Each Line As String In Item.TransactionsList
                TransactionLines.Add(Item.AccountNumberString & "|" & Line)
            Next
        Next

        File.WriteAllLines(AccountsFilePathString, AccountLines)
        File.WriteAllLines(TransactionsFilePathString, TransactionLines)
    End Sub

    Public Sub LoadAccounts()
        AccountsList.Clear()

        If File.Exists(AccountsFilePathString) Then
            For Each Line As String In File.ReadAllLines(AccountsFilePathString)
                Dim Parts() As String = Line.Split("|"c)
                If Parts.Length = 5 OrElse Parts.Length = 6 Then
                    Dim BalanceDecimal As Decimal
                    Dim FailedAttemptsInteger As Integer
                    If Decimal.TryParse(Parts(3), Globalization.NumberStyles.Number,
                                        Globalization.CultureInfo.InvariantCulture, BalanceDecimal) AndAlso
                       Integer.TryParse(Parts(4), FailedAttemptsInteger) Then
                        Dim LoadedAccount As New Account(Parts(0), Parts(1), Parts(2),
                                                         BalanceDecimal, FailedAttemptsInteger)
                        If Parts.Length = 6 AndAlso Parts(5) <> "" Then
                            Try
                                LoadedAccount.PortraitPathString =
                                    System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Parts(5)))
                            Catch ex As FormatException
                                LoadedAccount.PortraitPathString = ""
                            End Try
                        End If
                        AccountsList.Add(LoadedAccount)
                    End If
                End If
            Next
        End If

        If File.Exists(TransactionsFilePathString) Then
            For Each Line As String In File.ReadAllLines(TransactionsFilePathString)
                Dim SeparatorInteger As Integer = Line.IndexOf("|"c)
                If SeparatorInteger > 0 Then
                    Dim Found As Account = FindAccount(Line.Substring(0, SeparatorInteger))
                    If Found IsNot Nothing Then
                        Found.TransactionsList.Add(Line.Substring(SeparatorInteger + 1))
                    End If
                End If
            Next
        End If
    End Sub

End Module