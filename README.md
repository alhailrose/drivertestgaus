# POC Driver Test GaussDB

Project untuk testing GaussDB .NET Driver dengan berbagai skenario testing.

## 🚀 Quick Start

### 1. Clone Repository

```bash
git clone <repository-url>
cd poc-drivertest-gausdb
```

### 2. Setup Environment Variables

Copy file `.env.example` ke `.env` dan isi dengan credential database Anda:

```bash
cp .env.example .env
```

Edit file `.env`:

```env
# Database Configuration - Production GaussDB
DB_HOST=your_actual_host
DB_PORT=5432
DB_NAME=your_database_name
DB_USERNAME=your_username
DB_PASSWORD=your_password
DB_SSL_MODE=Require
DB_TRUST_SERVER_CERTIFICATE=true

# Local Database Configuration (Optional)
LOCAL_DB_HOST=localhost
LOCAL_DB_PORT=5432
LOCAL_DB_NAME=pocdriver
LOCAL_DB_USERNAME=postgres
LOCAL_DB_PASSWORD=your_local_password

# SSL Certificate Path
SSL_CERT_PATH=ssl-key/ca.pem

# GaussDB Local Configuration (Optional - for specific tests)
GAUSSDB_LOCAL_HOST=localhost
GAUSSDB_LOCAL_PORT=5433
GAUSSDB_LOCAL_NAME=pocdriver
GAUSSDB_LOCAL_USERNAME=your_gaussdb_username
GAUSSDB_LOCAL_PASSWORD=your_gaussdb_password
```

### 3. Setup SSL Certificates (Optional)

Jika menggunakan SSL connection, letakkan certificate files di folder `ssl-key/`:

```
ssl-key/
  ├── ca.pem
  └── ca-bundle.pem
```

**Note:** Folder `ssl-key/` sudah di-ignore oleh git untuk keamanan.

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Build Project

```bash
dotnet build
```

### 6. Run Tests

```bash
# Run all tests
dotnet test

# Run specific test group
dotnet test --filter "Category=GroupA"
dotnet test --filter "Category=GroupB"

# Run specific test
dotnet test --filter "FullyQualifiedName~Test01_ConnectionOpenClose"
```

## 📁 Project Structure

```
poc-drivertest-gausdb/
├── src/
│   ├── PocDriverNet.Core/           # Core entities and interfaces
│   └── PocDriverNet.Infrastructure/ # Data access implementation
├── tests/
│   └── PocDriverNet.Tests/          # Test suites
│       ├── Group A - Connectivity Tests.cs
│       ├── Group B - CRUD Operations Tests.cs
│       ├── Group D - Parameter Mapping Tests.cs
│       ├── Group E - EF Core Model Tests.cs
│       ├── Group F - Stored Procedures Tests.cs
│       ├── Group G - Concurrency Tests.cs
│       ├── Group H - Bulk Operations Tests.cs
│       ├── Group I - Query Support Tests.cs
│       ├── Group J - Performance Tests.cs
│       ├── Group K - EF Migrations Tests.cs
│       ├── Group L - SQL Compatibility Tests.cs
│       ├── Group N - Error Handling Tests.cs
│       └── TestConfiguration.cs     # Environment variable loader
├── driver/
│   └── lib/
│       └── Gaussgsql.dll            # GaussDB .NET Driver
├── ssl-key/                         # SSL certificates (git ignored)
├── .env                             # Environment variables (git ignored)
├── .env.example                     # Template for environment variables
└── .gitignore
```

## 🔒 Security

### Files yang TIDAK di-commit ke Git:

- `.env` - Berisi credential database
- `ssl-key/` - Berisi SSL certificates
- `*.pem`, `*.key`, `*.crt` - Certificate files

### Files yang DI-commit ke Git:

- `.env.example` - Template tanpa credential
- Source code
- Test files (tanpa hardcoded credentials)

## 📝 Test Groups

| Group | Description | Tests |
|-------|-------------|-------|
| **Group A** | Connectivity Tests | Connection, SSL, Transactions |
| **Group B** | CRUD Operations | SELECT, INSERT, UPDATE, DELETE |
| **Group D** | Parameter Mapping | Data types, Parameters |
| **Group E** | EF Core Model | Entity Framework integration |
| **Group F** | Stored Procedures | Procedure calls |
| **Group G** | Concurrency | Locking, Isolation levels |
| **Group H** | Bulk Operations | Bulk insert/update |
| **Group I** | Query Support | JOINs, Aggregations |
| **Group J** | Performance | Load testing, Pooling |
| **Group K** | EF Migrations | Database migrations |
| **Group L** | SQL Compatibility | SQL features |
| **Group N** | Error Handling | Exception handling |

## 🛠️ Development

### Adding New Tests

1. Create test file in `tests/PocDriverNet.Tests/`
2. Use `TestConfiguration` class untuk connection strings:

```csharp
public class MyTests
{
    private readonly string _connectionString;

    public MyTests()
    {
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }
}
```

### Available Connection String Methods:

- `GetProductionConnectionString()` - Production GaussDB
- `GetLocalConnectionString()` - Local PostgreSQL
- `GetSslConnectionString()` - SSL-enabled connection
- `GetGaussDbLocalConnectionString()` - Local GaussDB (port 5433)
- `GetInvalidConnectionString()` - For error testing

## 📚 Documentation

### Quick Links
- **[Project Status & Roadmap](docs/PROJECT_STATUS.md)** - Current status, what's needed, next steps
- **[Sprint 2 Checklist](docs/SPRINT2_CHECKLIST.md)** - Detailed Sprint 2 testing plan
- **[API Development Plan](docs/API_DEVELOPMENT_PLAN.md)** - REST API development roadmap

### Sprint Documentation
- `docs/SPRINT1_EXECUTIVE_SUMMARY.md` - Sprint 1 summary
- `docs/SPRINT1_QUICK_REFERENCE.md` - Sprint 1 quick reference
- `tests/PocDriverNet.Tests/README.md` - Test setup guide

### Additional Resources
- `docs/INDEX.md` - Documentation index
- `ssl-key/README.md` - SSL certificate setup

## ⚠️ Important Notes

1. **JANGAN commit file `.env`** - File ini berisi credential sensitif
2. **JANGAN commit folder `ssl-key/`** - Berisi certificate files
3. Gunakan `.env.example` sebagai template untuk setup
4. Untuk CI/CD, set environment variables melalui CI/CD platform

## 🤝 Contributing

1. Clone repository
2. Setup `.env` file
3. Create feature branch
4. Make changes
5. Run tests: `dotnet test`
6. Commit (pastikan tidak ada credential yang ter-commit)
7. Push dan create merge request

## 📞 Support

Jika ada masalah dengan setup:

1. Pastikan file `.env` sudah dibuat dan diisi dengan benar
2. Pastikan semua dependencies sudah di-restore: `dotnet restore`
3. Check test output untuk error messages
4. Lihat `tests/PocDriverNet.Tests/README.md` untuk troubleshooting

---

**Last Updated:** December 2025
