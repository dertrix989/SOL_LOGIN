# SOL_LOGIN: secure login system with SQLite (WPF)

A WPF application with a reusable login box and an account management screen, backed by SQLite.
The focus is on **secure password storage**.

> School project carried out as part of the BTS SIO curriculum. The original repository is hosted on Azure DevOps; this is a public mirror.

## Features
- Login, create account, delete account and change password
- Passwords are never stored in clear text: **PBKDF2 (SHA-512) with a random salt**, checked with a dedicated verification method
- Data encryption helpers using Windows DPAPI (`ProtectedData`)
- Accounts with roles; new users get a default role
- Reusable WPF login dialog packaged as its own library
- Extra WPF user controls in the main window (clock, CPU usage, mail, add/delete account)
- Two interchangeable storage back ends: **SQLite** (Dapper) and **JSON**

## Solution structure
| Project | Role |
|---|---|
| `CRYPTO` | Hashing (PBKDF2 / SHA-512 + salt), verification, DPAPI encryption |
| `LIB_BDD_SQLITE` | SQLite data access with Dapper (accounts table, CRUD, login) |
| `LIB_BDD_LOGIN_JSON` | Alternative JSON storage, with DTOs and models |
| `LIB_WPF_BOITE_LOGIN` | Reusable WPF login box |
| `IHM-LOGIN` | Main WPF application |
| `TEST_*` | Console test projects for each library |

## Tech stack
C# / .NET 10 (Windows) · WPF · SQLite · Dapper · System.Security.Cryptography

## Getting started
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.14+) or later, with the *.NET desktop development* workload (to open the `.slnx` solution)

```bash
git clone https://github.com/dertrix989/SOL_LOGIN.git
cd SOL_LOGIN
dotnet run --project IHM-LOGIN
```

**Author:** Maoris Fernandez, BTS SIO student (SLAM option, software development), Lycée CCI du Gard, Nîmes, France.
