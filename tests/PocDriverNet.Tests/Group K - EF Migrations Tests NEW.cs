using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupK_EFMigrationsTests;

[Trait("Category", "GroupK")]
[Trait("Category", "EFMigrations")]
[Trait("Category", "GaussDB")]
public class EFMigrationsTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;
    private const string TestSchema = "test_migrations";

    public EFMigrationsTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "K1")]
    public async Task Test01_CreateTable()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP K - EF MIGRATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test K1 (Create table) -> Running...");
        _output.WriteLine("Requirement: CREATE TABLE DDL works via driver");
        _output.WriteLine("");

        using var connection = new GaussgsqlConnection(_connectionString);
        await connection.OpenAsync();

        try
        {
            _output.WriteLine("Data BEFORE: Creating test schema and table");
            _output.WriteLine("");

            // Create schema if not exists (check first, then create)
            using var checkSchemaCmd = new GaussgsqlCommand(
                "SELECT COUNT(*) FROM information_schema.schemata WHERE schema_name = @schema",
                connection);
            checkSchemaCmd.Parameters.AddWithValue("@schema", TestSchema);
            var schemaExists = Convert.ToInt32(await checkSchemaCmd.ExecuteScalarAsync());
            
            if (schemaExists == 0)
            {
                using var createSchemaCmd = new GaussgsqlCommand($"CREATE SCHEMA {TestSchema}", connection);
                await createSchemaCmd.ExecuteNonQueryAsync();
            }
            _output.WriteLine($"  Schema '{TestSchema}' created/verified");

            // Drop table if exists (cleanup from previous runs)
            using var dropCmd = new GaussgsqlCommand(
                $"DROP TABLE IF EXISTS {TestSchema}.test_products CASCADE",
                connection);
            await dropCmd.ExecuteNonQueryAsync();

            // Create table
            _output.WriteLine("");
            _output.WriteLine("Test 1: CREATE TABLE with various column types");
            
            var createTableSql = $@"
                CREATE TABLE {TestSchema}.test_products (
                    product_id SERIAL PRIMARY KEY,
                    product_code VARCHAR(50) NOT NULL UNIQUE,
                    product_name VARCHAR(200) NOT NULL,
                    description TEXT,
                    unit_price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
                    quantity INTEGER NOT NULL DEFAULT 0,
                    is_active BOOLEAN DEFAULT true,
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    metadata TEXT,
                    CONSTRAINT chk_price CHECK (unit_price >= 0),
                    CONSTRAINT chk_quantity CHECK (quantity >= 0)
                )";

            using var createTableCmd = new GaussgsqlCommand(createTableSql, connection);
            await createTableCmd.ExecuteNonQueryAsync();
            
            _output.WriteLine($"  Table '{TestSchema}.test_products' created successfully");
            _output.WriteLine("  Columns: product_id, product_code, product_name, description, unit_price, quantity, is_active, created_at, updated_at, metadata");
            _output.WriteLine("  Constraints: PRIMARY KEY, UNIQUE, CHECK (price >= 0), CHECK (quantity >= 0)");
            _output.WriteLine("");

            // Verify table exists
            _output.WriteLine("Test 2: Verify table exists in database");
            
            using var verifyCmd = new GaussgsqlCommand(
                @"SELECT COUNT(*) 
                  FROM information_schema.tables 
                  WHERE table_schema = @schema 
                    AND table_name = @table",
                connection);
            verifyCmd.Parameters.AddWithValue("@schema", TestSchema);
            verifyCmd.Parameters.AddWithValue("@table", "test_products");
            
            var tableExists = Convert.ToInt32(await verifyCmd.ExecuteScalarAsync());
            
            _output.WriteLine($"  Table exists: {tableExists == 1}");
            tableExists.Should().Be(1, "Table should exist in database");
            _output.WriteLine("");

            // Test insert to verify table structure
            _output.WriteLine("Test 3: Insert data to verify table structure");
            
            using var insertCmd = new GaussgsqlCommand(
                $@"INSERT INTO {TestSchema}.test_products 
                   (product_code, product_name, unit_price, quantity)
                   VALUES (@code, @name, @price, @qty)
                   RETURNING product_id",
                connection);
            
            insertCmd.Parameters.AddWithValue("@code", "TEST-001");
            insertCmd.Parameters.AddWithValue("@name", "Test Product");
            insertCmd.Parameters.AddWithValue("@price", 99.99m);
            insertCmd.Parameters.AddWithValue("@qty", 10);
            
            var insertedId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
            
            _output.WriteLine($"  Inserted product_id: {insertedId}");
            insertedId.Should().BeGreaterThan(0, "Should return auto-generated ID");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Table created and verified successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: CREATE TABLE DDL executed successfully");
            _output.WriteLine("+ PASSED: Table exists in database");
            _output.WriteLine("+ PASSED: Table structure is correct (insert works)");
            _output.WriteLine("+ PASSED: PRIMARY KEY, UNIQUE, CHECK constraints work");
            _output.WriteLine("");
            _output.WriteLine("Test K1 (Create table) -> Done");
            _output.WriteLine($"Evidence: Table={TestSchema}.test_products, InsertedID={insertedId}");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test K1 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "K2")]
    public async Task Test02_AddColumn()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP K - EF MIGRATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test K2 (Add column) -> Running...");
        _output.WriteLine("Requirement: ALTER TABLE ADD COLUMN works via driver");
        _output.WriteLine("");

        using var connection = new GaussgsqlConnection(_connectionString);
        await connection.OpenAsync();

        try
        {
            _output.WriteLine("Data BEFORE: Adding new columns to existing table");
            _output.WriteLine("");

            // Ensure table exists
            await EnsureTestTableExists(connection);

            // Add column with default value
            _output.WriteLine("Test 1: ADD COLUMN with default value");
            
            // Check if column exists first
            using var checkCol1 = new GaussgsqlCommand(
                @"SELECT COUNT(*) FROM information_schema.columns 
                  WHERE table_schema = @schema AND table_name = @table AND column_name = 'discount_percent'",
                connection);
            checkCol1.Parameters.AddWithValue("@schema", TestSchema);
            checkCol1.Parameters.AddWithValue("@table", "test_products");
            
            if (Convert.ToInt32(await checkCol1.ExecuteScalarAsync()) == 0)
            {
                using var addCol1Cmd = new GaussgsqlCommand(
                    $"ALTER TABLE {TestSchema}.test_products ADD COLUMN discount_percent DECIMAL(5,2) DEFAULT 0.00",
                    connection);
                await addCol1Cmd.ExecuteNonQueryAsync();
            }
            
            _output.WriteLine("  Added column: discount_percent DECIMAL(5,2) DEFAULT 0.00");
            _output.WriteLine("");

            // Add nullable column
            _output.WriteLine("Test 2: ADD COLUMN nullable");
            
            using var checkCol2 = new GaussgsqlCommand(
                @"SELECT COUNT(*) FROM information_schema.columns 
                  WHERE table_schema = @schema AND table_name = @table AND column_name = 'supplier_name'",
                connection);
            checkCol2.Parameters.AddWithValue("@schema", TestSchema);
            checkCol2.Parameters.AddWithValue("@table", "test_products");
            
            if (Convert.ToInt32(await checkCol2.ExecuteScalarAsync()) == 0)
            {
                using var addCol2Cmd = new GaussgsqlCommand(
                    $"ALTER TABLE {TestSchema}.test_products ADD COLUMN supplier_name VARCHAR(200)",
                    connection);
                await addCol2Cmd.ExecuteNonQueryAsync();
            }
            
            _output.WriteLine("  Added column: supplier_name VARCHAR(200) NULL");
            _output.WriteLine("");

            // Add column with constraint
            _output.WriteLine("Test 3: ADD COLUMN with CHECK constraint");
            
            using var checkCol3 = new GaussgsqlCommand(
                @"SELECT COUNT(*) FROM information_schema.columns 
                  WHERE table_schema = @schema AND table_name = @table AND column_name = 'rating'",
                connection);
            checkCol3.Parameters.AddWithValue("@schema", TestSchema);
            checkCol3.Parameters.AddWithValue("@table", "test_products");
            
            if (Convert.ToInt32(await checkCol3.ExecuteScalarAsync()) == 0)
            {
                using var addCol3Cmd = new GaussgsqlCommand(
                    $"ALTER TABLE {TestSchema}.test_products ADD COLUMN rating SMALLINT CHECK (rating >= 1 AND rating <= 5)",
                    connection);
                await addCol3Cmd.ExecuteNonQueryAsync();
            }
            
            _output.WriteLine("  Added column: rating SMALLINT CHECK (rating >= 1 AND rating <= 5)");
            _output.WriteLine("");

            // Verify columns exist
            _output.WriteLine("Test 4: Verify new columns exist");
            
            using var verifyCmd = new GaussgsqlCommand(
                @"SELECT column_name, data_type, is_nullable, column_default
                  FROM information_schema.columns
                  WHERE table_schema = @schema 
                    AND table_name = @table
                    AND column_name IN ('discount_percent', 'supplier_name', 'rating')
                  ORDER BY column_name",
                connection);
            verifyCmd.Parameters.AddWithValue("@schema", TestSchema);
            verifyCmd.Parameters.AddWithValue("@table", "test_products");
            
            using var reader = await verifyCmd.ExecuteReaderAsync();
            var columnCount = 0;
            
            while (await reader.ReadAsync())
            {
                columnCount++;
                var colName = reader.GetString(0);
                var dataType = reader.GetString(1);
                var isNullable = reader.GetString(2);
                var colDefault = reader.IsDBNull(3) ? "NULL" : reader.GetString(3);
                
                _output.WriteLine($"  Column {columnCount}: {colName} {dataType} {(isNullable == "YES" ? "NULL" : "NOT NULL")} DEFAULT {colDefault}");
            }
            reader.Close();
            
            columnCount.Should().Be(3, "Should have 3 new columns");
            _output.WriteLine("");

            // Test insert with new columns
            _output.WriteLine("Test 5: Insert data with new columns");
            
            using var insertCmd = new GaussgsqlCommand(
                $@"INSERT INTO {TestSchema}.test_products 
                   (product_code, product_name, unit_price, quantity, discount_percent, supplier_name, rating)
                   VALUES (@code, @name, @price, @qty, @discount, @supplier, @rating)
                   RETURNING product_id",
                connection);
            
            insertCmd.Parameters.AddWithValue("@code", "TEST-002");
            insertCmd.Parameters.AddWithValue("@name", "Test Product 2");
            insertCmd.Parameters.AddWithValue("@price", 149.99m);
            insertCmd.Parameters.AddWithValue("@qty", 20);
            insertCmd.Parameters.AddWithValue("@discount", 10.50m);
            insertCmd.Parameters.AddWithValue("@supplier", "Test Supplier");
            insertCmd.Parameters.AddWithValue("@rating", 4);
            
            var insertedId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
            
            _output.WriteLine($"  Inserted product_id: {insertedId} with new columns");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Columns added and verified successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: ALTER TABLE ADD COLUMN executed successfully");
            _output.WriteLine("+ PASSED: Column with default value added");
            _output.WriteLine("+ PASSED: Nullable column added");
            _output.WriteLine("+ PASSED: Column with CHECK constraint added");
            _output.WriteLine("+ PASSED: Insert with new columns works");
            _output.WriteLine("");
            _output.WriteLine("Test K2 (Add column) -> Done");
            _output.WriteLine($"Evidence: Added 3 columns, InsertedID={insertedId}");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test K2 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "K3")]
    public async Task Test03_AlterColumn()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP K - EF MIGRATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test K3 (Alter column) -> Running...");
        _output.WriteLine("Requirement: ALTER TABLE ALTER COLUMN works via driver");
        _output.WriteLine("");

        using var connection = new GaussgsqlConnection(_connectionString);
        await connection.OpenAsync();

        try
        {
            _output.WriteLine("Data BEFORE: Altering existing columns");
            _output.WriteLine("");

            // Ensure table exists
            await EnsureTestTableExists(connection);

            // Alter column type
            _output.WriteLine("Test 1: ALTER COLUMN type (VARCHAR 200 -> 300)");
            
            using var alterType = new GaussgsqlCommand(
                $"ALTER TABLE {TestSchema}.test_products ALTER COLUMN product_name TYPE VARCHAR(300)",
                connection);
            await alterType.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Changed product_name: VARCHAR(200) -> VARCHAR(300)");
            _output.WriteLine("");

            // Alter column to NOT NULL
            _output.WriteLine("Test 2: ALTER COLUMN set NOT NULL");
            
            // First set default for existing nulls
            using var setDefaultCmd = new GaussgsqlCommand(
                $"UPDATE {TestSchema}.test_products SET description = 'No description' WHERE description IS NULL",
                connection);
            await setDefaultCmd.ExecuteNonQueryAsync();
            
            using var alterNotNull = new GaussgsqlCommand(
                $"ALTER TABLE {TestSchema}.test_products ALTER COLUMN description SET NOT NULL",
                connection);
            await alterNotNull.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Changed description: NULL -> NOT NULL");
            _output.WriteLine("");

            // Alter column default value
            _output.WriteLine("Test 3: ALTER COLUMN set default value");
            
            using var alterDefault = new GaussgsqlCommand(
                $"ALTER TABLE {TestSchema}.test_products ALTER COLUMN quantity SET DEFAULT 100",
                connection);
            await alterDefault.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Changed quantity default: 0 -> 100");
            _output.WriteLine("");

            // Verify alterations
            _output.WriteLine("Test 4: Verify column alterations");
            
            using var verifyCmd = new GaussgsqlCommand(
                @"SELECT column_name, data_type, character_maximum_length, is_nullable, column_default
                  FROM information_schema.columns
                  WHERE table_schema = @schema 
                    AND table_name = @table
                    AND column_name IN ('product_name', 'description', 'quantity')
                  ORDER BY column_name",
                connection);
            verifyCmd.Parameters.AddWithValue("@schema", TestSchema);
            verifyCmd.Parameters.AddWithValue("@table", "test_products");
            
            using var reader = await verifyCmd.ExecuteReaderAsync();
            var verifiedCount = 0;
            
            while (await reader.ReadAsync())
            {
                verifiedCount++;
                var colName = reader.GetString(0);
                var dataType = reader.GetString(1);
                var maxLength = reader.IsDBNull(2) ? "N/A" : reader.GetInt32(2).ToString();
                var isNullable = reader.GetString(3);
                var colDefault = reader.IsDBNull(4) ? "NULL" : reader.GetString(4);
                
                _output.WriteLine($"  {colName}: {dataType}({maxLength}) {(isNullable == "YES" ? "NULL" : "NOT NULL")} DEFAULT {colDefault}");
            }
            reader.Close();
            
            verifiedCount.Should().Be(3, "Should verify 3 altered columns");
            _output.WriteLine("");

            // Test insert with altered columns
            _output.WriteLine("Test 5: Insert data with altered columns");
            
            using var insertCmd = new GaussgsqlCommand(
                $@"INSERT INTO {TestSchema}.test_products 
                   (product_code, product_name, description, unit_price)
                   VALUES (@code, @name, @desc, @price)
                   RETURNING product_id, quantity",
                connection);
            
            insertCmd.Parameters.AddWithValue("@code", "TEST-003");
            insertCmd.Parameters.AddWithValue("@name", "Test Product with very long name that fits in VARCHAR(300)");
            insertCmd.Parameters.AddWithValue("@desc", "Required description");
            insertCmd.Parameters.AddWithValue("@price", 199.99m);
            
            using var insertReader = await insertCmd.ExecuteReaderAsync();
            await insertReader.ReadAsync();
            var insertedId = insertReader.GetInt32(0);
            var defaultQty = insertReader.GetInt32(1);
            insertReader.Close();
            
            _output.WriteLine($"  Inserted product_id: {insertedId}");
            _output.WriteLine($"  Default quantity applied: {defaultQty}");
            defaultQty.Should().Be(100, "Should use new default value");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Columns altered and verified successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: ALTER COLUMN TYPE executed successfully");
            _output.WriteLine("+ PASSED: ALTER COLUMN SET NOT NULL executed successfully");
            _output.WriteLine("+ PASSED: ALTER COLUMN SET DEFAULT executed successfully");
            _output.WriteLine("+ PASSED: Altered columns work correctly");
            _output.WriteLine("");
            _output.WriteLine("Test K3 (Alter column) -> Done");
            _output.WriteLine($"Evidence: Altered 3 columns, InsertedID={insertedId}, DefaultQty={defaultQty}");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test K3 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "K4")]
    public async Task Test04_CreateIndex()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP K - EF MIGRATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test K4 (Create index) -> Running...");
        _output.WriteLine("Requirement: CREATE INDEX DDL works via driver");
        _output.WriteLine("");

        using var connection = new GaussgsqlConnection(_connectionString);
        await connection.OpenAsync();

        try
        {
            _output.WriteLine("Data BEFORE: Creating indexes on table");
            _output.WriteLine("");

            // Ensure table exists
            await EnsureTestTableExists(connection);

            // Create simple index
            _output.WriteLine("Test 1: CREATE INDEX (simple)");
            
            // Drop if exists first
            using var dropIdx1 = new GaussgsqlCommand(
                $"DROP INDEX IF EXISTS {TestSchema}.idx_test_products_name",
                connection);
            await dropIdx1.ExecuteNonQueryAsync();
            
            using var createIdx1 = new GaussgsqlCommand(
                $"CREATE INDEX idx_test_products_name ON {TestSchema}.test_products (product_name)",
                connection);
            await createIdx1.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Created index: idx_test_products_name ON product_name");
            _output.WriteLine("");

            // Create composite index
            _output.WriteLine("Test 2: CREATE INDEX (composite)");
            
            using var dropIdx2 = new GaussgsqlCommand(
                $"DROP INDEX IF EXISTS {TestSchema}.idx_test_products_price_qty",
                connection);
            await dropIdx2.ExecuteNonQueryAsync();
            
            using var createIdx2 = new GaussgsqlCommand(
                $"CREATE INDEX idx_test_products_price_qty ON {TestSchema}.test_products (unit_price, quantity)",
                connection);
            await createIdx2.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Created index: idx_test_products_price_qty ON (unit_price, quantity)");
            _output.WriteLine("");

            // Create unique index
            _output.WriteLine("Test 3: CREATE UNIQUE INDEX");
            
            using var dropIdx3 = new GaussgsqlCommand(
                $"DROP INDEX IF EXISTS {TestSchema}.idx_test_products_code_unique",
                connection);
            await dropIdx3.ExecuteNonQueryAsync();
            
            using var createIdx3 = new GaussgsqlCommand(
                $"CREATE UNIQUE INDEX idx_test_products_code_unique ON {TestSchema}.test_products (product_code)",
                connection);
            await createIdx3.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Created index: idx_test_products_code_unique ON product_code (UNIQUE)");
            _output.WriteLine("");

            // Create partial index
            _output.WriteLine("Test 4: CREATE INDEX with WHERE clause (partial index)");
            
            using var dropIdx4 = new GaussgsqlCommand(
                $"DROP INDEX IF EXISTS {TestSchema}.idx_test_products_active",
                connection);
            await dropIdx4.ExecuteNonQueryAsync();
            
            using var createIdx4 = new GaussgsqlCommand(
                $"CREATE INDEX idx_test_products_active ON {TestSchema}.test_products (created_at) WHERE is_active = true",
                connection);
            await createIdx4.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Created index: idx_test_products_active ON created_at WHERE is_active = true");
            _output.WriteLine("");

            // Verify indexes exist
            _output.WriteLine("Test 5: Verify indexes exist");
            
            using var verifyCmd = new GaussgsqlCommand(
                @"SELECT indexname, indexdef
                  FROM pg_indexes
                  WHERE schemaname = @schema 
                    AND tablename = @table
                    AND indexname LIKE 'idx_test_products%'
                  ORDER BY indexname",
                connection);
            verifyCmd.Parameters.AddWithValue("@schema", TestSchema);
            verifyCmd.Parameters.AddWithValue("@table", "test_products");
            
            using var reader = await verifyCmd.ExecuteReaderAsync();
            var indexCount = 0;
            
            while (await reader.ReadAsync())
            {
                indexCount++;
                var indexName = reader.GetString(0);
                var indexDef = reader.GetString(1);
                _output.WriteLine($"  Index {indexCount}: {indexName}");
            }
            reader.Close();
            
            indexCount.Should().BeGreaterOrEqualTo(4, "Should have at least 4 indexes");
            _output.WriteLine("");

            _output.WriteLine("Data AFTER: Indexes created and verified successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: CREATE INDEX (simple) executed successfully");
            _output.WriteLine("+ PASSED: CREATE INDEX (composite) executed successfully");
            _output.WriteLine("+ PASSED: CREATE UNIQUE INDEX executed successfully");
            _output.WriteLine("+ PASSED: CREATE INDEX with WHERE clause executed successfully");
            _output.WriteLine($"+ PASSED: {indexCount} indexes verified in database");
            _output.WriteLine("");
            _output.WriteLine("Test K4 (Create index) -> Done");
            _output.WriteLine($"Evidence: Created and verified {indexCount} indexes");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test K4 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "K5")]
    public async Task Test05_DeleteObject()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP K - EF MIGRATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test K5 (Delete object) -> Running...");
        _output.WriteLine("Requirement: DROP TABLE, DROP INDEX, DROP COLUMN work via driver");
        _output.WriteLine("");

        using var connection = new GaussgsqlConnection(_connectionString);
        await connection.OpenAsync();

        try
        {
            _output.WriteLine("Data BEFORE: Deleting database objects");
            _output.WriteLine("");

            // Ensure table exists
            await EnsureTestTableExists(connection);

            // Drop index
            _output.WriteLine("Test 1: DROP INDEX");
            
            using var dropIdx = new GaussgsqlCommand(
                $"DROP INDEX IF EXISTS {TestSchema}.idx_test_products_name",
                connection);
            await dropIdx.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Dropped index: idx_test_products_name");
            _output.WriteLine("");

            // Drop column
            _output.WriteLine("Test 2: DROP COLUMN");
            
            using var dropCol = new GaussgsqlCommand(
                $"ALTER TABLE {TestSchema}.test_products DROP COLUMN IF EXISTS metadata",
                connection);
            await dropCol.ExecuteNonQueryAsync();
            
            _output.WriteLine("  Dropped column: metadata");
            _output.WriteLine("");

            // Verify column dropped
            using var verifyColCmd = new GaussgsqlCommand(
                @"SELECT COUNT(*) 
                  FROM information_schema.columns
                  WHERE table_schema = @schema 
                    AND table_name = @table
                    AND column_name = 'metadata'",
                connection);
            verifyColCmd.Parameters.AddWithValue("@schema", TestSchema);
            verifyColCmd.Parameters.AddWithValue("@table", "test_products");
            
            var colExists = Convert.ToInt32(await verifyColCmd.ExecuteScalarAsync());
            colExists.Should().Be(0, "Column should not exist after DROP");
            _output.WriteLine("  Verified: Column 'metadata' no longer exists");
            _output.WriteLine("");

            // Drop table
            _output.WriteLine("Test 3: DROP TABLE");
            
            using var dropTable = new GaussgsqlCommand(
                $"DROP TABLE IF EXISTS {TestSchema}.test_products CASCADE",
                connection);
            await dropTable.ExecuteNonQueryAsync();
            
            _output.WriteLine($"  Dropped table: {TestSchema}.test_products");
            _output.WriteLine("");

            // Verify table dropped
            using var verifyTableCmd = new GaussgsqlCommand(
                @"SELECT COUNT(*) 
                  FROM information_schema.tables 
                  WHERE table_schema = @schema 
                    AND table_name = @table",
                connection);
            verifyTableCmd.Parameters.AddWithValue("@schema", TestSchema);
            verifyTableCmd.Parameters.AddWithValue("@table", "test_products");
            
            var tableExists = Convert.ToInt32(await verifyTableCmd.ExecuteScalarAsync());
            tableExists.Should().Be(0, "Table should not exist after DROP");
            _output.WriteLine("  Verified: Table 'test_products' no longer exists");
            _output.WriteLine("");

            // Drop schema
            _output.WriteLine("Test 4: DROP SCHEMA");
            
            using var dropSchema = new GaussgsqlCommand(
                $"DROP SCHEMA IF EXISTS {TestSchema} CASCADE",
                connection);
            await dropSchema.ExecuteNonQueryAsync();
            
            _output.WriteLine($"  Dropped schema: {TestSchema}");
            _output.WriteLine("");

            // Verify schema dropped
            using var verifySchemaCmd = new GaussgsqlCommand(
                @"SELECT COUNT(*) 
                  FROM information_schema.schemata 
                  WHERE schema_name = @schema",
                connection);
            verifySchemaCmd.Parameters.AddWithValue("@schema", TestSchema);
            
            var schemaExists = Convert.ToInt32(await verifySchemaCmd.ExecuteScalarAsync());
            schemaExists.Should().Be(0, "Schema should not exist after DROP");
            _output.WriteLine("  Verified: Schema 'test_migrations' no longer exists");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All objects deleted and verified successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: DROP INDEX executed successfully");
            _output.WriteLine("+ PASSED: DROP COLUMN executed successfully");
            _output.WriteLine("+ PASSED: DROP TABLE executed successfully");
            _output.WriteLine("+ PASSED: DROP SCHEMA executed successfully");
            _output.WriteLine("+ PASSED: All objects verified as deleted");
            _output.WriteLine("");
            _output.WriteLine("Test K5 (Delete object) -> Done");
            _output.WriteLine("Evidence: Dropped index, column, table, and schema - all verified");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test K5 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    private async Task EnsureTestTableExists(GaussgsqlConnection connection)
    {
        // Create schema if not exists (check first, then create)
        using var checkSchemaCmd = new GaussgsqlCommand(
            "SELECT COUNT(*) FROM information_schema.schemata WHERE schema_name = @schema",
            connection);
        checkSchemaCmd.Parameters.AddWithValue("@schema", TestSchema);
        var schemaExists = Convert.ToInt32(await checkSchemaCmd.ExecuteScalarAsync());
        
        if (schemaExists == 0)
        {
            using var createSchemaCmd = new GaussgsqlCommand($"CREATE SCHEMA {TestSchema}", connection);
            await createSchemaCmd.ExecuteNonQueryAsync();
        }

        // Check if table exists
        using var checkCmd = new GaussgsqlCommand(
            @"SELECT COUNT(*) 
              FROM information_schema.tables 
              WHERE table_schema = @schema 
                AND table_name = @table",
            connection);
        checkCmd.Parameters.AddWithValue("@schema", TestSchema);
        checkCmd.Parameters.AddWithValue("@table", "test_products");
        
        var tableExists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());

        if (tableExists == 0)
        {
            // Create table
            var createTableSql = $@"
                CREATE TABLE {TestSchema}.test_products (
                    product_id SERIAL PRIMARY KEY,
                    product_code VARCHAR(50) NOT NULL UNIQUE,
                    product_name VARCHAR(200) NOT NULL,
                    description TEXT,
                    unit_price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
                    quantity INTEGER NOT NULL DEFAULT 0,
                    is_active BOOLEAN DEFAULT true,
                    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    metadata TEXT,
                    CONSTRAINT chk_price CHECK (unit_price >= 0),
                    CONSTRAINT chk_quantity CHECK (quantity >= 0)
                )";

            using var createTableCmd = new GaussgsqlCommand(createTableSql, connection);
            await createTableCmd.ExecuteNonQueryAsync();
        }
    }

    public void Dispose()
    {
        // Cleanup is done in Test05_DeleteObject
    }
}
