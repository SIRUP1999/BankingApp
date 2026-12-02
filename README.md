# Banking App

A small Visual Basic Windows Forms banking application recovered from the
project's local source backups. It is intended for classroom learning and local
demonstration only.

## Requirements

- Windows
- .NET 8 SDK
- Visual Studio 2022 with the **.NET desktop development** workload (optional
  if you build from the command line)

## Run

1. Clone this repository.
2. Open `BankingApp.sln` in Visual Studio and build/run the `BankingApp`
   project, or run these commands from this folder:

   ```powershell
   dotnet restore BankingApp.sln
   dotnet run --project BankingApp.vbproj
   ```

3. Use **Create account** to make a local test account with invented details.
   The project does not ship with real or sample customer records.

## Demo safety

This is not banking software. It stores demo PINs and account activity in local
text files next to the running application and does not provide production
authentication, encryption, or financial controls. Use only fictional names,
PINs, and amounts. The generated `accounts.txt` and `transactions.txt` files
are excluded by `.gitignore`; do not commit them.
