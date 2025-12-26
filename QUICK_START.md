# Quick Start Guide

**POC Driver Test GaussDB** - Get started in 5 minutes

---

## 🚀 For New Team Members

### 1. Clone & Setup (2 minutes)

```bash
# Clone repository
git clone <repository-url>
cd poc-drivertest-gausdb

# Copy environment template
cp .env.example .env

# Edit .env with your credentials
# Use your favorite editor: nano, vim, notepad, VS Code, etc.
```

### 2. Configure .env (1 minute)

Open `.env` and fill in your database credentials:

```env
DB_HOST=your_database_host
DB_PORT=5432
DB_NAME=your_database_name
DB_USERNAME=your_username
DB_PASSWORD=your_password
```

### 3. Build & Test (2 minutes)

```bash
# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run Sprint 1 tests to verify setup
dotnet test --filter "Category=GroupA"
```

✅ **If tests pass, you're ready to go!**

---

## 📖 What to Read Next

### For Developers
1. **[Project Status](docs/PROJECT_STATUS.md)** - Understand current state
2. **[Sprint 2 Checklist](docs/SPRINT2_CHECKLIST.md)** - Next testing phase
3. **[Test README](tests/PocDriverNet.Tests/README.md)** - Detailed test info

### For Project Managers
1. **[Project Status](docs/PROJECT_STATUS.md)** - Overall progress
2. **[Sprint 1 Summary](docs/SPRINT1_EXECUTIVE_SUMMARY.md)** - Completed work
3. **[API Development Plan](docs/API_DEVELOPMENT_PLAN.md)** - Future roadmap

---

## 🎯 Current Phase

**Sprint 1:** ✅ Completed (ABDN)  
**Sprint 2:** ⏳ Ready to Execute (EFGHIJKL)  
**API Development:** 📅 Planned (After Sprint 2)

---

## 🔧 Common Commands

```bash
# Run all tests
dotnet test

# Run specific sprint tests
dotnet test --filter "Category=GroupA|Category=GroupB"  # Sprint 1
dotnet test --filter "Category=GroupE"                  # Sprint 2 - Group E

# Run specific test
dotnet test --filter "FullyQualifiedName~Test01_ConnectionOpenClose"

# Build only
dotnet build

# Clean build
dotnet clean && dotnet build
```

---

## ❓ Troubleshooting

### "Host can't be null" Error
→ Check `.env` file exists and contains `DB_HOST`

### SSL Connection Failed
→ Place `ca.pem` certificate in `ssl-key/` folder

### Tests Fail
→ Verify database is accessible and credentials are correct

### Build Errors
→ Run `dotnet restore` to install dependencies

---

## 📞 Need Help?

1. Check [Project Status](docs/PROJECT_STATUS.md) documentation
2. Review [Test README](tests/PocDriverNet.Tests/README.md)
3. Contact team lead

---

**Ready to contribute? Start with Sprint 2 testing!**  
See [Sprint 2 Checklist](docs/SPRINT2_CHECKLIST.md) for details.
